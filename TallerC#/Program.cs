using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje
            Console.WriteLine("Bienvenido a C#");

            //Definir variables
            int a, b, producto;

            //Entrada de datos
            Console.WriteLine("Ingrese Primer Numero");
            //Guardar un valor de la consola
            a= int.Parse(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); //Boolean True o False

            Console.WriteLine("Ingrese Segundo Numero");
            //Guardar un valor de la consola
            b = Convert.ToInt32(Console.ReadLine());
            //b = int.TryParse(Console.ReadLine()); //Boolean True o False

            //Proceso
            producto = a * b;

            //Salida de Datos
            Console.WriteLine("El producto es: " + (producto+2));
            Console.WriteLine($"El producto de {a} * {b} es igual {producto}");
            //Detener pantalla para mostrar el resultado
            Console.ReadKey();
        }
    }
}
