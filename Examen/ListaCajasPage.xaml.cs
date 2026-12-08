using Examen.Data;
using Examen.Models;

namespace Examen;

public partial class ListaCajasPage : ContentPage
{
    private const string NombreBaseDatos = "floricultura.db";
    private readonly Variedades _variedades;
    private readonly Cajas _cajas;
    private readonly Bonches _bonches;

    public ListaCajasPage()
    {
        InitializeComponent();
        _variedades = new Variedades(NombreBaseDatos);
        _cajas = new Cajas(NombreBaseDatos);
        _bonches = new Bonches(NombreBaseDatos);
        EstadoPicker.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarCajas();
    }

    private void CargarCajas()
    {
        string? busqueda = BusquedaEntry.Text;
        string? estado = EstadoPicker.SelectedItem as string;

        var lista = _cajas.Leer(busqueda, estado);
        CajasCollectionView.ItemsSource = lista;

        int armando = lista.Count(c => !c.EstaCerrada);
        int cerradas = lista.Count(c => c.EstaCerrada);
        ResumenCajasLabel.Text = $"Total: {lista.Count} cajas (Armando: {armando} | Cerradas: {cerradas})";
    }

    private void Filtro_Changed(object? sender, EventArgs e)
    {
        CargarCajas();
    }

    private async void cmdNuevaCaja_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new DetalleCajaPage(null));
    }

    private async void cmdReporteRechazos_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReporteRechazosPage());
    }

    private async void cmdVariedades_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new VariedadesPage());
    }

    private async void CajasCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Caja cajaSeleccionada)
        {
            CajasCollectionView.SelectedItem = null;
            await Navigation.PushAsync(new DetalleCajaPage(cajaSeleccionada.Id));
        }
    }
}
