using System.IO.IsolatedStorage;

namespace Övning_2___Flow_Control
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Välkommen till huvudmenyn!");
            Console.WriteLine("Du kan navigera i menyn nedan genom att skriva in en siffra för den funktionen du vill testa.");

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Ungdom eller pensionär");
                Console.WriteLine("2. Upprepa tio gånger");
                Console.WriteLine("3. Det tredje ordet");
                Console.WriteLine("0. Avsluta");

                Console.Write("Ditt val: ");
                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        YouthOrPensionerMenu();
                        break;
                    case "2":
                        RepeatTenTimes();
                        break;
                    case "3":
                        TheThirdWord();
                        break;
                    case "0":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Ogiltigt kommando. Vänligen försök igen.");
                        break;
                }
            }
        }
        static void YouthOrPensionerMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. En person");
                Console.WriteLine("2. Grupp");
                Console.WriteLine("0. Tillbaka");

                Console.Write("Ditt val: ");
                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        YouthOrPensioner();
                        return;
                    case "2":
                        YouthOrPensionerGroup();
                        return;
                    case "0":
                        return;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Ogiltigt kommando. Vänligen försök igen.");
                        break;
                }
            }
        }
        static void YouthOrPensioner()
        {
            Console.WriteLine();
            Console.Write("Ange din ålder: ");
            int age = int.TryParse(Console.ReadLine(), out var result) ? result : -1;
            if (age < 0)
            {
                Console.WriteLine();
                Console.WriteLine("Ogiltig ålder. Vänligen ange en giltig ålder.");
            }
            else if (age < 5 || age > 100)
            {
                Console.WriteLine();
                Console.WriteLine("Gratis inträde");
            }
            else if (age < 20 && age >= 5)
            {
                Console.WriteLine();
                Console.WriteLine("Ungdomspris: 80kr");
            }
            else if (age > 64)
            {
                Console.WriteLine();
                Console.WriteLine("Pensionärspris: 90kr");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Standardpris: 120kr");
            }
        }
        static void YouthOrPensionerGroup()
        {
            Console.WriteLine();
            Console.Write("Ange antal personer i gruppen: ");
            int groupSize = int.TryParse(Console.ReadLine(), out var result) ? result : -1;
            if (groupSize <= 0)
            {
                Console.WriteLine();
                Console.WriteLine("Ogiltig gruppstorlek. Vänligen ange en giltig storlek.");
                return;
            }
            int totalPrice = 0;
            int totalFree = 0;
            int totalYouth = 0;
            int totalPensioner = 0;
            int totalAdult = 0;
            for (int i = 0; i < groupSize; i++)
            {
                Console.WriteLine();
                Console.Write($"Ange ålder för person {i + 1}: ");
                int age = int.TryParse(Console.ReadLine(), out var ageResult) ? ageResult : -1;
                if (age < 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Ogiltig ålder. Vänligen ange en giltig ålder.");
                    i--;
                    continue;
                }
                else if(age < 5 || age > 100)
                {
                    totalPrice += 0;
                    totalFree += 1;
                }
                else if (age < 20)
                {
                    totalPrice += 80;
                    totalYouth += 1;
                }
                else if (age > 64)
                {
                    totalPrice += 90;
                    totalPensioner += 1;
                }
                else
                {
                    totalPrice += 120;
                    totalAdult += 1;
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Antal personer: {groupSize}");
            Console.WriteLine($"Antal gratis:{totalFree} | Antal ungdomar:{totalYouth} | Antal vuxna:{totalAdult} | Antal pensionärer:{totalPensioner}");
            Console.WriteLine($"Totalpris för gruppen: {totalPrice}kr");
        }

        static void RepeatTenTimes()
        {
            Console.WriteLine();
            Console.Write("Ange text som du vill ska upprepas:");
            string input = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine();
                Console.WriteLine("Ingen text angiven.");
            }
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine();
                Console.Write($"{i + 1}.{input} ");
            }
        }

        static void TheThirdWord()
        {
            Console.WriteLine();
            Console.Write("Ange en mening: ");
            string[] words = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

            if(words.Length < 3)
            {
                Console.WriteLine();
                Console.WriteLine("Du måste ange en mening som innehåller minst 3 ord.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{words[2]}");
        }
    }
}
