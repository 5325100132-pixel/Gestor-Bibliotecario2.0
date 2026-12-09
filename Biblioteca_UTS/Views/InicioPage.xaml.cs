using Biblioteca_UTS.Services;
using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public partial class InicioPage : ContentPage
{
    private readonly DatabaseService _dbService;

    public InicioPage()
    {
        InitializeComponent();
        _dbService = new DatabaseService();
        BindingContext = new BaseViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var libros = await _dbService.ObtenerLibrosAsync();
        LblTotalLibros.Text = libros.Count.ToString();
    }
}