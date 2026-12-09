namespace Biblioteca_UTS.Views.Componentes;

public partial class AppLayout : ContentView
{
    public static readonly BindableProperty TituloSeccionProperty =
        BindableProperty.Create(nameof(TituloSeccion), typeof(string), typeof(AppLayout), "Biblioteca");

    public static readonly BindableProperty ContenidoPaginaProperty =
        BindableProperty.Create(nameof(ContenidoPagina), typeof(View), typeof(AppLayout));

    public string TituloSeccion
    {
        get => (string)GetValue(TituloSeccionProperty);
        set => SetValue(TituloSeccionProperty, value);
    }

    public View ContenidoPagina
    {
        get => (View)GetValue(ContenidoPaginaProperty);
        set => SetValue(ContenidoPaginaProperty, value);
    }

    public AppLayout()
    {
        InitializeComponent();
    }
}