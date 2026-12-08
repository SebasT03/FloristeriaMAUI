using Examen.Data;
using Examen.Models;

namespace Examen;

public partial class DetalleCajaPage : ContentPage
{
    private const string NombreBaseDatos = "floricultura.db";
    private readonly Cajas _cajas;
    private readonly Bonches _bonches;
    private int? _cajaId;
    private Caja? _cajaActual;
    private List<Bonche> _bonchesActuales = new();

    public DetalleCajaPage(int? cajaId = null)
    {
        InitializeComponent();
        _cajas = new Cajas(NombreBaseDatos);
        _bonches = new Bonches(NombreBaseDatos);
        _cajaId = cajaId;
        TipoCajaPicker.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarDatos();
    }

    private void CargarDatos()
    {
        if (_cajaId.HasValue)
        {
            _cajaActual = _cajas.LeerPorId(_cajaId.Value);
        }

        if (_cajaActual != null)
        {
            TituloLabel.Text = $"CAJA #{_cajaActual.Id}";
            ClienteEntry.Text = _cajaActual.Cliente;
            TipoCajaPicker.SelectedItem = _cajaActual.TipoCaja;
            CodigoEtiquetaEntry.Text = _cajaActual.CodigoEtiqueta;

            _bonchesActuales = _bonches.LeerPorCajaId(_cajaActual.Id);
            BonchesCollectionView.ItemsSource = _bonchesActuales;

            bool cerrada = _cajaActual.EstaCerrada;
            EstadoBadgeLabel.Text = cerrada
                ? "Estado: CERRADA (solo lectura — reabra para editar)"
                : "Estado: Armando";
            EstadoBadgeLabel.TextColor = cerrada ? Colors.IndianRed : Colors.Green;

            FechaCierreLabel.IsVisible = !string.IsNullOrWhiteSpace(_cajaActual.FechaCierre);
            FechaCierreLabel.Text = $"Fecha de cierre: {_cajaActual.FechaCierre}";

            MotivoReaperturaLabel.IsVisible = !string.IsNullOrWhiteSpace(_cajaActual.MotivoReapertura);
            MotivoReaperturaLabel.Text = $"Último motivo de reapertura: {_cajaActual.MotivoReapertura}";

            ClienteEntry.IsEnabled = !cerrada;
            TipoCajaPicker.IsEnabled = !cerrada;
            CodigoEtiquetaEntry.IsEnabled = !cerrada;
            cmdGuardarCaja.IsEnabled = !cerrada;
            cmdCerrarCaja.IsVisible = !cerrada;
            cmdReabrirCaja.IsVisible = cerrada;
            cmdEliminarCaja.IsEnabled = !cerrada;
            cmdAgregarBonche.IsEnabled = !cerrada;
        }
        else
        {
            TituloLabel.Text = "NUEVA CAJA";
            EstadoBadgeLabel.Text = "Estado: Armando (sin guardar)";
            EstadoBadgeLabel.TextColor = Colors.Green;
            FechaCierreLabel.IsVisible = false;
            MotivoReaperturaLabel.IsVisible = false;
            _bonchesActuales = new List<Bonche>();
            BonchesCollectionView.ItemsSource = _bonchesActuales;

            cmdCerrarCaja.IsVisible = false;
            cmdReabrirCaja.IsVisible = false;
            cmdEliminarCaja.IsEnabled = false;
        }

        ActualizarResumenEnTiempoReal();
    }

    private void ActualizarResumenEnTiempoReal()
    {
        string tipo = TipoCajaPicker.SelectedItem as string ?? "QB";
        int limite = tipo == "HB" ? 8 : 4;

        var bonchesValidos = _bonchesActuales.Where(b => !b.Rechazado).ToList();
        int rechazados = _bonchesActuales.Count(b => b.Rechazado);
        int totalTallos = bonchesValidos.Sum(b => b.Tallos);
        int variedadesDistintas = bonchesValidos.Select(b => b.VariedadId).Distinct().Count();

        BonchesResumenLabel.Text = $"Bonches válidos: {bonchesValidos.Count} / {limite}  |  Rechazados: {rechazados}";
        TotalTallosLabel.Text = $"Total de tallos: {totalTallos}";
        VariedadesDistintasLabel.Text = $"Variedades distintas: {variedadesDistintas}";
    }

