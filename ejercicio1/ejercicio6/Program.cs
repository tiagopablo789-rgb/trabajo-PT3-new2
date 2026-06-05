using System;

namespace PiramideNumeros
{
    class Program
    {
        static void Main(string[] args)
        {
            string jugarDeNuevo = "";

            // Bucle principal para repetir todo el programa si el usuario quiere
            do
            {
                Console.Clear();
                Console.WriteLine("=== CREADOR DE PIRÁMIDES ===");

                int altura = 0;
                bool numeroValido = false;

                // Bucle para validar que el número esté entre 1 y 9
                while (numeroValido == false)
                {
                    Console.Write("Ingresá un número del 1 al 9 para la altura: ");
                    string entrada = Console.ReadLine();

                    // Verificamos que sea un número y lo guardamos en 'altura'
                    if (int.TryParse(entrada, out altura))
                    {
                        if (altura >= 1 && altura <= 9)
                        {
                            numeroValido = true; // Todo en orden, salimos del bucle de validación
                        }
                        else
                        {
                            Console.WriteLine("  -> Error: El número tiene que estar entre 1 y 9.\n");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  -> Error: Por favor ingresá un número válido.\n");
                    }
                }

                Console.WriteLine("\n¡Acá tenés tu pirámide!\n");

                // Bucle principal de la pirámide: recorre fila por fila
                for (int fila = 1; fila <= altura; fila++)
                {
                    // 1. Dibujamos los espacios en blanco a la izquierda para centrar
                    // La cantidad de espacios es igual a la altura total menos la fila actual
                    for (int espacios = 1; espacios <= (altura - fila); espacios++)
                    {
                        Console.Write(" ");
                    }

                    // 2. Dibujamos los números
                    // La fórmula (fila * 2) - 1 nos da la cantidad impar exacta: 1, 3, 5, 7...
                    for (int cantidad = 1; cantidad <= (fila * 2) - 1; cantidad++)
                    {
                        Console.Write(fila);
                    }

                    // 3. Bajamos al siguiente renglón para la próxima fila
                    Console.WriteLine();
                }

                // Preguntamos si quiere armar otra
                Console.WriteLine("\n----------------------------------");
                Console.Write("¿Querés hacer otra pirámide? (S/N): ");
                jugarDeNuevo = Console.ReadLine().ToUpper(); // Pasamos a mayúscula por si escribe 's' minúscula

            } while (jugarDeNuevo == "S");

            Console.WriteLine("\nSaliendo del programa... ¡Nos vemos!");
        }
    }
}
