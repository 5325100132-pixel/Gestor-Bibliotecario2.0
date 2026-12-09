using Biblioteca_UTS.Models;
using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Views;

public partial class MisPrestamosPage : ContentPage
{
    private readonly BaseViewModel _viewModel;
    private Prestamo? _prestamoSeleccionado;

    public MisPrestamosPage()
    {
        InitializeComponent();
        _viewModel = new BaseViewModel();
        BindingContext = _viewModel;
        ListaPrestamos.ItemsSource = SesionBiblioteca.PrestamosActivos;
    }

    private void OnDevolverClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Prestamo item)
        {
            _prestamoSeleccionado = item;
            LblMensajeDevolver.Text = $"¿Confirmas la devolución de '{item.Titulo}'?";
            ModalDevolver.IsVisible = true;
        }
    }

    private void OnCancelarDevolucionClicked(object sender, EventArgs e)
    {
        ModalDevolver.IsVisible = false;
        _prestamoSeleccionado = null;
    }

    private void OnConfirmarDevolucionClicked(object sender, EventArgs e)
    {
        if (_prestamoSeleccionado is not null)
        {
            string titulo = _prestamoSeleccionado.Titulo;
            SesionBiblioteca.PrestamosActivos.Remove(_prestamoSeleccionado);

            SesionBiblioteca.Notificaciones.Insert(0, new NotificacionItem
            {
                Titulo = "Libro devuelto",
                Mensaje = $"Devolviste '{titulo}' correctamente.",
                Fecha = "Ahora"
            });

            _viewModel.TieneNotificacionesSinLeer = true;
        }

        ModalDevolver.IsVisible = false;
        _prestamoSeleccionado = null;
    }
}