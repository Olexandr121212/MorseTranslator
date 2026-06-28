using MorseTranslator.Logic;

namespace MorseTranslator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine("1. Текст -> Азбука Морз");
                Console.WriteLine("2. Азбука Морзе -> Текст");
                Console.WriteLine("3. Вийти з програми");
                Console.Write("> ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.Write("Введіть текст (англійською): ");
                        string textInput = Console.ReadLine();

                        string morseResult = Translator.ToMorse(textInput);

                        Console.WriteLine("\nРезультат:");
                        Console.WriteLine(morseResult);
                        Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("Введіть код Морзе (розділяйте літери пробілом, а слова символом /):");
                        string morseInput = Console.ReadLine();

                        string textResult = Translator.FromMorse(morseInput);

                        Console.WriteLine("\nРезультат:");
                        Console.WriteLine(textResult);
                        Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
                        Console.ReadKey();
                        break;

                    case "3":
                        keepRunning = false;
                        break;

                    default:
                        Console.WriteLine("\nНеправильний вибір!");
                        Thread.Sleep(1500);
                        break;
                }
            }
        }
    }
}