using Examen.Data;
using Examen.Models;

namespace Examen;

public partial class BonchePage : ContentPage
{
    private const string NombreBaseDatos = "floricultura.db";
    private readonly Cajas _cajas;
    private readonly Variedades _variedades;
    private readonly Bonches _bonches;
    private readonly int _cajaId;
    private readonly int? _boncheId;
    private Caja? _caja;
    private List<Variedad> _listaVariedades = new();

    public BonchePage(int cajaId, int? boncheId = null)
    {
        InitializeComponent();
        _cajas = new Cajas(NombreBaseDatos);
        _variedades = new Variedades(NombreBaseDatos);
        _bonches = new Bonches(NombreBaseDatos);
        _cajaId = cajaId;
        _boncheId = boncheId;

        CargarDatosIniciales();
    }

    private void CargarDatosIniciales()
    {
        _caja = _cajas.LeerPorId(_cajaId);
        _listaVariedades = _variedades.Leer();
        VariedadPicker.ItemsSource = _listaVariedades;

        if (_caja != null)
        {
            CajaInfoLabel.Text = $"Caja #{_caja.Id} [{_caja.TipoCaja}] {_caja.CodigoEtiqueta} — Estado: {_caja.Estado}";
        }

        if (_boncheId.HasValue)
        {
            TituloLabel.Text = $"EDITAR BONCHE #{_boncheId.Value}";
            cmdEliminar.IsVisible = true;

            var bonche = _bonches.LeerPorId(_boncheId.Value);
            if (bonche != null)
            {
                VariedadPicker.SelectedItem = _listaVariedades.FirstOrDefault(v => v.Id == bonche.VariedadId);
                BloqueEntry.Text = bonche.Bloque;
                CosechadorEntry.Text = bonche.Cosechador;
                LongitudEntry.Text = bonche.LongitudCm.ToString();
                RechazadoSwitch.IsToggled = bonche.Rechazado;
                CausaRechazoEntry.Text = bonche.CausaRechazo;
                ActualizarTallosEnPantalla();
                ActualizarVisibilidadRechazo();
            }
        }
        else
        {
            TituloLabel.Text = "NUEVO BONCHE";
            if (_listaVariedades.Count > 0)
            {
                VariedadPicker.SelectedIndex = 0;
            }
            ActualizarTallosEnPantalla();
            ActualizarVisibilidadRechazo();
        }

        if (_caja != null && _caja.EstaCerrada)
        {
            BloqueoLabel.Text = "Caja cerrada: solo lectura. Reabra la caja para modificar.";
            BloqueoLabel.IsVisible = true;
            VariedadPicker.IsEnabled = false;
            BloqueEntry.IsEnabled = false;
            CosechadorEntry.IsEnabled = false;
            LongitudEntry.IsEnabled = false;
            RechazadoSwitch.IsEnabled = false;
            CausaRechazoEntry.IsEnabled = false;
            cmdGuardar.IsEnabled = false;
            cmdEliminar.IsEnabled = false;
        }
    }

