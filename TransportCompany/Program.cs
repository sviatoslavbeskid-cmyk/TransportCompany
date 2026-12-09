using System;
using System.Text;

class Program
{
    const int Capacity = 100;

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        int[] tripIds = new int[Capacity];
        string[] drivers = new string[Capacity];
        string[] vehicles = new string[Capacity];
        string[] origins = new string[Capacity];
        int[] destinationIds = new int[Capacity];
        DateTime[] dates = new DateTime[Capacity];
        double[] distances = new double[Capacity];
        double[] cargoWeights = new double[Capacity];
        string[] fuelUsages = new string[Capacity];

        int count = 0;
        int nextId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Транспортна компанія ===");
            Console.WriteLine("1 - показати всі записи      6 - зведена таблиця");
            Console.WriteLine("2 - додати запис             7 - зберегти у файл");
            Console.WriteLine("3 - знайти за умовою         8 - завантажити з файлу");
            Console.WriteLine("4 - змінити запис            9 - експорт у CSV");
            Console.WriteLine("5 - видалити запис           10 - заповнити тестовими даними");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");

            string choice = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                case "8":
                case "9":
                case "10":
                    Console.WriteLine("Поки не зроблено.");
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }

            Pause();
        }
    }

    static void Pause()
    {
        Console.Write("\nНатисніть Enter, щоб продовжити...");
        Console.ReadLine();
    }
}
