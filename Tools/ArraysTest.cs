using System.Collections;

namespace csharp_4.Tools;


public class Message
{
    public string hola { get; set; }
}

public class ArraysTest
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Bienvenido a Arrays ===");
            Console.WriteLine("\"0\" para volver al menú principal.");
            Console.WriteLine("\"Enter\" para repetir.\n");
            
            
            Message[] arrays = new Message[]
            {
                new Message { hola = "Hola" },
                new Message { hola = "Hola 2"},
                new Message { hola = "Hola 3"}
            };

            Console.WriteLine(arrays);
            foreach (var message in arrays)
            {
                Console.WriteLine(message.hola);
            }

            List<Message> arrays2 = new List<Message>
            {
                new Message { hola = "Hola" },
                new Message { hola = "Hola 2" },
                new Message { hola = "Hola 3" }
            };
        
            Console.WriteLine(arrays2);
            foreach (var message in arrays2)
            {
                Console.WriteLine(message.hola);
            }

            Dictionary<string, string>[] arrays3 = new Dictionary<string, string>[]
            {
                new Dictionary<string, string> { { "hola", "Hola" } },
                new Dictionary<string, string> { { "hola", "Hola 2" } },
                new Dictionary<string, string> { { "hola", "Hola 3" } },
            };
        
            Console.WriteLine(arrays3);
            foreach (var dict in arrays3)
            {
                Console.WriteLine(dict["hola"]);
            }
            
            ArrayList arrays4 = new ArrayList();

            arrays4.Add(new Message { hola = "Hola" });
            arrays4.Add(new Message { hola = "Hola 2" });
            arrays4.Add(new Message { hola = "Hola 3" });
        
            Console.WriteLine(arrays4);
            
            Console.Write("> ");
            string input = Console.ReadLine();
            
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
                case 0:
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opcion no valida");
                    Console.ForegroundColor = ConsoleColor.Black;
                    continue;
            }
        }
    }
}