using System;
using csharp_4.Tools;

namespace csharp_4;
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Día 3 - C# ===");
            Console.WriteLine("1. Arrays (test)");
            Console.WriteLine("2. Arrays");
            Console.WriteLine("3. Ciclos");
            Console.WriteLine("4. Ciclos (Nombres)");
            
            Console.Write("Selecciona una opcion:\n> ");
            string input =  Console.ReadLine();

            if (!int.TryParse(input, out int opcion))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Opcion no valida");
                Console.ForegroundColor = ConsoleColor.Black;
                continue;
            }

            int inputRes = Convert.ToInt32(input);

            switch (inputRes)
            {
                case 1:
                    ArraysTest.Run();
                    break;
                case 2:
                    Arrays.Run();
                    break;
                case 3:
                    Ciclos.Run();
                    break;
                case 4:
                    CiclosNombres.Run();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción no valida");
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.ReadLine();
                    continue;
            }
        }
    }
}