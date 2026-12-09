using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Biblioteca_UTS.Models
{
    [Table("Libros")]
    public class Libro
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Sinopsis { get; set; } = string.Empty;
        public int CopiasDisponibles { get; set; }

        // Propiedades para mantener el diseño visual de tus tarjetas
        public string TextoPortada { get; set; } = string.Empty;
        public string ColorFondoPortada { get; set; } = "#6A132F";
        public string ColorTextoPortada { get; set; } = "#FFFFFF";
    }
}
