using Examen.Data;
using Examen.Models;

namespace Examen;

public partial class VariedadesPage : ContentPage
{
    private const string NombreBaseDatos = "floricultura.db";
    private readonly Variedades _variedades;
    private int? _variedadSeleccionadaId;

    public VariedadesPage()
    {
        InitializeComponent();
        _variedades = new Variedades(NombreBaseDatos);
        CargarVariedades();
    }

    private void CargarVariedades()
    {
        VariedadesCollectionView.ItemsSource = _variedades.Leer();
    }

    private void LimpiarFormulario()
    {
        _variedadSeleccionadaId = null;
        NombreEntry.Text = string.Empty;
        ColorEntry.Text = string.Empty;
        MinEntry.Text = string.Empty;
        MaxEntry.Text = string.Empty;
    }

    private async void cmdGuardar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text) || string.IsNullOrWhiteSpace(ColorEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el nombre y el color de la variedad.", "OK");
                return;
            }

            if (!int.TryParse(MinEntry.Text, out int minCm) || !int.TryParse(MaxEntry.Text, out int maxCm) || minCm <= 0 || maxCm < minCm)
            {
                await DisplayAlertAsync("Validación", "Verifique que el rango de longitud (mín ≤ máx) sea válido.", "OK");
                return;
            }

            var variedad = new Variedad
            {
                Id = _variedadSeleccionadaId ?? 0,
                Nombre = NombreEntry.Text.Trim(),
                Color = ColorEntry.Text.Trim(),
                LongitudMinCm = minCm,
                LongitudMaxCm = maxCm
            };

            if (_variedadSeleccionadaId.HasValue)
            {
                _variedades.Actualizar(variedad);
                await DisplayAlertAsync("Éxito", "Variedad actualizada con éxito.", "OK");
            }
            else
            {
                _variedades.Insertar(variedad);
                await DisplayAlertAsync("Éxito", "Variedad agregada con éxito.", "OK");
            }

            LimpiarFormulario();
            CargarVariedades();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al guardar la variedad. " + ex.Message, "OK");
        }
    }

    private void cmdLimpiar_Clicked(object? sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void VariedadesCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Variedad variedad)
        {
            VariedadesCollectionView.SelectedItem = null;
            _variedadSeleccionadaId = variedad.Id;
            NombreEntry.Text = variedad.Nombre;
            ColorEntry.Text = variedad.Color;
            MinEntry.Text = variedad.LongitudMinCm.ToString();
            MaxEntry.Text = variedad.LongitudMaxCm.ToString();
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
