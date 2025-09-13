using System;

namespace Colecciones
{
    internal class Test
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();

            // Cargo 10 libros
            CargarLibros(biblioteca, 10);

            // Intento cargar 2 libros más (Libro1 y Libro2 ya existen - no deben duplicarse)
            CargarLibros(biblioteca, 2);

            Console.WriteLine("\n--- LISTADO INICIAL ---");
            biblioteca.ListarLibros();

            Console.WriteLine("\n--- ELIMINAR Libro5 ---");
            bool elim = biblioteca.EliminarLibro("Libro5");
            Console.WriteLine(elim ? "Libro5 eliminado" : "No se pudo eliminar Libro5");
            biblioteca.ListarLibros();

            Console.WriteLine("\n--- ALTA DE LECTORES ---");
            biblioteca.AltaLector("Ana Perez", "12345678");
            biblioteca.AltaLector("Juan Gomez", "87654321");

            Console.WriteLine("\n--- OPERACIONES DE PRESTAMO ---");
            Console.WriteLine(biblioteca.PrestarLibro("Libro1", "12345678")); // PRESTAMO EXITOSO
            Console.WriteLine(biblioteca.PrestarLibro("Libro2", "12345678")); // PRESTAMO EXITOSO
            Console.WriteLine(biblioteca.PrestarLibro("Libro3", "12345678")); // PRESTAMO EXITOSO
            Console.WriteLine(biblioteca.PrestarLibro("Libro4", "12345678")); // TOPE DE PRESTAMO ALCAZADO
            Console.WriteLine(biblioteca.PrestarLibro("Libro100", "12345678")); // LIBRO INEXISTENTE
            Console.WriteLine(biblioteca.PrestarLibro("Libro6", "00000000")); // LECTOR INEXISTENTE

            Console.WriteLine("\n--- LISTADO DESPUES DE PRESTAMOS ---");
            biblioteca.ListarLibros(); // debe mostrar libros sin 1,2,3

            Console.WriteLine("\nFin del test. Presione ENTER para salir.");
            Console.ReadLine();
        }

        static void CargarLibros(Biblioteca b, int cantidad)
        {
            bool exito;
            for (int i = 1; i <= cantidad; i++)
            {
                exito = b.AgregarLibro("Libro" + i, "Autor" + i, "Editorial" + i);
                if (exito)
                    Console.WriteLine("Libro" + i + " Agregado con exito");
                else
                    Console.WriteLine("Libro" + i + " Ya existe en la biblioteca.");
            }
        }
    }
}
