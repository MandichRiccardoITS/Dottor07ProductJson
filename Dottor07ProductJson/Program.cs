using Dottor07ProductJson;
using System.Text.Json;
static void WriteColoredLine(string message, ConsoleColor color)
{
    ConsoleColor previousColor = Console.ForegroundColor;
    Console.ForegroundColor = color;
    Console.WriteLine(message);
    Console.ForegroundColor = previousColor;
}

List<Product> basket;
if (File.Exists("product.json"))
{
    WriteColoredLine("Loading existing basket from product.json", ConsoleColor.Gray);
    string jsonString = File.ReadAllText("product.json");
    basket = JsonSerializer.Deserialize<List<Product>>(jsonString) ?? new();
}
else
{
    basket = new List<Product>();
}

bool run = true;
string opt = """
    0 - Exit
    1 - Aggiungi un prodotto
    2 - svuota il carrello
    3 - Visualizza il carrello
    """;
while (run)
{
    WriteColoredLine(opt, ConsoleColor.Blue);
    if (int.TryParse(Console.ReadLine(), out int o))
    {
        switch (o)
        {
            case 0:
                run = false;
                break;
            case 1:
                bool valid = false;
                string name;
                int quantity;
                do
                {
                    Console.Write("Nome prodotto: ");
                    name = Console.ReadLine() ?? "";
                    Console.Write("Quantità: ");
                    if (int.TryParse(Console.ReadLine(), out quantity))
                    {
                        if (quantity <= 0)
                        {
                            WriteColoredLine("La quantità deve essere maggiore di zero", ConsoleColor.Red);
                            break;
                        }
                        else
                        {
                            valid = true;
                        }

                    }
                    else
                    {
                        WriteColoredLine("Quantità non valida", ConsoleColor.Red);
                        break;
                    }
                } while (!valid);
                basket.Add(new Product(name, quantity));
                File.WriteAllLines("product.json", [JsonSerializer.Serialize<List<Product>>(basket)]);
                break;
            case 2:
                basket.Clear();
                File.WriteAllLines("product.json", [JsonSerializer.Serialize<List<Product>>(basket)]);
                WriteColoredLine("Carrello svuotato", ConsoleColor.Yellow);
                break;
            case 3:
                if (basket.Count == 0)
                {
                    WriteColoredLine("il carrello è vuoto", ConsoleColor.Green);
                }
                else
                {
                    WriteColoredLine("Contenuto del carrello:", ConsoleColor.Green);
                    foreach (Product p in basket)
                    {
                        Console.WriteLine(p);
                    }
                }
                break;
            default:
                WriteColoredLine("Scelta non valida", ConsoleColor.Red);
                break;
        }
    }
    else
    {
        WriteColoredLine("Input non valido", ConsoleColor.Red);
    }
}