using System;

namespace Colecciones
{
    internal class Libro
    {
        private string titulo;
        private string autor;
        private string editorial;

        // Constructor
        public Libro(string titulo, string autor, string editorial)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.editorial = editorial;
        }

        // Getter para búsqueda por título
        public string GetTitulo() => this.titulo;

        // Representación del objeto libro
        public override string ToString()
        {
            return $"Titulo: {titulo} | Autor: {autor} | Editorial: {editorial}";
        }
    }
}