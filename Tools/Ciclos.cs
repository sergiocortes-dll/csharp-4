namespace csharp_4.Tools;

public class Ciclos
{
    public static void Run()
    {
        int successCounter = 0;
        List<int> successes = new List<int>();
        int failsCounter = 0;
        
        while (true)
        {
            Console.Write("Escribe un número:\n> ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int counter))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Número inválido.");
                failsCounter++;
                Console.ForegroundColor = ConsoleColor.Black;
                continue;
            }

            int inputRes = Convert.ToInt32(input);

            if (inputRes == 0) break;
            
            successes.Add(inputRes);
            successCounter++;
        }
        
        Console.WriteLine($"Aciertos: {successCounter}");
        Console.WriteLine($"Fallos: {failsCounter}");
        Console.WriteLine($"Suma total: {successes.Sum()}");
        Console.ReadLine();
    }
}