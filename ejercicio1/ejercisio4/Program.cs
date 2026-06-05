using System;

namespace PiedraPapelTijera
{
    class Program
    {
        static void Main(string[] args)
        {
            int puntosUsuario = 0;
            int puntosPc = 0;

            // Esta herramienta nos sirve para que la PC elija un número al azar
            Random generadorAleatorio = new Random();

            Console.WriteLine("=== PIEDRA, PAPEL O TIJERA ===");
            Console.WriteLine("¡El primero en ganar 2 rondas es el campeón!\n");

            // El juego sigue mientras ninguno de los dos haya llegado a 2 puntos
            while (puntosUsuario < 2 && puntosPc < 2)
            {
                Console.WriteLine("Elegí: piedra, papel o tijera");
                Console.Write("Tu elección: ");

                // Leemos lo que escribe el usuario, lo pasamos a minúsculas y le sacamos los espacios extra
                string eleccionUsuario = Console.ReadLine().ToLower().Trim();

                // Validamos que haya escrito bien la palabra
                if (eleccionUsuario != "piedra" && eleccionUsuario != "papel" && eleccionUsuario != "tijera")
                {
                    Console.WriteLine("Mmm, opción no válida. Asegurate de escribir bien la palabra.\n");
                    continue; // Esto hace que vuelva a empezar esta vuelta del ciclo sin sumar puntos
                }

                // La PC elige un número del 1 al 3 (el 4 no se incluye)
                int numeroPc = generadorAleatorio.Next(1, 4);
                string eleccionPc = "";

                if (numeroPc == 1) eleccionPc = "piedra";
                else if (numeroPc == 2) eleccionPc = "papel";
                else if (numeroPc == 3) eleccionPc = "tijera";

                Console.WriteLine("La PC eligió: " + eleccionPc);

                // Determinamos quién gana la ronda
                if (eleccionUsuario == eleccionPc)
                {
                    Console.WriteLine("¡Es un empate! Nadie suma puntos.");
                }
                else if (
                    (eleccionUsuario == "piedra" && eleccionPc == "tijera") ||
                    (eleccionUsuario == "papel" && eleccionPc == "piedra") ||
                    (eleccionUsuario == "tijera" && eleccionPc == "papel")
                )
                {
                    Console.WriteLine("¡Ganaste esta ronda!");
                    puntosUsuario = puntosUsuario + 1;
                }
                else
                {
                    Console.WriteLine("La PC gana esta ronda.");
                    puntosPc = puntosPc + 1;
                }

                // Mostramos cómo va el partido
                Console.WriteLine("Marcador -> Vos: " + puntosUsuario + " | PC: " + puntosPc + "\n");
            }

            // Una vez que el bucle termina, vemos quién llegó a los 2 puntos
            Console.WriteLine("=============================");
            if (puntosUsuario == 2)
            {
                Console.WriteLine(" ¡FELICITACIONES! SOS EL CAMPEÓN ");
            }
            else
            {
                Console.WriteLine(" LA COMPUTADORA ES LA CAMPEONA. ¡Mejor suerte la próxima! ");
            }
            Console.WriteLine("=============================");

            Console.WriteLine("\nPresioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}