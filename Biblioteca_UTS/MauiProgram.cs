using Biblioteca_UTS.Services;
using Biblioteca_UTS.ViewModels;
using Biblioteca_UTS.Views;

namespace Biblioteca_UTS;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<DatabaseService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<CatalogoViewModel>();

        builder.Services.AddTransient<Inicio_Sesion>();
        builder.Services.AddTransient<Catalogo>();
        builder.Services.AddTransient<InicioPage>();
        builder.Services.AddTransient<MisPrestamosPage>();
        builder.Services.AddTransient<PerfilPage>();

        return builder.Build();
    }
}