    private void VariedadPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (VariedadPicker.SelectedItem is Variedad variedad)
        {
            RangoLongitudLabel.Text = $"Rango permitido para {variedad.Nombre}: {variedad.LongitudMinCm} - {variedad.LongitudMaxCm} cm";
        }
        else
        {
            RangoLongitudLabel.Text = string.Empty;
        }
    }

    private void LongitudEntry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        ActualizarTallosEnPantalla();
    }

    private void ActualizarTallosEnPantalla()
    {
        if (int.TryParse(LongitudEntry.Text, out int longitud) && longitud > 0)
        {
            int tallos = Bonches.CalcularTallos(longitud);
            TallosLabel.Text = $"{tallos} tallos";
        }
        else
        {
            TallosLabel.Text = "25 tallos (20 si ≥ 80 cm)";
        }
    }

    private void RechazadoSwitch_Toggled(object? sender, ToggledEventArgs e)
    {
        ActualizarVisibilidadRechazo();
    }

    private void ActualizarVisibilidadRechazo()
    {
        bool rechazado = RechazadoSwitch.IsToggled;
        CausaRechazoTitle.IsVisible = rechazado;
        CausaRechazoEntry.IsVisible = rechazado;
        if (!rechazado)
        {
            CausaRechazoEntry.Text = string.Empty;
        }
    }

    private async void cmdGuardar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            _caja = _cajas.LeerPorId(_cajaId);
            if (_caja == null)
            {
                await DisplayAlertAsync("Error", "No se encontró la caja asociada.", "OK");
                return;
            }

            if (_caja.EstaCerrada)
            {
                await DisplayAlertAsync("Caja cerrada", "Una caja cerrada no puede editarse. Reábrala primero.", "OK");
                return;
            }

            if (VariedadPicker.SelectedItem is not Variedad variedad)
            {
                await DisplayAlertAsync("Validación", "Seleccione una variedad.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(BloqueEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el bloque de corte.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(CosechadorEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el nombre del cosechador.", "OK");
                return;
            }

            if (!int.TryParse(LongitudEntry.Text, out int longitudCm) || longitudCm <= 0)
            {
                await DisplayAlertAsync("Validación", "Ingrese una longitud válida en centímetros.", "OK");
                return;
            }

            // Regla 2: Longitud dentro del rango definido para la variedad
            if (longitudCm < variedad.LongitudMinCm || longitudCm > variedad.LongitudMaxCm)
            {
                await DisplayAlertAsync(
                    "Longitud fuera de rango",
                    $"La variedad {variedad.Nombre} admite longitudes entre {variedad.LongitudMinCm} y {variedad.LongitudMaxCm} cm.",
                    "OK");
                return;
            }

            bool rechazado = RechazadoSwitch.IsToggled;
            string causaRechazo = CausaRechazoEntry.Text?.Trim() ?? string.Empty;

            if (rechazado && string.IsNullOrWhiteSpace(causaRechazo))
            {
                await DisplayAlertAsync("Validación", "Debe indicar la causa del rechazo.", "OK");
                return;
            }

            // Regla 1: Límite por tipo de caja (QB máx 4, HB máx 8; rechazados no cuentan)
            if (!rechazado)
            {
                int validosActuales = _bonches.ContarValidosPorCaja(_cajaId, _boncheId);
                if (validosActuales >= _caja.LimiteBonches)
                {
                    await DisplayAlertAsync(
                        "Límite de caja alcanzado",
                        $"Una caja {_caja.TipoCaja} admite máximo {_caja.LimiteBonches} bonches válidos (los rechazados no cuentan).",
                        "OK");
                    return;
                }
            }

            // Regla 3: 25 tallos, o 20 si longitud >= 80 cm
            int tallos = Bonches.CalcularTallos(longitudCm);

            var bonche = new Bonche
            {
                Id = _boncheId ?? 0,
                CajaId = _cajaId,
                VariedadId = variedad.Id,
                Bloque = BloqueEntry.Text.Trim(),
                Cosechador = CosechadorEntry.Text.Trim(),
                LongitudCm = longitudCm,
                Tallos = tallos,
                Rechazado = rechazado,
                CausaRechazo = rechazado ? causaRechazo : string.Empty
            };

            if (_boncheId.HasValue)
            {
                _bonches.Actualizar(bonche);
                await DisplayAlertAsync("Éxito", "Bonche actualizado con éxito.", "OK");
            }
            else
            {
                _bonches.Insertar(bonche);
                await DisplayAlertAsync("Éxito", "Bonche registrado con éxito.", "OK");
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al guardar el bonche. " + ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object? sender, EventArgs e)
    {
        if (!_boncheId.HasValue)
        {
            return;
        }

        _caja = _cajas.LeerPorId(_cajaId);
        if (_caja != null && _caja.EstaCerrada)
        {
            await DisplayAlertAsync("Caja cerrada", "No puede eliminar bonches de una caja cerrada.", "OK");
            return;
        }

        bool confirmar = await DisplayAlertAsync("Confirmar", "¿Eliminar este bonche?", "Sí", "No");
        if (!confirmar)
        {
            return;
        }

        _bonches.Eliminar(_boncheId.Value);
        await Navigation.PopAsync();
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
