using Biblioteca_UTS.Models;
using Biblioteca_UTS.ViewModels;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Biblioteca_UTS.Services
{
    public class CatalogoViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        public ObservableCollection<Libro> Libros { get; } = new();

        private string _textoBusqueda = string.Empty;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                if (SetProperty(ref _textoBusqueda, value))
                {
                    _ = FiltrarLibrosAsync();
                }
            }
        }

        private Libro? _libroSeleccionado;
        public Libro? LibroSeleccionado
        {
            get => _libroSeleccionado;
            set
            {
                if (SetProperty(ref _libroSeleccionado, value))
                {
                    OnPropertyChanged(nameof(TextoDisponibilidad));
                    OnPropertyChanged(nameof(ColorDisponibilidad));
                    OnPropertyChanged(nameof(PuedePedirPrestamo));
                }
            }
        }

        public bool PuedePedirPrestamo =>
            LibroSeleccionado is not null && LibroSeleccionado.CopiasDisponibles > 0;

        public string TextoDisponibilidad =>
            LibroSeleccionado is not null && LibroSeleccionado.CopiasDisponibles > 0
                ? $"Disponibles: {LibroSeleccionado.CopiasDisponibles} copias"
                : "Agotado por el momento";

        public string ColorDisponibilidad =>
            LibroSeleccionado is not null && LibroSeleccionado.CopiasDisponibles > 0
                ? "#234D20"
                : "#B8291C";

        private bool _mostrarModalDetalles;
        public bool MostrarModalDetalles
        {
            get => _mostrarModalDetalles;
            set => SetProperty(ref _mostrarModalDetalles, value);
        }

        private bool _mostrarModalAviso;
        public bool MostrarModalAviso
        {
            get => _mostrarModalAviso;
            set => SetProperty(ref _mostrarModalAviso, value);
        }

        private string _tituloModalAviso = string.Empty;
        public string TituloModalAviso
        {
            get => _tituloModalAviso;
            set => SetProperty(ref _tituloModalAviso, value);
        }

        private string _mensajeModalAviso = string.Empty;
        public string MensajeModalAviso
        {
            get => _mensajeModalAviso;
            set => SetProperty(ref _mensajeModalAviso, value);
        }

        public ICommand VerDetallesCommand { get; }
        public ICommand CerrarModalDetallesCommand { get; }
        public ICommand PedirPrestamoCommand { get; }
        public ICommand CerrarModalAvisoCommand { get; }

        public CatalogoViewModel(DatabaseService dbService)
        {
            _dbService = dbService;

            VerDetallesCommand = new Command<Libro>(AbrirDetalles);
            CerrarModalDetallesCommand = new Command(() => MostrarModalDetalles = false);
            PedirPrestamoCommand = new Command(PedirPrestamo);
            CerrarModalAvisoCommand = new Command(() => MostrarModalAviso = false);
        }

        public async Task CargarLibrosAsync()
        {
            var lista = await _dbService.ObtenerLibrosAsync();
            Libros.Clear();
            foreach (var libro in lista)
            {
                int prestados = SesionBiblioteca.PrestamosActivos.Count(p => p.Titulo == libro.Titulo);
                libro.CopiasDisponibles = Math.Max(0, libro.CopiasDisponibles - prestados);
                Libros.Add(libro);
            }
        }

        private async Task FiltrarLibrosAsync()
        {
            var filtrados = await _dbService.BuscarLibrosAsync(TextoBusqueda);
            Libros.Clear();
            foreach (var libro in filtrados)
            {
                int prestados = SesionBiblioteca.PrestamosActivos.Count(p => p.Titulo == libro.Titulo);
                libro.CopiasDisponibles = Math.Max(0, libro.CopiasDisponibles - prestados);
                Libros.Add(libro);
            }
        }

        private void AbrirDetalles(Libro? libro)
        {
            if (libro is null) return;
            LibroSeleccionado = libro;
            MostrarModalDetalles = true;
        }

        private void PedirPrestamo()
        {
            if (LibroSeleccionado is null) return;

            if (LibroSeleccionado.CopiasDisponibles <= 0)
            {
                MostrarModalDetalles = false;
                TituloModalAviso = "Sin ejemplares";
                MensajeModalAviso = "Por el momento no quedan copias disponibles de este libro.";
                MostrarModalAviso = true;
                return;
            }

            bool yaLoTiene = SesionBiblioteca.PrestamosActivos.Any(p => p.Titulo == LibroSeleccionado.Titulo);
            if (yaLoTiene)
            {
                MostrarModalDetalles = false;
                TituloModalAviso = "Préstamo duplicado";
                MensajeModalAviso = $"Ya tienes '{LibroSeleccionado.Titulo}' en tu lista de Mis Préstamos.";
                MostrarModalAviso = true;
                return;
            }

            LibroSeleccionado.CopiasDisponibles--;
            string fechaLimite = DateTime.Now.AddDays(7).ToString("dd/MM/yyyy");

            SesionBiblioteca.PrestamosActivos.Add(new Prestamo
            {
                LibroId = LibroSeleccionado.Id,
                Titulo = LibroSeleccionado.Titulo,
                Autor = LibroSeleccionado.Autor,
                FechaEntrega = $"Devolver antes del: {fechaLimite}"
            });

            SesionBiblioteca.Notificaciones.Insert(0, new NotificacionItem
            {
                Titulo = "Préstamo registrado",
                Mensaje = $"Solicitaste '{LibroSeleccionado.Titulo}'. Entrega límite: {fechaLimite}.",
                Fecha = "Ahora"
            });

            TieneNotificacionesSinLeer = true;
            OnPropertyChanged(nameof(TextoDisponibilidad));
            OnPropertyChanged(nameof(ColorDisponibilidad));
            OnPropertyChanged(nameof(PuedePedirPrestamo));

            MostrarModalDetalles = false;
            TituloModalAviso = "¡Préstamo exitoso!";
            MensajeModalAviso = $"Has solicitado '{LibroSeleccionado.Titulo}'.\nRecuerda devolverlo antes del {fechaLimite}.";
            MostrarModalAviso = true;
        }
    }
}