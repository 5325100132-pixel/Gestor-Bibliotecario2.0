using Biblioteca_UTS.Models;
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

        SesionBiblioteca.PrestamosActivos.CollectionChanged += (s, e) => ActualizarContadores();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ActualizarContadores();
    }

    private async void ActualizarContadores()
    {
        var libros = await _dbService.ObtenerLibrosAsync();

        int librosDisponibles = libros.Count(l =>
        {
            int prestados = SesionBiblioteca.PrestamosActivos.Count(p => p.Titulo == l.Titulo);
            return (l.CopiasDisponibles - prestados) > 0;
        });

        LblTotalLibros.Text = librosDisponibles.ToString();
        LblMisPrestamos.Text = SesionBiblioteca.PrestamosActivos.Count.ToString();
    }
}