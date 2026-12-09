using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using Biblioteca_UTS.Models;
namespace Biblioteca_UTS.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        private async Task InitAsync()
        {
            if (_database is not null)
                return;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "BibliotecaUTS.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Usuario>();
            await _database.CreateTableAsync<Libro>();

            await SembrarDatosInicialesAsync();
        }

        private async Task SembrarDatosInicialesAsync()
        {
            if (_database is null) return;

            // 1. Crear usuario de prueba si la tabla está vacía
            int totalUsuarios = await _database.Table<Usuario>().CountAsync();
            if (totalUsuarios == 0)
            {
                await _database.InsertAsync(new Usuario
                {
                    Correo = "alumno@uts.edu.mx",
                    NombreUsuario = "admin",
                    Password = "1234",
                    NombreCompleto = "Estudiante UTS",
                    Matricula = "2026001"
                });
            }

            // 2. Crear libros iniciales si la tabla está vacía
            int totalLibros = await _database.Table<Libro>().CountAsync();
            if (totalLibros == 0)
            {
                var librosIniciales = new List<Libro>
                {
                    new Libro
                    {
                        Titulo = "Hábitos Atómicos",
                        Autor = "James Clear",
                        Categoria = "Desarrollo Personal",
                        Sinopsis = "Un método sencillo y comprobado para desarrollar buenos hábitos y eliminar los malos mediante pequeños cambios diarios.",
                        CopiasDisponibles = 4,
                        TextoPortada = "Hábitos\nAtómicos",
                        ColorFondoPortada = "#F6F1E3",
                        ColorTextoPortada = "#9A6B19"
                    },
                    new Libro
                    {
                        Titulo = "1984",
                        Autor = "George Orwell",
                        Categoria = "Ciencia Ficción",
                        Sinopsis = "Una novela distópica sobre la vigilancia masiva, el control del pensamiento y la manipulación de la verdad.",
                        CopiasDisponibles = 3,
                        TextoPortada = "1984",
                        ColorFondoPortada = "#B8291C",
                        ColorTextoPortada = "#1E1E1E"
                    },
                    new Libro
                    {
                        Titulo = "El Principito",
                        Autor = "Antoine de Saint-Exupéry",
                        Categoria = "Literatura Universal",
                        Sinopsis = "Relato poético que aborda temas profundos como el sentido de la vida, la amistad y el amor.",
                        CopiasDisponibles = 6,
                        TextoPortada = "El Principito",
                        ColorFondoPortada = "#2A4B8D",
                        ColorTextoPortada = "#FFFFFF"
                    },
                    new Libro
                    {
                        Titulo = "Cien Años de Soledad",
                        Autor = "Gabriel García Márquez",
                        Categoria = "Realismo Mágico",
                        Sinopsis = "La historia de siete generaciones de la familia Buendía en el pueblo ficticio de Macondo.",
                        CopiasDisponibles = 2,
                        TextoPortada = "Cien Años\nde Soledad",
                        ColorFondoPortada = "#234D20",
                        ColorTextoPortada = "#F5E663"
                    }
                };

                await _database.InsertAllAsync(librosIniciales);
            }
        }

        // --- MÉTODOS DE AUTENTICACIÓN ---
        public async Task<Usuario?> ValidarLoginAsync(string usuarioOCorreo, string password)
        {
            await InitAsync();
            string entrada = usuarioOCorreo.Trim().ToLower();

            return await _database!.Table<Usuario>()
                .FirstOrDefaultAsync(u =>
                    (u.Correo.ToLower() == entrada || u.NombreUsuario.ToLower() == entrada)
                    && u.Password == password);
        }

        // --- MÉTODOS DE CATÁLOGO ---
        public async Task<List<Libro>> ObtenerLibrosAsync()
        {
            await InitAsync();
            return await _database!.Table<Libro>().ToListAsync();
        }

        public async Task<List<Libro>> BuscarLibrosAsync(string filtro)
        {
            await InitAsync();
            if (string.IsNullOrWhiteSpace(filtro))
                return await ObtenerLibrosAsync();

            string texto = filtro.Trim().ToLower();
            var todos = await _database!.Table<Libro>().ToListAsync();

            return todos.Where(l =>
                l.Titulo.ToLower().Contains(texto) ||
                l.Autor.ToLower().Contains(texto)).ToList();
        }
    }
}
