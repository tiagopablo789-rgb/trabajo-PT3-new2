using System;

namespace MenuConversiones
{
    class Program
    {
        static void Main(string[] args)
        {
            // Iniciamos la variable vacía para que entre al bucle
            string opcion = "";

            // El bucle se repite MIENTRAS la opción no sea "4"
            while (opcion != "4")
            {
                // Mostramos el menú en pantalla
                Console.WriteLine("=== MENÚ DE CONVERSIONES ===");
                Console.WriteLine("1. Kilómetros a millas");
                Console.WriteLine("2. Celsius a Fahrenheit");
                Console.WriteLine("3. Kilogramos a libras");
                Console.WriteLine("4. Salir");
                Console.Write("Elige una opción (1-4): ");

                opcion = Console.ReadLine();

                // Usamos switch para evaluar qué opción eligió
                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingresa la cantidad en Kilómetros: ");
                        double km = Convert.ToDouble(Console.ReadLine());
                        double millas = km * 0.621371;
                        Console.WriteLine("Resultado: " + millas + " millas.");
                        break;

                    case "2":
                        Console.Write("Ingresa la cantidad en grados Celsius: ");
                        double celsius = Convert.ToDouble(Console.ReadLine());
                        // Fórmula: (C * 9/5) + 32
                        double fahrenheit = (celsius * 9 / 5) + 32;
                        Console.WriteLine("Resultado: " + fahrenheit + " °F.");
                        break;

                    case "3":
                        Console.Write("Ingresa la cantidad en Kilogramos: ");
                        double kg = Convert.ToDouble(Console.ReadLine());
                        double libras = kg * 2.20462;
                        Console.WriteLine("Resultado: " + libras + " libras.");
                        break;

                    case "4":
                        Console.WriteLine("Saliendo del programa... ¡Adiós!");
                        break;

                    default:
                        // Si no eligió ni 1, ni 2, ni 3, ni 4
                        Console.WriteLine("Error: Opción inválida. Intenta nuevamente.");
                        break;
                }

                // Pausamos la pantalla antes de volver a mostrar el menú
                if (opcion != "4")
                {
                    Console.WriteLine(); // Espacio en blanco
                    Console.WriteLine("Presiona Enter para continuar...");
                    Console.ReadLine();
                    Console.Clear(); // Limpiamos la pantalla para que el menú no se amontone
                }
            }
        }
    }
}