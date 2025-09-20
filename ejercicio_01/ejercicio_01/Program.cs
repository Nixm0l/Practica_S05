using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio_01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                
                Console.Write("Ingrese el precio del producto: ");
                double precio = Convert.ToDouble(Console.ReadLine());

               
                Console.Write("Ingrese el código de descuento (1=Estudiante, 2=Empleado, 3=Cliente frecuente): ");
                int codigo = Convert.ToInt32(Console.ReadLine());

                double descuento = 0;

                
                switch (codigo)
                {
                    case 1:
                        descuento = 0.10; 
                        break;
                    case 2:
                        descuento = 0.15; 
                        break;
                    case 3:
                        descuento = 0.20; 
                        break;
                    default:
                        Console.WriteLine("Código inválido, no se aplicará descuento.");
                        descuento = 0;
                        break;
                }

                
                double precioFinal = precio - (precio * descuento);

                
                if (precio > 500)
                {
                    precioFinal = precioFinal - (precioFinal * 0.05); 
                }

                
                Console.WriteLine($"El precio final es: {precioFinal:F2}");
                Console.ReadKey();
            }
        }


    }
}

