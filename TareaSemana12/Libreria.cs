using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaSemana12
{
    internal class Libreria
    {
        string[] nombres = new string[0];
        double[] precios = new double[0];
        // Registramos libros
        public void Registrar()
        {
            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }
            bool existe = false;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    existe = true; break;
                }
            }
            if (existe)
            {
                Console.WriteLine("Ya existe un libro con ese nombre.");
                return;
            }
            Console.Write("Ingrese el precio del libro: ");
            double precio = Convert.ToDouble(Console.ReadLine());
            if (precio < 0 || precio > 1000)
            {
                Console.WriteLine("El precio debe estar entre 0 y 1000.");
                return;
            }
            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);
            nombres[nombres.Length - 1] = nombre;
            precios[precios.Length - 1] = precio;
            Console.WriteLine("Libro registrado correctamente.");
        }
        // Mostramos los libros registrados
        public void Mostrar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.\n");
            }
            else
            {
                Console.WriteLine("\nLista de libros:");
                for (int i = 0; i < nombres.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {nombres[i]} - S/{precios[i]}");
                }
                Console.WriteLine();
            }
        }
        // Modificar un libro
        public void Modificar()
        {
            Console.Write("Ingrese el nombre del libro a modificar: ");
            string nombreBuscado = Console.ReadLine();
            int pos = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombreBuscado.ToLower())
                {
                    pos = i;
                    break;
                }
            }
            if (pos == -1)
            {
                Console.WriteLine("Libro no encontrado.");
                return;
            }
            Console.Write("Nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nuevoNombre))
            {
                Console.WriteLine("El nuevo nombre no puede estar vacío.");
                return;
            }
            for (int i = 0; i < nombres.Length; i++)
            {
                if (i != pos && nombres[i].ToLower() == nuevoNombre.ToLower())
                {
                    Console.WriteLine("Ya existe otro libro con ese nombre.");
                    return;
                }
            }
            Console.Write("Nuevo precio: ");
            double nuevoPrecio = Convert.ToDouble(Console.ReadLine());
            if (nuevoPrecio < 0 || nuevoPrecio > 1000)
            {
                Console.WriteLine("El precio debe estar entre 0 y 1000.");
                return;
            }
            nombres[pos] = nuevoNombre; precios[pos] = nuevoPrecio;
            Console.WriteLine("Libro modificado correctamente.");
        }
        // Eliminacion de un libro
        public void Eliminar()
        {
            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string nombre = Console.ReadLine();
            int pos = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i] == nombre)
                {
                    pos = i;
                    break;
                }
            }
            if (pos == -1)
            {
                Console.WriteLine("Libro no encontrado.\n");
            }
            else
            {
                string[] nuevosNombres = new string[nombres.Length - 1];
                double[] nuevosPrecios = new double[precios.Length - 1];
                for (int i = 0, j = 0; i < nombres.Length; i++)
                {
                    if (i != pos)
                    {
                        nuevosNombres[j] = nombres[i];
                        nuevosPrecios[j] = precios[i];
                        j++;
                    }
                }
                nombres = nuevosNombres;
                precios = nuevosPrecios;
                Console.WriteLine("Libro eliminado correctamente.\n");
            }
        }
    }
}
