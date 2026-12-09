using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
        BindingContext = new BaseViewModel();
    }
}