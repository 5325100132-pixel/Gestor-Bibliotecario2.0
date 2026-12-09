using Biblioteca_UTS.Models;
using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
        BindingContext = new BaseViewModel();

        SesionBiblioteca.PrestamosActivos.CollectionChanged += (s, e) => ActualizarPrestamos();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ActualizarPrestamos();
    }

    private void ActualizarPrestamos()
    {
        LblPrestamosPerfil.Text = SesionBiblioteca.PrestamosActivos.Count.ToString();
    }
}