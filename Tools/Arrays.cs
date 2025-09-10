using System.Reflection;

namespace csharp_4.Tools;

public class User
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
}
public class Arrays
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Bienvenido a Arrays ===");
            Console.WriteLine("\"0\" para volver al menú principal.");
            Console.WriteLine("\"Enter\" para repetir.\n");

            User user1 = new User
            {
                Name = "Ana",
                Age = 10,
                Email = "ana@gmail.com"
            };

            // for (int i = 0; i <= 50; i += 3)
            // {
            //     Console.WriteLine($"{i} - {(i % 2 == 0 ? "Par" : "Impar")}");
            // }
            
            Console.WriteLine(user1.Name);

            Type userType = typeof(User);

            foreach (var prop in userType.GetProperties())
            {
                string propName = prop.Name;
                Type propType = prop.PropertyType;
                object? propValue = prop.GetValue(user1);

                Console.WriteLine($"{propName} ({propType.Name}): {propValue}");
            }

            
            List<string> names = new List<string> { "Ana", "Luis", "Carlos" };

            Console.WriteLine(string.Join(", ", names));
            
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