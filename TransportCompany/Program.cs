using System;
using System.Text;

namespace TransportCompany
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowDeliveryCostTable(); Pause(); break;
                    case "3": ShowCargoWorkloadTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Транспортна компанія ===");
            Console.WriteLine("1 — Довідка про систему та поля сутності");
            Console.WriteLine("2 — Розрахунок вартості перевезення за відстанню (табулювання)");
            Console.WriteLine("3 — Зведена таблиця вантажообігу (вкладені цикли)");
            Console.WriteLine("0 — Вихід");
            Console.Write("\nВаш вибір: ");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Транспортна компанія (Варіант 32)");
            Console.WriteLine("Сутності: Користувач, Рейс (головна), Пункт призначення (довідник).");
            Console.WriteLine("\nПоля головної сутності «Рейс» (9 полів):");
            Console.WriteLine("  1. int      — номер рейсу");
            Console.WriteLine("  2. string   — водій");
            Console.WriteLine("  3. string   — автомобіль");
            Console.WriteLine("  4. string   — пункт відправлення");
            Console.WriteLine("  5. int      — код (пункт призначення, з довідника)");
            Console.WriteLine("  6. DateTime — дата");
            Console.WriteLine("  7. double   — відстань");
            Console.WriteLine("  8. double   — вага вантажу");
            Console.WriteLine("  9. string   — витрата пального");
            Console.WriteLine("\nПідсумкова величина: витрата пального на 100 км по кожному автомобілю.");
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double CalculateDeliveryCost(double distance)
        {
            return 450.0 + distance * 28.5 + Math.Sqrt(distance) * 15.0;
        }

        static void ShowDeliveryCostTable()
        {
            Console.WriteLine("=== Таблиця вартості перевезення залежно від відстані ===");
            Console.WriteLine("(Базова подача авто: 450 грн + 28.5 грн/км + коефіцієнт за складність маршруту)\n");
            PrintDeliveryCostTable(10.0, 100.0, 10.5);
        }

        static void PrintDeliveryCostTable(double from, double to, double step)
        {
            if (step <= 0 || from > to)
            {
                Console.WriteLine("Некоректні межі або крок табулювання.");
                return;
            }

            Console.WriteLine($"{"Відстань (км)",15} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 34));

            for (double distance = from; distance <= to + 1e-9; distance += step)
            {
                double cost = CalculateDeliveryCost(distance);
                Console.WriteLine($"{distance,15:F2} | {cost,16:F2}");
            }
        }

        static double CalculateCargoTons(int row, int col)
        {
            return Math.Round(3.5 + (row * 1.4 + col * 0.9) % 8.5, 1);
        }

        static void ShowCargoWorkloadTable()
        {
            Console.WriteLine("=== Обсяг перевезених вантажів (тонн) по авто та днях ===");

            Console.Write("Введіть кількість автомобілів (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути цілим числом, більшим за 0.");
                return;
            }

            Console.Write("Введіть кількість робочих днів (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути цілим числом, більшим за 0.");
                return;
            }

            Console.WriteLine();
            PrintCargoWorkloadTable(rows, cols);
        }

        static void PrintCargoWorkloadTable(int rows, int cols)
        {
            Console.Write($"{"Авто / День",-12}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"День " + col,10}");
            }
            Console.WriteLine($"{"Разом",12}");
            Console.WriteLine(new string('-', 12 + cols * 10 + 12));

            double grandTotal = 0;

            for (int row = 1; row <= rows; row++)
            {
                Console.Write($"{"Авто #" + row,-12}");
                double rowSum = 0;

                for (int col = 1; col <= cols; col++)
                {
                    double tons = CalculateCargoTons(row, col);
                    rowSum += tons;
                    Console.Write($"{tons,10:F1}");
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,12:F1}");
            }

            Console.WriteLine(new string('-', 12 + cols * 10 + 12));

            Console.Write($"{"Всього",-12}");
            for (int col = 1; col <= cols; col++)
            {
                double colSum = 0;
                for (int row = 1; row <= rows; row++)
                {
                    colSum += CalculateCargoTons(row, col);
                }
                Console.Write($"{colSum,10:F1}");
            }
            Console.WriteLine($"{grandTotal,12:F1}");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
