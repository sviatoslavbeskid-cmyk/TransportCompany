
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

            const int capacity = 100;
            double[] distances = new double[capacity];
            int count = 0;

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
                    case "4":
                        double distance = ReadDouble("Відстань рейсу (км, 1..5000): ", 1.0, 5000.0);
                        AddValue(distances, ref count, distance, capacity);
                        Console.WriteLine($"Зараз у масиві записів: {count}");
                        Pause();
                        break;
                    case "5":
                        int number = ReadInt("Номер запису для видалення: ", 1, capacity);
                        RemoveAt(distances, ref count, number - 1);
                        Pause();
                        break;
                    case "6":
                        PrintValues(distances, count);
                        Statistics(distances, count, out double sum, out double average);
                        Console.WriteLine($"Сумарний пробіг: {sum:F1} км | Середній: {average:F1} км");

                        if (FindMax(distances, count, out double maxValue, out int maxNumber))
                            Console.WriteLine($"Найдовший рейс: №{maxNumber} — {maxValue:F1} км");
                        else
                            Console.WriteLine("Масив порожній: максимум не визначено.");

                        Pause();
                        break;
                    case "7": RunValueVsRefDemo(); Pause(); break;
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
            Console.WriteLine("4 — Додати значення");
            Console.WriteLine("5 — Видалити за номером");
            Console.WriteLine("6 — Показати статистику");
            Console.WriteLine("7 — Дослід: значення проти посилання");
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

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Неправильний номер запису.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0;
        }

        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Відстань (км)",15}");
            Console.WriteLine(new string('-', 22));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],15:F1}");
            }

            Console.WriteLine();
        }

        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        static bool FindMax(double[] values, int count, out double maxValue, out int maxNumber)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxNumber = 0;
                return false;
            }

            maxValue = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxNumber = i + 1;
                }
            }

            return true;
        }

        static void TryChangeInt(int number)
        {
            number += 100;
        }

        static void ChangeFirstElement(int[] numbers)
        {
            numbers[0] += 100;
        }

        static void RunValueVsRefDemo()
        {
            int tripCount = 50;
            int[] tripDistances = { 50, 70, 90 };

            Console.WriteLine($"До виклику: tripCount = {tripCount}, tripDistances[0] = {tripDistances[0]}");
            TryChangeInt(tripCount);
            ChangeFirstElement(tripDistances);
            Console.WriteLine($"Після виклику: tripCount = {tripCount}, tripDistances[0] = {tripDistances[0]}");
        }

        static double CalculateDeliveryCost(double distance)
        {
            return 450.0 + distance * 28.5 + Math.Sqrt(distance) * 15.0;
        }

        static void ShowDeliveryCostTable()
        {
            Console.WriteLine("=== Таблиця вартості перевезення залежно від відстані ===");

            double from = ReadDouble("Початкова відстань (км, 1..5000): ", 1.0, 5000.0);
            double to = ReadDouble($"Кінцева відстань (км, {from}..10000): ", from, 10000.0);
            double step = ReadDouble("Крок (км, 0.5..1000): ", 0.5, 1000.0);

            Console.WriteLine();
            PrintDeliveryCostTable(from, to, step);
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

            int rows = ReadInt("Введіть кількість автомобілів (1..30): ", 1, 30);
            int cols = ReadInt("Введіть кількість робочих днів (1..31): ", 1, 31);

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
