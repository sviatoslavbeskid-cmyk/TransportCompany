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
                Console.WriteLine("=== Транспортна компанія ===");
                Console.WriteLine("1 — Довідка про систему та поля сутності");
                Console.WriteLine("2 — Розрахунок вартості перевезення за відстанню (табулювання)");
                Console.WriteLine("3 — Зведена таблиця вантажообігу (вкладені цикли)");
                Console.WriteLine("0 — Вихід");
                Console.Write("\nВаш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowDeliveryCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowCargoWorkloadTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;
                    default:
                        Console.WriteLine("Помилка: такого пункту меню не існує. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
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

        static void ShowDeliveryCostTable()
        {
            Console.WriteLine("=== Таблиця вартості перевезення залежно від відстані ===");
            Console.WriteLine("(Базова подача авто: 450 грн + 28.5 грн/км + коефіцієнт за складність маршруту)\n");

            double from = 10.0;
            double to = 100.0;
            double step = 10.5;

            Console.WriteLine($"{"Відстань (км)",15} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 34));

            for (double distance = from; distance <= to + 1e-9; distance += step)
            {
                double cost = 450.0 + distance * 28.5 + Math.Sqrt(distance) * 15.0;
                Console.WriteLine($"{distance,15:F2} | {cost,16:F2}");
            }
        }

        static void ShowCargoWorkloadTable()
        {
            Console.WriteLine("Функція ще в розробці.");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
