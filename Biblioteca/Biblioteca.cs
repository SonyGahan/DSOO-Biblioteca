using System;
using System.Collections.Generic;

namespace Colecciones
{
    internal class Biblioteca
    {
        private List<Libro> LibrosDisponibles;
        private List<Lector> LectoresRegistrados;

        //Constructor
        public Biblioteca()
        {
            this.LibrosDisponibles = new List<Libro>();
            this.LectoresRegistrados = new List<Lector>();
        }

        // Metodo AgregarLibro devuelve true si se añadió
        public bool AgregarLibro(string titulo, string autor, string editorial)
        {
            if (BuscarLibro(titulo) != null) return false;
            Libro libro = new Libro(titulo, autor, editorial);
            LibrosDisponibles.Add(libro);
            return true;
        }

        // Método ListarLibros muestra los libros que están en LibrosDisponibles
        public void ListarLibros()
        {
            if (LibrosDisponibles.Count == 0)
            {
                Console.WriteLine("No hay libros disponibles.");
                return;
            }

            foreach (var libro in LibrosDisponibles)
            {
                Console.WriteLine(libro);
            }
        }

        // Metodo BuscarLibro por título
        public Libro BuscarLibro(string titulo)
        {
            foreach (var libro in LibrosDisponibles)
            {
                if (libro.GetTitulo().Equals(titulo))
                    return libro;
            }
            return null;
        }

        // Método EliminarLibro devuelve true si se elimina un libro
        public bool EliminarLibro(string titulo)
        {
            var libro = BuscarLibro(titulo);
            if (libro == null) return false;
            return LibrosDisponibles.Remove(libro);
        }

        // Metodo AltaLector: si no existe, lo registra y devuelve true. Si existe devuelve false.
        public bool AltaLector(string nombre, string dni)
        {
            if (BuscarLector(dni) != null) return false;
            Lector lector = new Lector(nombre, dni);
            LectoresRegistrados.Add(lector);
            return true;
        }

        // Metodo BuscarLector por DNI
        public Lector BuscarLector(string dni)
        {
            foreach (var lector in LectoresRegistrados)
            {
                if (lector.Dni.Equals(dni))
                    return lector;
            }
            return null;
        }

        
        // Metodo PrestarLibro si se presta, se remueve de LibrosDisponibles y se asigna al lector.
        
        public string PrestarLibro(string titulo, string dni)
        {
            // 1) Buscar libro en colección disponible
            var libro = BuscarLibro(titulo);
            if (libro == null)
                return "LIBRO INEXISTENTE";

            // 2) Buscar lector
            var lector = BuscarLector(dni);
            if (lector == null)
                return "LECTOR INEXISTENTE";

            // 3) Verificar cupo
            if (!lector.TieneCupoDisponible())
                return "TOPE DE PRESTAMO ALCAZADO";

            // 4) Asignar libro al lector y remover de disponibles
            bool agregado = lector.AgregarLibro(libro);
            if (!agregado)
                return "TOPE DE PRESTAMO ALCAZADO";

            LibrosDisponibles.Remove(libro);
            return "PRESTAMO EXITOSO";
        }
    }
}
