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
                }
            }
        }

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

        public ICommand VerDetallesCommand { get; }
        public ICommand CerrarModalDetallesCommand { get; }

        public CatalogoViewModel(DatabaseService dbService)
        {
            _dbService = dbService;

            VerDetallesCommand = new Command<Libro>(AbrirDetalles);
            CerrarModalDetallesCommand = new Command(() => MostrarModalDetalles = false);
        }

        public async Task CargarLibrosAsync()
        {
            var lista = await _dbService.ObtenerLibrosAsync();
            Libros.Clear();
            foreach (var libro in lista)
            {
                Libros.Add(libro);
            }
        }

        private async Task FiltrarLibrosAsync()
        {
            var filtrados = await _dbService.BuscarLibrosAsync(TextoBusqueda);
            Libros.Clear();
            foreach (var libro in filtrados)
            {
                Libros.Add(libro);
            }
        }

        private void AbrirDetalles(Libro? libro)
        {
            if (libro is null) return;
            LibroSeleccionado = libro;
            MostrarModalDetalles = true;
        }
    }
}