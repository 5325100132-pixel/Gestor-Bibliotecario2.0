using Biblioteca_UTS.Services;
using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public partial class Inicio_Sesion : ContentPage
{
    public Inicio_Sesion()
    {
        InitializeComponent();
        BindingContext = new LoginViewModel(new DatabaseService());
    }

    public Inicio_Sesion(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}