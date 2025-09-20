using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Write("Ingrese una nota (0-20): ");
                int nota = Convert.ToInt32(Console.ReadLine());

                if (nota < 0 || nota > 20)
                {
                    Console.WriteLine("Error: La nota debe estar entre 0 y 20.");
                    return; 
                }

                string clasificacion = "";
                switch (nota)
                {
                    case int n when (n >= 0 && n <= 10):
                        clasificacion = "Desaprobado";
                        break;
                    case int n when (n >= 11 && n <= 13):
                        clasificacion = "Regular";
                        break;
                    case int n when (n >= 14 && n <= 17):
                        clasificacion = "Bueno";
                        break;
                    case int n when (n >= 18 && n <= 20):
                        clasificacion = "Excelente";
                        break;
                }

                Console.WriteLine("Clasificación: " + clasificacion);

                if (nota >= 14 && nota % 2 == 0)
                {
                    Console.WriteLine("Buen desempeño con nota par");
                }

                if (nota % 2 != 0 || nota < 11)
                {
                    Console.WriteLine("Necesita reforzar");
                }

                double raiz = Math.Sqrt(nota);
                double cubo = Math.Pow(nota, 3);

                Console.WriteLine($"Raíz cuadrada de la nota: {raiz:F1}");
                Console.WriteLine($"Nota al cubo: {cubo}");
                Console.ReadKey();
            }
        }

    }
}

