using System;

namespace AnalizadorDeFrases
{
    class Program
    {
        static void Main(string[] args)
        {
            string frase = "";
            string opcion = "";

            // El bucle principal del menú. Se repite mientras no elijas la opción 5.
            while (opcion != "5")
            {
                Console.Clear(); // Limpiamos la consola en cada vuelta para que quede prolijo
                Console.WriteLine("=== MENÚ DE ANÁLISIS DE FRASES ===");

                // Un pequeño detalle para ver qué frase está guardada
                if (frase == "")
                {
                    Console.WriteLine("Frase actual: (Ninguna)");
                }
                else
                {
                    Console.WriteLine("Frase actual: " + frase);
                }

                Console.WriteLine("----------------------------------");
                Console.WriteLine("1. Ingresar una frase");
                Console.WriteLine("2. Ver cuántas vocales tiene");
                Console.WriteLine("3. Ver cuántas consonantes tiene");
                Console.WriteLine("4. Ver cuántas palabras tiene");
                Console.WriteLine("5. Salir");
                Console.Write("\nElegí una opción: ");

                opcion = Console.ReadLine();
                Console.WriteLine(); // Dejamos un renglón en blanco por prolijidad

                // Empezamos a evaluar qué eligió el usuario
                if (opcion == "1")
                {
                    Console.Write("Ingresá tu frase: ");
                    frase = Console.ReadLine();
                    Console.WriteLine("¡Frase guardada con éxito!");
                }
                else if (opcion == "2")
                {
                    if (frase == "")
                    {
                        Console.WriteLine("Error: Primero tenés que ingresar una frase (Opción 1).");
                    }
                    else
                    {
                        int vocales = 0;
                        string fraseMinuscula = frase.ToLower(); // Pasamos todo a minúscula para que sea más fácil comparar

                        foreach (char letra in fraseMinuscula)
                        {
                            // char.IsLetter verifica que sea una letra (ignora números, comas, espacios, etc.)
                            if (char.IsLetter(letra))
                            {
                                // Sumamos también las que tienen tilde por las dudas
                                if (letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u' ||
                                    letra == 'á' || letra == 'é' || letra == 'í' || letra == 'ó' || letra == 'ú')
                                {
                                    vocales = vocales + 1;
                                }
                            }
                        }
                        Console.WriteLine("La frase tiene " + vocales + " vocales.");
                    }
                }
                else if (opcion == "3")
                {
                    if (frase == "")
                    {
                        Console.WriteLine("Error: Primero tenés que ingresar una frase (Opción 1).");
                    }
                    else
                    {
                        int consonantes = 0;
                        string fraseMinuscula = frase.ToLower();

                        foreach (char letra in fraseMinuscula)
                        {
                            if (char.IsLetter(letra))
                            {
                                // Si ES una letra, pero NO es ninguna de las vocales, entonces por descarte es consonante
                                if (!(letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u' ||
                                      letra == 'á' || letra == 'é' || letra == 'í' || letra == 'ó' || letra == 'ú'))
                                {
                                    consonantes = consonantes + 1;
                                }
                            }
                        }
                        Console.WriteLine("La frase tiene " + consonantes + " consonantes.");
                    }
                }
                else if (opcion == "4")
                {
                    if (frase == "")
                    {
                        Console.WriteLine("Error: Primero tenés que ingresar una frase (Opción 1).");
                    }
                    else
                    {
                        // .Split corta el texto usando los espacios. 
                        // RemoveEmptyEntries evita que cuente espacios dobles como si fueran palabras fantasma.
                        string[] palabras = frase.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                        Console.WriteLine("La frase tiene " + palabras.Length + " palabras.");
                    }
                }
                else if (opcion == "5")
                {
                    Console.WriteLine("Saliendo del programa... ¡Nos vemos!");
                }
                else
                {
                    Console.WriteLine("Opción no válida. Por favor, ingresá un número del 1 al 5.");
                }

                // Hacemos una pausa para que el usuario pueda leer el resultado antes de limpiar la pantalla
                if (opcion != "5")
                {
                    Console.WriteLine("\nPresioná cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }
            }
        }
    }
}