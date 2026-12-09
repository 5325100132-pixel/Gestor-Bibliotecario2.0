using System.Collections.ObjectModel;
using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public class PrestamoItem
{
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string FechaEntrega { get; set; } = string.Empty;
}

public partial class MisPrestamosPage : ContentPage
{
    public ObservableCollection<PrestamoItem> Prestamos { get; set; } = new();

    public MisPrestamosPage()
    {
        InitializeComponent();
        BindingContext = new BaseViewModel();

        Prestamos.Add(new PrestamoItem
        {
            Titulo = "Hábitos Atómicos",
            Autor = "James Clear",
            FechaEntrega = "Devolver antes del: 15/12/2026"
        });

        ListaPrestamos.ItemsSource = Prestamos;
    }

    private async void OnDevolverClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is PrestamoItem item)
        {
            bool confirmar = await DisplayAlert("Devolver libro", $"¿Confirmas la devolución de '{item.Titulo}'?", "Sí", "No");
            if (confirmar)
            {
                Prestamos.Remove(item);
            }
        }
    }
}