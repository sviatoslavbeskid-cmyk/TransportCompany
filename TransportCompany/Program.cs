using System;
using System.Globalization;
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
                case "2":
                    AddTrip(
                        tripIds, drivers, vehicles, origins, destinationIds,
                        dates, distances, cargoWeights, fuelUsages,
                        ref count, ref nextId);
                    break;
                case "1":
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

    static void AddTrip(
        int[] tripIds,
        string[] drivers,
        string[] vehicles,
        string[] origins,
        int[] destinationIds,
        DateTime[] dates,
        double[] distances,
        double[] cargoWeights,
        string[] fuelUsages,
        ref int count,
        ref int nextId)
    {
        if (count == Capacity)
        {
            Console.WriteLine("Сховище заповнене.");
            return;
        }

        string driver = ReadText("Водій: ");
        string vehicle = ReadText("Автомобіль: ");
        string origin = ReadText("Пункт відправлення: ");
        int destinationId = ReadInt("Код пункту призначення (1-20): ", 1, 20);
        DateTime date = ReadDate("Дата (дд.мм.рррр): ");
        double distance = ReadDouble("Відстань, км: ", 0.1, 100000);
        double cargoWeight = ReadDouble("Вага вантажу, т: ", 0, 200);
        string fuelUsage = ReadFuelText("Витрата пального, л: ");

        tripIds[count] = nextId;
        drivers[count] = driver;
        vehicles[count] = vehicle;
        origins[count] = origin;
        destinationIds[count] = destinationId;
        dates[count] = date;
        distances[count] = distance;
        cargoWeights[count] = cargoWeight;
        fuelUsages[count] = fuelUsage;

        count++;
        nextId++;

        Console.WriteLine($"Додано рейс №{tripIds[count - 1]}.");
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (input.Length >= 2)
            {
                return input;
            }

            Console.WriteLine("Потрібен текст не коротший за 2 символи.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
        }
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (TryParseNumber(input, out double value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Потрібне число від {min} до {max}.");
        }
    }

    static string ReadFuelText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (TryParseNumber(input, out double value) && value >= 0 && value <= 50000)
            {
                return value.ToString("0.##", CultureInfo.InvariantCulture);
            }

            Console.WriteLine("Введіть невід'ємну витрату пального в літрах (наприклад, 78.5).");
        }
    }

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            bool ok = DateTime.TryParseExact(
                input,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date);

            if (ok && date.Year >= 1900 && date.Date <= DateTime.Today)
            {
                return date;
            }

            Console.WriteLine("Потрібна реальна дата у форматі дд.мм.рррр, не в майбутньому.");
        }
    }

    static bool TryParseNumber(string raw, out double value)
    {
        string normalized = raw.Trim().Replace(',', '.');
        return double.TryParse(
            normalized,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value);
    }

    static void Pause()
    {
        Console.Write("\nНатисніть Enter, щоб продовжити...");
        Console.ReadLine();
    }
}
