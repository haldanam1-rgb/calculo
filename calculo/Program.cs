using System;

class Program
{
    // Función recursiva para calcular el factorial
    static long Factorial(int n)
    {
        if (n == 0 || n == 1)
            return 1;
        else
            return n * Factorial(n - 1);
    }

    static void Main()
    {
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\nMENÚ DE OPCIONES:");
            Console.WriteLine("1. Mostrar Nombre Completo");
            Console.WriteLine("2. Mostrar Carné");
            Console.WriteLine("3. Mostrar DPI");
            Console.WriteLine("4. Fecha de Nacimiento");
            Console.WriteLine("5. Calcular Factorial de un Número");
            Console.WriteLine("6. Salir");
            Console.Write("Ingrese una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Nombre Completo: Hillary [Aldana MORALES ]");
                    break;

                case "2":
                    Console.WriteLine("Carné: [17902411898]");
                    break;

                case "3":
                    Console.WriteLine("DPI: [11111111111111]");
                    break;

                case "4":
                    Console.WriteLine("Fecha de Nacimiento: [6 de febrero]");
                    break;

                case "5":
                    Console.Write("Ingrese un número entero positivo: ");
                    string entrada = Console.ReadLine();
                    if (int.TryParse(entrada, out int numero) && numero >= 0)
                    {
                        long resultado = Factorial(numero);
                        Console.WriteLine($"El factorial de {numero} es: {resultado}");
                    }
                    else
                    {
                        Console.WriteLine("Error: Debe ingresar un número entero positivo.");
                    }
                    break;

                case "6":
                    continuar = false;
                    Console.WriteLine("Fin del programa.");
                    break;

                default:
                    Console.WriteLine("Opción inválida. Intente nuevamente.");
                    break;
            }
            |
            if (continuar)
            {
                Console.Write("\n¿Desea realizar otra operación? (S/N): ");
                string respuesta = Console.ReadLine();
                if (respuesta.ToUpper() != "S")
                {
                    continuar = false;
                    Console.WriteLine("Fin del programa.");
                }
            }
        }
    }
}
