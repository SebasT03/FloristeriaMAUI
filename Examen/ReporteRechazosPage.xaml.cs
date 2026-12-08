using Examen.Data;
using Examen.Models;

namespace Examen;

public partial class ReporteRechazosPage : ContentPage
{
    private const string NombreBaseDatos = "floricultura.db";
    private readonly Bonches _bonches;
    private List<Bonche> _todosRechazos = new();

    public ReporteRechazosPage()
    {
        InitializeComponent();
        _bonches = new Bonches(NombreBaseDatos);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _todosRechazos = _bonches.LeerRechazados();
        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        string filtro = FiltroEntry.Text?.Trim() ?? string.Empty;

        var filtrados = string.IsNullOrWhiteSpace(filtro)
            ? _todosRechazos
            : _todosRechazos.Where(b =>
                b.CausaRechazo.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                b.VariedadNombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                b.CajaCodigo.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                b.CajaCliente.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                b.Cosechador.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                b.Bloque.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();

        RechazosCollectionView.ItemsSource = filtrados;
        TotalRechazosLabel.Text = $"Bonches rechazados: {filtrados.Count}";
        TotalTallosRechazadosLabel.Text = $"Total tallos rechazados: {filtrados.Sum(b => b.Tallos)}";
    }

    private void FiltroEntry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        AplicarFiltro();
    }

    private async void RechazosCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Bonche bonche)
        {
            RechazosCollectionView.SelectedItem = null;
            await Navigation.PushAsync(new DetalleCajaPage(bonche.CajaId));
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
