using System;
using System.Collections.Generic;

namespace Colecciones
{
    internal class Lector
    {
        public string Nombre { get; private set; }
        public string Dni { get; private set; }
        private List<Libro> librosPrestados;


        //Constructor
        public Lector(string nombre, string dni)
        {
            this.Nombre = nombre;
            this.Dni = dni;
            this.librosPrestados = new List<Libro>();
        }

        // Devuelve true si tiene menos de 3 libros prestados
        public bool TieneCupoDisponible()
        {
            return librosPrestados.Count < 3;
        }

        // Añade un libro a la lista de préstamos del lector. Devuelve true si se agrega.
        public bool AgregarLibro(Libro libro)
        {
            if (libro == null) return false;
            if (!TieneCupoDisponible()) return false;
            librosPrestados.Add(libro);
            return true;
        }

        // Representacion del objeto lector
        public override string ToString()
        {
            return $"Lector: {Nombre} (DNI: {Dni}) - Prestados: {librosPrestados.Count}";
        }
    }
}
