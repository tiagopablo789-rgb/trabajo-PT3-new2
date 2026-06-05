using System;

namespace CajaRegistradora
{
    class Program
    {
        static void Main(string[] args)
        {
            double total = 0;
            double precio = 0;
            string entrada;

            Console.WriteLine("=== CAJA REGISTRADORA ===");
            Console.WriteLine("Ingresa el precio de los productos (escribí 0 para finalizar).");
            Console.WriteLine("--------------------------------------------------------------\n");

            // Bucle que se repite hasta que el usuario ingrese 0
            do
            {
                Console.Write("Precio del producto: $");
                entrada = Console.ReadLine();

                // Cambiamos el punto por coma para evitar errores de formato en nuestra región
                entrada = entrada.Replace('.', ',');

                // Intentamos convertir el texto a número
                if (double.TryParse(entrada, out precio))
                {
                    if (precio > 0)
                    {
                        total = total + precio;
                        Console.WriteLine("  -> Subtotal acumulado: $" + total);
                    }
                    else if (precio < 0)
                    {
                        Console.WriteLine("  -> Por favor, ingresá un precio válido (mayor a 0).");
                    }
                }
                else
                {
                    Console.WriteLine("  -> Error: Tenés que ingresar un número.");
                }

            } while (precio != 0);

            // Al ingresar 0, salimos del bucle y armamos el ticket
            Console.WriteLine("\n=============================");
            Console.WriteLine("        TICKET FINAL         ");
            Console.WriteLine("=============================");

            Console.WriteLine("Total de la compra: $" + total);

            // Verificamos si corresponde el descuento del 10%
            if (total > 5000)
            {
                double descuento = total * 0.10;
                total = total - descuento;

                Console.WriteLine("Descuento aplicado (10%): -$" + descuento);
            }

            Console.WriteLine("-----------------------------");
            Console.WriteLine("TOTAL A PAGAR: $" + total);
            Console.WriteLine("=============================\n");

            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}