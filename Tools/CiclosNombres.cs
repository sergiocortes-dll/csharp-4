namespace csharp_4.Tools;

public class CiclosNombres
{
    static int HandleGender()
    {
        while (true)
        {
            Console.Write("Género: (m/f)");
            string gender = Console.ReadLine();

            if (gender.Contains("f"))
            {
                return 1;
            }

            if (gender.Contains("m"))
            {
                return 2;
            };
            
            Console.WriteLine("Ingresa un género válido");
        }
    }

    static void HandleDebt(string name, int count)
    {
        string formattedName = name.ToLower();
        if (formattedName.Contains("roberto") || formattedName.Contains("emilsen"))
        {
            Console.WriteLine($"{name} está reportado en data crédito.");
            Console.WriteLine($"{count} personas antes de usted.");
        }
    }
    
    public static void Run()
    {
        Console.ReadLine();
        List<string> male = new List<string>();
        List<string> female = new List<string>();
        
        int maleCount = 0, femaleCount = 0;
        
        while (true)
        {
            Console.Write("Ingrese el nombre:\n> ");
            string name = Console.ReadLine();

            int genderResponse = HandleGender();
            
            switch (genderResponse)
            {
                case 1:
                    female.Add(name);
                    HandleDebt(name, femaleCount);
                    femaleCount++;
                    break;
                case 2:
                    male.Add(name);
                    HandleDebt(name, maleCount);
                    maleCount++;
                    break;
                default:
                    Console.WriteLine("Ocurrio un error, intentalo de nuevo\nPresiona \"Enter\" para continuar...");
                    Console.ReadLine();
                    continue;
            }
            
            Console.WriteLine("¿Añadir otro? (s/n)\n> ");
            string more = Console.ReadLine();

            if (more.Contains("s"))
            {
                continue;
            }

            break;
        }
    }
}