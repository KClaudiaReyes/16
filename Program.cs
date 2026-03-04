using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary <int , string > estudiantes = new Dictionary <int , string > ();
            int opcion = 0;

            do
            {

                Console.WriteLine(" ****Menu*****");
                Console.WriteLine("1. Agregar ");
                Console.WriteLine(" 2. Mostrar ");
                Console.WriteLine(" 0. Salir   ");
                opcion = int.Parse(Console.ReadLine ());
                Console.Write(opcion);

                switch (opcion)
                {
                    case 1:   Console.WriteLine("1. Agregar ");
                        Console.WriteLine("ingrese ID : ");
                        int Id = int.Parse(Console.ReadLine());
                        Console.WriteLine("ingrese nombre: ");
                        string nombre = Console.ReadLine();
                        estudiantes.Add (Id, nombre);

                        break;
                        case 2:  Console.WriteLine(" 2. Mostrar ");

                        foreach (var item in estudiantes)
                        {
                            Console.WriteLine(item.Key + item.Value);
                        }

                        break;
                        case 3: Console.WriteLine(" Saliendo....");
                        break;
                        case 4: default:Console.WriteLine("OPCION INVALIDA");
                        break;
                }





            } while (opcion !=0);



        }
    }
}
