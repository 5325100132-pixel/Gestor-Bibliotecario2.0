using Biblioteca_UTS.Services;

namespace Biblioteca_UTS.Views;

public partial class Catalogo : ContentPage
{
    private readonly CatalogoViewModel _viewModel;

    public Catalogo() : this(new CatalogoViewModel(new DatabaseService()))
    {
    }

    public Catalogo(CatalogoViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _viewModel.MostrarModalCerrarSesion = false;
        _viewModel.MostrarModalDetalles = false;
        _viewModel.MostrarModalNotificaciones = false;
        _viewModel.MostrarModalAviso = false;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.MostrarModalCerrarSesion = false;
        _viewModel.MostrarModalDetalles = false;
        _viewModel.MostrarModalNotificaciones = false;
        _viewModel.MostrarModalAviso = false;
        await _viewModel.CargarLibrosAsync();
    }
}