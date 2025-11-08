using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaSemana12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libreria libreria = new Libreria(); 
            int opcion; 
            do 
            { Console.WriteLine("===== MENÚ ====="); 
              Console.WriteLine("1. Registrar libro");
              Console.WriteLine("2. Mostrar libros");
              Console.WriteLine("3. Modificar libro");
              Console.WriteLine("4. Eliminar libro"); 
              Console.WriteLine("5. Salir");
              Console.Write("Elija una opción: ");
              opcion = Convert.ToInt32(Console.ReadLine()); 
              Console.WriteLine();
              switch (opcion) 
              { case 1: libreria.Registrar();
                break;
                case 2: libreria.Mostrar();
                break;
                case 3: libreria.Modificar();
                break;
                case 4: libreria.Eliminar();
                break; 
                case 5: Console.WriteLine("Saliendo..."); 
                break;
                default: Console.WriteLine("Opción no válida.\n");
                break; 
              } 
              Console.WriteLine("\nPresione una tecla para continuar...");
              Console.ReadKey();
              Console.Clear();
            } while (opcion != 5);
        }
    }
}
