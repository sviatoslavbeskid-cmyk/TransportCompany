using System;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    const int Cap = 100, DestCap = 20, UserCap = 50;
    const string CsvSep = ";";

    static int[] tripIds = new int[Cap], destIds = new int[Cap], userIds = new int[UserCap], hashes = new int[UserCap];
    static string[] drivers = new string[Cap], vehicles = new string[Cap], origins = new string[Cap], fuels = new string[Cap];
    static string[] dNames = new string[DestCap], logins = new string[UserCap], fNames = new string[UserCap], roles = new string[UserCap];
    static DateTime[] dates = new DateTime[Cap];
    static double[] dists = new double[Cap], weights = new double[Cap];
    static bool[] dAct = new bool[DestCap], uAct = new bool[UserCap];
    static int count = 0, nextId = 1, dCount = 0, nextDestId = 1, uCount = 0, nextUserId = 1, curUser = -1;
    static bool dirty = false;

    static void Main()
    {
        Console.InputEncoding = Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine($"Папка даних: {PathTo("")}\n");
        LoadAll();
        if (uCount == 0)
        {
            userIds[0] = nextUserId++; logins[0] = "admin"; hashes[0] = Hash("admin");
            fNames[0] = "Адміністратор"; roles[0] = "адміністратор"; uAct[0] = true;
            uCount = 1; dirty = true;
        }
        Pause();

        while (true)
        {
            curUser = AuthLoop();
            if (curUser < 0 || MainMenu()) return;
        }
    }

    static string PathTo(string f) => Path.Combine(AppContext.BaseDirectory, f);

    static string Escape(string? v)
    {
        if (v == null) return "";
        if (!v.Contains(CsvSep) && !v.Contains("\"") && !v.Contains("\n") && !v.Contains("\r")) return v;
        return "\"" + v.Replace("\"", "\"\"") + "\"";
    }

    static void ManageCsv()
    {
        if (!IsAdmin()) { Console.WriteLine("Лише для адміністратора."); return; }
        int m = ReadInt("1 - експорт у CSV, 2 - імпорт із CSV: ", 1, 2);
        if (m == 1) ExportCsv(); else ImportCsv();
    }

    static void ExportCsv()
    {
        string path = PathTo("trips.csv");
        string[] lines = new string[count + 1];
        lines[0] = string.Join(CsvSep, "Номер", "Водій", "Автомобіль", "Звідки", "Код_пункту", "Куди", "Дата", "Відстань_км", "Вантаж_т", "Пальне_л");

        for (int i = 0; i < count; i++)
        {
            lines[i + 1] = string.Join(CsvSep,
                tripIds[i], Escape(drivers[i]), Escape(vehicles[i]), Escape(origins[i]),
                destIds[i], Escape(DestName(destIds[i])), dates[i].ToString("dd.MM.yyyy"),
                dists[i].ToString("F2", CultureInfo.InvariantCulture),
                weights[i].ToString("F2", CultureInfo.InvariantCulture), Escape(fuels[i]));
        }

        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Вивантажено: {count} записів у {path}");
        }
        catch (DirectoryNotFoundException) { Console.WriteLine("Помилка: теку не знайдено."); }
        catch (UnauthorizedAccessException) { Console.WriteLine("Помилка: немає прав на запис у trips.csv."); }
        catch (IOException e) { Console.WriteLine($"Помилка запису ({e.Message}). Можливо, файл відкритий в Excel."); }
    }

    static void ImportCsv()
    {
        bool replace = ReadInt("1 - додати до наявних, 2 - замінити все сховище: ", 1, 2) == 2;
        string path = PathTo("trips.csv");
        string[] lines;

        try { lines = File.ReadAllLines(path, Encoding.UTF8); }
        catch (FileNotFoundException) { Console.WriteLine("Файл trips.csv не знайдено."); return; }
        catch (DirectoryNotFoundException) { Console.WriteLine("Теку з файлом не знайдено."); return; }
        catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на читання trips.csv."); return; }
        catch (IOException e) { Console.WriteLine($"Помилка читання ({e.Message}). Закрийте файл в Excel."); return; }

        if (replace) { count = 0; nextId = 1; }
        int read = 0, ok = 0, bad = 0, overflow = 0;
        string report = "";
        bool firstChecked = false;

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0) continue;
            string[] p = lines[i].Split(CsvSep);

            if (!firstChecked)
            {
                firstChecked = true;
                if (!int.TryParse(p[0].Trim().Trim('"'), out _)) continue;
            }

            read++;
            if (count == Cap) { overflow++; continue; }

            if (p.Length != 10)
            {
                bad++; report += $"  рядок {i + 1}: полів {p.Length} замість 10\n"; continue;
            }

            string drv = Norm(p[1].Trim('"')), veh = Norm(p[2].Trim('"')).ToUpper(), org = Norm(p[3].Trim('"'));
            if (!int.TryParse(p[0].Trim(), out int id) || id <= 0 || !IsName(drv) || !IsVeh(veh) || !IsName(org))
            {
                bad++; report += $"  рядок {i + 1}: некоректні текстові поля або код\n"; continue;
            }
            if (!int.TryParse(p[4].Trim(), out int dId) || dId <= 0)
            {
                bad++; report += $"  рядок {i + 1}: некоректний код пункту «{p[4]}»\n"; continue;
            }
            if (!DateTime.TryParseExact(p[6].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt) || dt.Year < 1900)
            {
                bad++; report += $"  рядок {i + 1}: дата «{p[6]}» не існує\n"; continue;
            }
            if (!double.TryParse(p[7].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double dst) || dst <= 0 ||
                !double.TryParse(p[8].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double wgt) || wgt < 0 ||
                !double.TryParse(Norm(p[9].Trim('"')).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double fl) || fl < 0)
            {
                bad++; report += $"  рядок {i + 1}: помилка у числових показниках\n"; continue;
            }

            tripIds[count] = replace ? id : nextId++;
            if (replace && id >= nextId) nextId = id + 1;
            drivers[count] = drv; vehicles[count] = veh; origins[count] = org;
            destIds[count] = dId; dates[count] = dt; dists[count] = dst; weights[count] = wgt;
            fuels[count] = fl.ToString("0.##", CultureInfo.InvariantCulture);
            count++; ok++;
        }

        if (ok > 0) dirty = true;
        Console.WriteLine($"\nПрочитано рядків: {read}\nПрийнято: {ok}\nВідкинуто: {bad}");
        if (report.Length > 0) Console.Write(report);
        if (overflow > 0) Console.WriteLine($"Поза межами сховища (переповнення): {overflow}");
    }

    static bool ConfirmExit()
    {
        if (!dirty) return true;
        Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні/скасувати): ");
        string a = Norm(Console.ReadLine()).ToLower();
        if (a == "так") { SaveAll(); return true; }
        return a == "ні";
    }

    static void SaveAll()
    {
        if (!IsAdmin()) { Console.WriteLine("Лише для адміністратора."); return; }
        try
        {
            string[] dl = new string[dCount];
            for (int i = 0; i < dCount; i++) dl[i] = $"{destIds[i]};{dNames[i]};{(dAct[i] ? "1" : "0")}";
            File.WriteAllLines(PathTo("destinations.txt"), dl, Encoding.UTF8);

            string[] tl = new string[count];
            for (int i = 0; i < count; i++)
                tl[i] = $"{tripIds[i]};{drivers[i]};{vehicles[i]};{origins[i]};{destIds[i]};{dates[i]:dd.MM.yyyy};{dists[i].ToString(CultureInfo.InvariantCulture)};{weights[i].ToString(CultureInfo.InvariantCulture)};{fuels[i]}";
            File.WriteAllLines(PathTo("trips.txt"), tl, Encoding.UTF8);

            string[] ul = new string[uCount];
            for (int i = 0; i < uCount; i++) ul[i] = $"{userIds[i]};{logins[i]};{hashes[i]};{fNames[i]};{roles[i]};{(uAct[i] ? "1" : "0")}";
            File.WriteAllLines(PathTo("users.txt"), ul, Encoding.UTF8);

            dirty = false;
            Console.WriteLine($"Збережено: довідник ({dCount}), рейси ({count}), користувачі ({uCount}).");
        }
        catch (IOException e) { Console.WriteLine($"Помилка збереження: {e.Message}"); }
    }

    static void LoadAll()
    {
        dCount = 0; count = 0; uCount = 0;
        if (File.Exists(PathTo("destinations.txt")))
        {
            foreach (string line in File.ReadAllLines(PathTo("destinations.txt"), Encoding.UTF8))
            {
                string[] p = line.Split(';');
                if (p.Length == 3 && int.TryParse(p[0], out int id) && dCount < DestCap)
                {
                    destIds[dCount] = id; dNames[dCount] = Norm(p[1]); dAct[dCount++] = p[2].Trim() == "1";
                    if (id >= nextDestId) nextDestId = id + 1;
                }
            }
        }
        if (File.Exists(PathTo("trips.txt")))
        {
            foreach (string line in File.ReadAllLines(PathTo("trips.txt"), Encoding.UTF8))
            {
                string[] p = line.Split(';');
                if (p.Length == 9 && int.TryParse(p[0], out int id) && int.TryParse(p[4], out int did) &&
                    DateTime.TryParseExact(p[5], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt) &&
                    double.TryParse(p[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double d) &&
                    double.TryParse(p[7], NumberStyles.Float, CultureInfo.InvariantCulture, out double w) && count < Cap)
                {
                    tripIds[count] = id; drivers[count] = p[1]; vehicles[count] = p[2]; origins[count] = p[3];
                    destIds[count] = did; dates[count] = dt; dists[count] = d; weights[count] = w; fuels[count++] = p[8];
                    if (id >= nextId) nextId = id + 1;
                }
            }
        }
        if (File.Exists(PathTo("users.txt")))
        {
            foreach (string line in File.ReadAllLines(PathTo("users.txt"), Encoding.UTF8))
            {
                string[] p = line.Split(';');
                if (p.Length == 6 && int.TryParse(p[0], out int id) && int.TryParse(p[2], out int h) && uCount < UserCap)
                {
                    userIds[uCount] = id; logins[uCount] = p[1]; hashes[uCount] = h;
                    fNames[uCount] = p[3]; roles[uCount] = p[4]; uAct[uCount++] = p[5].Trim() == "1";
                    if (id >= nextUserId) nextUserId = id + 1;
                }
            }
        }
        dirty = false;
        Console.WriteLine($"Завантажено: довідник ({dCount}), рейси ({count}), користувачі ({uCount}).");
    }
    static int AuthLoop()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Транспортна компанія ===\n1 - увійти\n2 - реєстрація\n0 - вихід");
            string c = Norm(Console.ReadLine());
            if (c == "1")
            {
                Console.Write("Логін: "); string l = Norm(Console.ReadLine());
                int h = Hash(ReadPass("Пароль: "));
                for (int i = 0; i < uCount; i++)
                    if (string.Equals(logins[i], l, StringComparison.OrdinalIgnoreCase) && hashes[i] == h && uAct[i]) return i;
                Console.WriteLine("Неправильний логін або пароль.");
            }
            else if (c == "2")
            {
                if (uCount == UserCap) { Console.WriteLine("Ліміт користувачів."); Pause(); continue; }
                Console.Write("Логін (3-20): "); string l = (Console.ReadLine() ?? "").Trim();
                bool dup = false;
                for (int i = 0; i < uCount; i++) if (string.Equals(logins[i], l, StringComparison.OrdinalIgnoreCase)) dup = true;
                if (l.Length < 3 || l.Length > 20 || l.Contains(' ') || dup) { Console.WriteLine("Логін некоректний або зайнятий."); Pause(); continue; }
                string p = ReadPass("Пароль (мін. 4): ");
                if (p.Length < 4) { Console.WriteLine("Пароль закороткий."); Pause(); continue; }
                userIds[uCount] = nextUserId++; logins[uCount] = l; hashes[uCount] = Hash(p);
                fNames[uCount] = ReadName("Прізвище та ім'я: ", 2, 40); roles[uCount] = "користувач"; uAct[uCount++] = true;
                dirty = true; Console.WriteLine("Користувача створено.");
            }
            else if (c == "0" && ConfirmExit()) return -1;
            Pause();
        }
    }
    static bool MainMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Транспортна компанія | {logins[curUser]} ({roles[curUser]}){(dirty ? " *" : "")} ===");
            if (IsAdmin())
                Console.WriteLine("1-всі  2-додати  3-пошук  4-змінити  5-видалити  6-зведена  7-зберегти\n8-завантажити  9-CSV  10-тестові  11-підсумки  12-довідник  13-коди  14-пароль  15-вихід з акаунту  0-вихід");
            else
                Console.WriteLine("1-всі  3-пошук  6-зведена  11-підсумки  13-коди  14-пароль  15-вихід з акаунту  0-вихід");
            string c = Norm(Console.ReadLine());
            Console.WriteLine();
            switch (c)
            {
                case "1": ShowTrips(); break;
                case "2": AddTrip(); break;
                case "3": SearchTrips(); break;
                case "4": EditTrip(); break;
                case "5": DeleteTrip(); break;
                case "6": ShowPivot(); break;
                case "7": SaveAll(); break;
                case "8": if (IsAdmin()) LoadAll(); break;
                case "9": ManageCsv(); break;
                case "10": Seed(); break;
                case "11": ShowSummary(); break;
                case "12": ManageDest(); break;
                case "13": InspectCodes(); break;
                case "14": ChangePass(); break;
                case "15": return false;
                case "0": if (ConfirmExit()) return true; break;
                default: Console.WriteLine("Невідомий пункт."); break;
            }
            Pause();
        }
    }
    static void ChangePass()
    {
        if (Hash(ReadPass("Поточний пароль: ")) != hashes[curUser]) { Console.WriteLine("Неправильний пароль."); return; }
        string p1 = ReadPass("Новий пароль (мін. 4): ");
        if (p1.Length < 4 || p1 != ReadPass("Повторіть: ")) { Console.WriteLine("Помилка зміни пароля."); return; }
        hashes[curUser] = Hash(p1); dirty = true; Console.WriteLine("Пароль змінено.");
    }
    static void InspectCodes()
    {
        Console.Write("Рядок: "); string s = Console.ReadLine() ?? "";
        for (int i = 0; i < s.Length; i++)
            Console.WriteLine($"{s[i],-5} код: {(int)s[i],-7} UTF-8 байтів: {Encoding.UTF8.GetByteCount(new char[] { s[i] })}");
        Console.WriteLine($"Length: {s.Length}, UTF-8 байтів: {Encoding.UTF8.GetByteCount(s)}");
    }
    static void ManageDest()
    {
        if (!IsAdmin()) return;
        int m = ReadInt("1-список, 2-додати, 3-вимкнути: ", 1, 3);
        if (m == 1) { for (int i = 0; i < dCount; i++) Console.WriteLine($"{destIds[i]}: {dNames[i]} ({(dAct[i] ? "акт" : "вимк")})"); return; }
        if (m == 2 && dCount < DestCap)
        {
            destIds[dCount] = nextDestId++; dNames[dCount] = ReadName("Назва: ", 2, 40); dAct[dCount++] = true; dirty = true;
        }
        else if (m == 3)
        {
            int idx = FindId(destIds, dCount, ReadInt("Код: ", 1, int.MaxValue));
            if (idx >= 0) { dAct[idx] = false; dirty = true; }
        }
    }
    static void AddTrip()
    {
        if (!IsAdmin() || count == Cap) return;
        for (int i = 0; i < dCount; i++) if (dAct[i]) Console.WriteLine($"{destIds[i]} - {dNames[i]}");
        int did = ReadInt("Код пункту: ", 1, int.MaxValue);
        int didx = FindId(destIds, dCount, did);
        if (didx < 0 || !dAct[didx]) { Console.WriteLine("Неактивний/неіснуючий код."); return; }
        tripIds[count] = nextId++;
        drivers[count] = ReadName("Водій: ", 2, 40);
        vehicles[count] = ReadVeh("Авто: ");
        origins[count] = ReadName("Звідки: ", 2, 40);
        destIds[count] = did;
        dates[count] = ReadDate("Дата (дд.мм.рррр): ");
        dists[count] = ReadDbl("Відстань: ", 0.1, 100000);
        weights[count] = ReadDbl("Вантаж: ", 0, 200);
        fuels[count++] = ReadDbl("Пальне: ", 0, 50000).ToString("0.##", CultureInfo.InvariantCulture);
        dirty = true;
    }
    static void ShowTrips()
    {
        if (count == 0) { Console.WriteLine("Порожньо."); return; }
        Console.WriteLine($"{"№",3} {Fit("Водій", 14)} {Fit("Авто", 10)} {Fit("Звідки", 11)} {Fit("Куди", 14)} {"Дата",10} {"Км",7} {"Т",6} {"Л",6}");
        for (int i = 0; i < count; i++)
            Console.WriteLine($"{tripIds[i],3} {Fit(drivers[i], 14)} {Fit(vehicles[i], 10)} {Fit(origins[i], 11)} {Fit(DestName(destIds[i]), 14)} {dates[i]:dd.MM.yyyy} {dists[i],7:F1} {weights[i],6:F1} {fuels[i],6}");
    }
    static void SearchTrips()
    {
        Console.Write("Пошук: "); string q = Norm(Console.ReadLine());
        for (int i = 0; i < count; i++)
            if (drivers[i].Contains(q, StringComparison.OrdinalIgnoreCase) || vehicles[i].Contains(q, StringComparison.OrdinalIgnoreCase) ||
            origins[i].Contains(q, StringComparison.OrdinalIgnoreCase) || DestName(destIds[i]).Contains(q, StringComparison.OrdinalIgnoreCase))
                Console.WriteLine($"№{tripIds[i]} {drivers[i]} | {vehicles[i]} | {origins[i]} -> {DestName(destIds[i])} | {dists[i]} км");
    }
    static void EditTrip()
    {
        if (!IsAdmin()) return;
        int idx = FindId(tripIds, count, ReadInt("Номер: ", 1, int.MaxValue));
        if (idx < 0) return;
        drivers[idx] = ReadName("Водій", 2, 40, drivers[idx]);
        vehicles[idx] = ReadVeh("Авто", vehicles[idx]);
        origins[idx] = ReadName("Звідки", 2, 40, origins[idx]);
        dates[idx] = ReadDate("Дата", dates[idx]);
        dists[idx] = ReadDbl("Км", 0.1, 100000, dists[idx]);
        dirty = true;
    }
    static void DeleteTrip()
    {
        if (!IsAdmin()) return;
        int idx = FindId(tripIds, count, ReadInt("Номер: ", 1, int.MaxValue));
        if (idx < 0) return;
        for (int i = idx; i < count - 1; i++)
        {
            tripIds[i] = tripIds[i + 1]; drivers[i] = drivers[i + 1]; vehicles[i] = vehicles[i + 1];
            origins[i] = origins[i + 1]; destIds[i] = destIds[i + 1]; dates[i] = dates[i + 1];
            dists[i] = dists[i + 1]; weights[i] = weights[i + 1]; fuels[i] = fuels[i + 1];
        }
        count--; dirty = true;
    }
    static void ShowPivot()
    {
        double[,] g = new double[dCount, 12];
        for (int k = 0; k < count; k++)
        {
            int r = FindId(destIds, dCount, destIds[k]);
            if (r >= 0) g[r, dates[k].Month - 1] += dists[k];
        }
        for (int i = 0; i < dCount; i++)
        {
            Console.Write($"{Fit(dNames[i], 14)}");
            for (int j = 0; j < 12; j++) Console.Write($"{g[i, j],6:F0}");
            Console.WriteLine();
        }
    }
    static void ShowSummary()
    {
        if (count == 0) return;
        double sum = 0;
        for (int i = 0; i < count; i++) sum += dists[i];
        Console.WriteLine($"Рейсів: {count}, Сума: {sum:F1} км, Середня: {sum / count:F1} км");
    }
    static void Seed()
    {
        if (!IsAdmin()) return;
        if (dCount == 0)
        {
            string[] dn = { "Львів", "Київ", "Одеса; порт" };
            for (int i = 0; i < dn.Length; i++) { destIds[dCount] = nextDestId++; dNames[dCount] = dn[i]; dAct[dCount++] = true; }
        }
        string[] sd = { "Коваль О.", "Мельник І.", "Савчук П." }, sv = { "AO1234BC", "AO5678BK", "AO9012BM" }, so = { "Ужгород", "Мукачево", "Львів" };
        for (int i = 0; i < 3 && count < Cap; i++)
        {
            tripIds[count] = nextId++; drivers[count] = sd[i]; vehicles[count] = sv[i]; origins[count] = so[i];
            destIds[count] = i + 1; dates[count] = new DateTime(2026, i + 1, 12); dists[count] = 300 + i * 250; weights[count] = 10 + i * 3;
            fuels[count++] = (90 + i * 70).ToString();
        }
        dirty = true; Console.WriteLine("Тестові дані додано.");
    }
    static int Hash(string s) { int h = 7; for (int i = 0; i < s.Length; i++) h = h * 31 + s[i]; return h; }
    static bool IsAdmin() => curUser >= 0 && roles[curUser] == "адміністратор";
    static string DestName(int id) { int i = FindId(destIds, dCount, id); return i >= 0 ? dNames[i] : "?"; }
    static int FindId(int[] a, int len, int id) { for (int i = 0; i < len; i++) if (a[i] == id) return i; return -1; }
    static string Norm(string? s) { if (s == null) return ""; s = s.Trim(); while (s.Contains("  ")) s = s.Replace("  ", " "); return s; }
    static string Fit(string s, int w) => s.Length <= w ? s.PadRight(w) : s.Substring(0, w - 1) + "…";
    static bool IsName(string v)
    {
        if (v.Length < 2) return false;
        for (int i = 0; i < v.Length; i++) if (!char.IsLetter(v[i]) && v[i] != ' ' && v[i] != '-' && v[i] != (char)39 && v[i] != '.' && v[i] != ',' && v[i] != ';') return false;
        return true;
    }
    static bool IsVeh(string v) => v.Length >= 4 && v.Length <= 15;
    static string ReadPass(string p)
    {
        Console.Write(p); string s = "";
        while (true)
        {
            var k = Console.ReadKey(true);
            if (k.Key == ConsoleKey.Enter) { Console.WriteLine(); return s; }
            if (k.Key == ConsoleKey.Backspace && s.Length > 0) { s = s[..^1]; Console.Write("\b \b"); }
            else if (!char.IsControl(k.KeyChar)) { s += k.KeyChar; Console.Write("*"); }
        }
    }
    static string ReadName(string l, int min, int max, string? cur = null)
    {
        while (true)
        {
            Console.Write(cur == null ? l : $"{l} [{cur}]: ");
            string v = Norm(Console.ReadLine());
            if (v.Length == 0 && cur != null) return cur;
            if (v.Length >= min && v.Length <= max && IsName(v)) return v;
        }
    }
    static string ReadVeh(string l, string? cur = null)
    {
        while (true)
        {
            Console.Write(cur == null ? l : $"{l} [{cur}]: ");
            string v = Norm(Console.ReadLine()).ToUpper();
            if (v.Length == 0 && cur != null) return cur;
            if (IsVeh(v)) return v;
        }
    }
    static int ReadInt(string p, int min, int max)
    {
        while (true) { Console.Write(p); if (int.TryParse(Norm(Console.ReadLine()), out int v) && v >= min && v <= max) return v; }
    }
    static double ReadDbl(string l, double min, double max, double? cur = null)
    {
        while (true)
        {
            Console.Write(cur == null ? l : $"{l} [{cur:F1}]: ");
            string s = Norm(Console.ReadLine()).Replace(',', '.');
            if (s.Length == 0 && cur != null) return cur.Value;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
        }
    }
    static DateTime ReadDate(string l, DateTime? cur = null)
    {
        while (true)
        {
            Console.Write(cur == null ? l : $"{l} [{cur:dd.MM.yyyy}]: ");
            string s = Norm(Console.ReadLine());
            if (s.Length == 0 && cur != null) return cur.Value;
            if (DateTime.TryParseExact(s, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d)) return d;
        }
    }
    static void Pause() { Console.Write("\nEnter..."); Console.ReadLine(); }
}