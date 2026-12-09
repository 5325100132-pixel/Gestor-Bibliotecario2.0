using System.Collections.ObjectModel;
using Biblioteca_UTS.ViewModels;

namespace Biblioteca_UTS.Models;

public class Prestamo
{
    public int LibroId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string FechaEntrega { get; set; } = string.Empty;
}

public static class SesionBiblioteca
{
    public static ObservableCollection<Prestamo> PrestamosActivos { get; } = new();

    public static ObservableCollection<NotificacionItem> Notificaciones { get; } = new()
    {
        new NotificacionItem
        {
            Titulo = "Bienvenido",
            Mensaje = "Selecciona cualquier libro del catálogo para solicitar un préstamo.",
            Fecha = "Hoy"
        }
    };
}