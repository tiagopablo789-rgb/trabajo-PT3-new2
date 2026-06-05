using System;

namespace ValidadorContrasena
{
    class Program
    {
        static void Main(string[] args)
        {
            string contrasena = "";
            bool esValida = false; // Esta variable nos mantiene en el bucle hasta que todo esté bien

            Console.WriteLine("=== CREADOR DE CONTRASEÑA ===");
            Console.WriteLine("Requisitos: mínimo 8 caracteres, una mayúscula y un número.");

            // El bucle se repite mientras la contraseña NO sea válida
            while (esValida == false)
            {
                Console.Write("\nIngresá tu nueva contraseña: ");
                contrasena = Console.ReadLine();

                // 1. Revisamos el largo
                bool tieneLargo = contrasena.Length >= 8;

                // 2. Preparamos las variables para las mayúsculas y los números
                bool tieneMayuscula = false;
                bool tieneNumero = false;

                // Revisamos la contraseña letra por letra
                foreach (char letra in contrasena)
                {
                    if (char.IsUpper(letra)) // Si la letra es mayúscula...
                    {
                        tieneMayuscula = true;
                    }

                    if (char.IsDigit(letra)) // Si el carácter es un número...
                    {
                        tieneNumero = true;
                    }
                }

                // 3. Verificamos si cumplió TODO
                if (tieneLargo && tieneMayuscula && tieneNumero)
                {
                    esValida = true; // Esto hace que salgamos del bucle while
                    Console.WriteLine("\n¡Contraseña aceptada!");
                }
                else
                {
                    // Si llega acá, es porque faltó algo. Mostramos exactamente qué fue:
                    Console.WriteLine("Error. A tu contraseña le falta:");

                    if (tieneLargo == false)
                    {
                        Console.WriteLine("- Tener al menos 8 caracteres.");
                    }

                    if (tieneMayuscula == false)
                    {
                        Console.WriteLine("- Tener al menos una letra mayúscula.");
                    }

                    if (tieneNumero == false)
                    {
                        Console.WriteLine("- Tener al menos un número.");
                    }
                }
            }

            Console.WriteLine("\nPresioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}