    private void TipoCajaPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ActualizarResumenEnTiempoReal();
    }

    private async void cmdGuardarCaja_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (_cajaActual != null && _cajaActual.EstaCerrada)
            {
                await DisplayAlertAsync("Caja cerrada", "Una caja cerrada no puede editarse. Reábrala primero.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(ClienteEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el cliente.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(CodigoEtiquetaEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el código de etiqueta.", "OK");
                return;
            }

            string tipoCaja = TipoCajaPicker.SelectedItem as string ?? "QB";
            int bonchesValidos = _bonchesActuales.Count(b => !b.Rechazado);
            int nuevoLimite = tipoCaja == "HB" ? 8 : 4;

            if (bonchesValidos > nuevoLimite)
            {
                await DisplayAlertAsync(
                    "Validación",
                    $"No se puede cambiar a {tipoCaja} (máximo {nuevoLimite} bonches) porque la caja ya tiene {bonchesValidos} bonches válidos.",
                    "OK");
                return;
            }

            if (_cajaActual == null)
            {
                var nueva = _cajas.Insertar(new Caja
                {
                    Cliente = ClienteEntry.Text.Trim(),
                    TipoCaja = tipoCaja,
                    CodigoEtiqueta = CodigoEtiquetaEntry.Text.Trim().ToUpperInvariant()
                });
                _cajaId = nueva.Id;
                CargarDatos();
                await DisplayAlertAsync("Éxito", $"Caja #{nueva.Id} creada con éxito.", "OK");
            }
            else
            {
                _cajaActual.Cliente = ClienteEntry.Text.Trim();
                _cajaActual.TipoCaja = tipoCaja;
                _cajaActual.CodigoEtiqueta = CodigoEtiquetaEntry.Text.Trim().ToUpperInvariant();

                _cajas.Actualizar(_cajaActual);
                CargarDatos();
                await DisplayAlertAsync("Éxito", "Caja actualizada con éxito.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al guardar la caja. " + ex.Message, "OK");
        }
    }

    private async void cmdCerrarCaja_Clicked(object? sender, EventArgs e)
    {
        if (_cajaActual == null)
        {
            return;
        }

        if (!_bonchesActuales.Any(b => !b.Rechazado))
        {
            await DisplayAlertAsync(
                "No permitido",
                "No se permite cerrar una caja vacía ni una caja que contenga únicamente bonches rechazados.",
                "OK");
            return;
        }

        string fechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        _cajas.Cerrar(_cajaActual.Id, fechaCierre);
        CargarDatos();
        await DisplayAlertAsync("Éxito", "Caja cerrada con éxito.", "OK");
    }

    private async void cmdReabrirCaja_Clicked(object? sender, EventArgs e)
    {
        if (_cajaActual == null)
        {
            return;
        }

        string? motivo = await DisplayPromptAsync(
            "Reabrir Caja",
            "Indique obligatoriamente el motivo de la reapertura:",
            "Reabrir",
            "Cancelar",
            placeholder: "Ej. Corrección de variedad o registro de bonche");

        if (motivo == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            await DisplayAlertAsync("Validación", "El motivo de reapertura es obligatorio para poder editar la caja.", "OK");
            return;
        }

        _cajas.Reabrir(_cajaActual.Id, motivo.Trim());
        CargarDatos();
        await DisplayAlertAsync("Éxito", "Caja reabierta. Ya puede editarla.", "OK");
    }

    private async void cmdEliminarCaja_Clicked(object? sender, EventArgs e)
    {
        if (_cajaActual == null)
        {
            return;
        }

        if (_cajaActual.EstaCerrada)
        {
            await DisplayAlertAsync("Caja cerrada", "Una caja cerrada no puede eliminarse sin reabrirla.", "OK");
            return;
        }

        bool confirmar = await DisplayAlertAsync("Confirmar", "¿Eliminar esta caja y todos sus bonches?", "Sí", "No");
        if (!confirmar)
        {
            return;
        }

        _cajas.Eliminar(_cajaActual.Id);
        await Navigation.PopAsync();
    }

    private async void cmdAgregarBonche_Clicked(object? sender, EventArgs e)
    {
        if (_cajaActual == null || _cajaActual.Id <= 0)
        {
            await DisplayAlertAsync("Aviso", "Primero guarde la caja antes de agregar bonches.", "OK");
            return;
        }

        if (_cajaActual.EstaCerrada)
        {
            await DisplayAlertAsync("Caja cerrada", "Reabra la caja antes de agregar bonches.", "OK");
            return;
        }

        await Navigation.PushAsync(new BonchePage(_cajaActual.Id, null));
    }

    private async void BonchesCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Bonche boncheSeleccionado && _cajaActual != null)
        {
            BonchesCollectionView.SelectedItem = null;
            await Navigation.PushAsync(new BonchePage(_cajaActual.Id, boncheSeleccionado.Id));
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
