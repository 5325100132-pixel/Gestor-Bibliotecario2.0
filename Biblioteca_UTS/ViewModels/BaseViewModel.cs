using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Biblioteca_UTS.ViewModels;

public class NotificacionItem
{
    public string Titulo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;
}

public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected bool SetProperty<T>(ref T backingStore, T value,
        [CallerMemberName] string propertyName = "",
        Action? onChanged = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return false;

        backingStore = value;
        onChanged?.Invoke();
        OnPropertyChanged(propertyName);
        return true;
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    private string _title = string.Empty;
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    private bool _mostrarModalCerrarSesion;
    public bool MostrarModalCerrarSesion
    {
        get => _mostrarModalCerrarSesion;
        set => SetProperty(ref _mostrarModalCerrarSesion, value);
    }

    public ObservableCollection<NotificacionItem> Notificaciones { get; } = new();

    private bool _mostrarModalNotificaciones;
    public bool MostrarModalNotificaciones
    {
        get => _mostrarModalNotificaciones;
        set => SetProperty(ref _mostrarModalNotificaciones, value);
    }

    private bool _tieneNotificacionesSinLeer = true;
    public bool TieneNotificacionesSinLeer
    {
        get => _tieneNotificacionesSinLeer;
        set => SetProperty(ref _tieneNotificacionesSinLeer, value);
    }

    public ICommand IrInicioCommand { get; }
    public ICommand IrCatalogoCommand { get; }
    public ICommand IrPrestamosCommand { get; }
    public ICommand IrPerfilCommand { get; }
    public ICommand CerrarSesionCommand { get; }
    public ICommand CancelarCerrarSesionCommand { get; }
    public ICommand ConfirmarCerrarSesionCommand { get; }
    public ICommand AbrirNotificacionesCommand { get; }
    public ICommand CerrarNotificacionesCommand { get; }
    public ICommand LimpiarNotificacionesCommand { get; }

    public BaseViewModel()
    {
        IrInicioCommand = new Command(async () => await Shell.Current.GoToAsync("//InicioPage"));
        IrCatalogoCommand = new Command(async () => await Shell.Current.GoToAsync("//Catalogo"));
        IrPrestamosCommand = new Command(async () => await Shell.Current.GoToAsync("//MisPrestamosPage"));
        IrPerfilCommand = new Command(async () => await Shell.Current.GoToAsync("//PerfilPage"));

        CerrarSesionCommand = new Command(() => MostrarModalCerrarSesion = true);
        CancelarCerrarSesionCommand = new Command(() => MostrarModalCerrarSesion = false);
        ConfirmarCerrarSesionCommand = new Command(async () =>
        {
            MostrarModalCerrarSesion = false;
            await Shell.Current.GoToAsync("//Inicio_Sesion");
        });

        Notificaciones.Add(new NotificacionItem
        {
            Titulo = "Recordatorio de entrega",
            Mensaje = "Tu préstamo de 'Hábitos Atómicos' vence el 15/12/2026.",
            Fecha = "Hoy"
        });
        Notificaciones.Add(new NotificacionItem
        {
            Titulo = "Nuevo ejemplar disponible",
            Mensaje = "Ya puedes solicitar 'Cien Años de Soledad' en el catálogo.",
            Fecha = "Ayer"
        });

        AbrirNotificacionesCommand = new Command(() =>
        {
            MostrarModalNotificaciones = true;
            TieneNotificacionesSinLeer = false;
        });

        CerrarNotificacionesCommand = new Command(() => MostrarModalNotificaciones = false);

        LimpiarNotificacionesCommand = new Command(() =>
        {
            Notificaciones.Clear();
            TieneNotificacionesSinLeer = false;
        });
    }
}