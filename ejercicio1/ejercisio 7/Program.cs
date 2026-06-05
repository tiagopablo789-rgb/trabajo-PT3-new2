using System;

namespace SimuladorDeDados
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidadTiradas = 0;
            bool cantidadValida = false;

            Console.WriteLine("=== SIMULADOR DE DADOS ===");

            // 1. Bucle para validar que el usuario ingrese entre 10 y 100
            while (cantidadValida == false)
            {
                Console.Write("¿Cuántas veces querés tirar el dado? (Entre 10 y 100): ");
                string entrada = Console.ReadLine();

                if (int.TryParse(entrada, out cantidadTiradas))
                {
                    if (cantidadTiradas >= 10 && cantidadTiradas <= 100)
                    {
                        cantidadValida = true; // Todo en orden, salimos del bucle
                    }
                    else
                    {
                        Console.WriteLine("  -> Error: El número tiene que estar entre 10 y 100.\n");
                    }
                }
                else
                {
                    Console.WriteLine("  -> Error: Por favor ingresá un número válido.\n");
                }
            }

            // 2. Preparamos el dado y el arreglo para guardar las frecuencias
            Random dado = new Random();

            // Creamos una lista de 6 espacios (posiciones del 0 al 5)
            // frecuencias[0] guardará los 1, frecuencias[1] guardará los 2, etc.
            int[] frecuencias = new int[6];

            // 3. Simulamos las tiradas
            for (int i = 0; i < cantidadTiradas; i++)
            {
                int resultado = dado.Next(1, 7); // Genera un número del 1 al 6

                // Si sale 1, lo guardamos en la posición 0. Por eso restamos 1.
                frecuencias[resultado - 1] = frecuencias[resultado - 1] + 1;
            }

            Console.WriteLine("\n=== RESULTADOS Y HISTOGRAMA ===");

            int maxFrecuencia = 0;
            int caraMasRepetida = 0;

            // 4. Recorremos nuestro arreglo para mostrar los datos y dibujar el histograma
            for (int i = 0; i < 6; i++)
            {
                int caraActual = i + 1;
                int vecesQueSalio = frecuencias[i];

                // Aprovechamos este mismo bucle para averiguar qué cara salió más veces
                if (vecesQueSalio > maxFrecuencia)
                {
                    maxFrecuencia = vecesQueSalio;
                    caraMasRepetida = caraActual;
                }

                // Dibujamos el número de la cara
                Console.Write(caraActual + " | ");

                // Bucle para dibujar los asteriscos según la frecuencia
                for (int asterisco = 0; asterisco < vecesQueSalio; asterisco++)
                {
                    Console.Write("*");
                }

                // Mostramos el número real al final para que sea más fácil de leer y bajamos de renglón
                Console.WriteLine(" (" + vecesQueSalio + ")");
            }

            Console.WriteLine("---------------------------------");
            Console.WriteLine("El número que más salió fue el " + caraMasRepetida + " (Apareció " + maxFrecuencia + " veces).");
            Console.WriteLine("=================================");

            Console.WriteLine("\nPresioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}