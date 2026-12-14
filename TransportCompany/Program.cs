using System;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    const int Capacity = 100;
    const int DestCapacity = 20;
    const int UserCapacity = 50;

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

        int[] destIds = new int[DestCapacity];
        string[] destNames = new string[DestCapacity];
        bool[] destActive = new bool[DestCapacity];

        int destCount = 0;
        int nextDestId = 1;

        int[] userIds = new int[UserCapacity];
        string[] logins = new string[UserCapacity];
        int[] passwordHashes = new int[UserCapacity];
        string[] fullNames = new string[UserCapacity];
        string[] roles = new string[UserCapacity];
        bool[] userActive = new bool[UserCapacity];

        int userCount = 0;
        int nextUserId = 1;

        bool hasUnsavedChanges = false;

        Console.WriteLine($"Папка даних: {PathTo("")}");
        Console.WriteLine($"Файл довідника: {PathTo("destinations.txt")}");
        Console.WriteLine($"Файл рейсів: {PathTo("trips.txt")}");
        Console.WriteLine($"Файл користувачів: {PathTo("users.txt")}");
        Console.WriteLine();

        LoadAllData(
            destIds, destNames, destActive, ref destCount, ref nextDestId,
            tripIds, drivers, vehicles, origins, destinationIds,
            dates, distances, cargoWeights, fuelUsages, ref count, ref nextId,
            userIds, logins, passwordHashes, fullNames, roles, userActive,
            ref userCount, ref nextUserId,
            ref hasUnsavedChanges);

        EnsureDefaultAdmin(
            userIds, logins, passwordHashes, fullNames, roles, userActive,
            ref userCount, ref nextUserId, ref hasUnsavedChanges);

        Pause();

        while (true)
        {
            int currentUserIndex = AuthLoop(
                userIds, logins, passwordHashes, fullNames, roles, userActive,
                ref userCount, ref nextUserId,
                destIds, destNames, destActive, destCount,
                tripIds, drivers, vehicles, origins, destinationIds,
                dates, distances, cargoWeights, fuelUsages, count,
                ref hasUnsavedChanges);

            if (currentUserIndex < 0)
            {
                return;
            }

            bool exitProgram = RunMainMenu(
                currentUserIndex,
                userIds, logins, passwordHashes, fullNames, roles, userActive,
                ref userCount, ref nextUserId,
                tripIds, drivers, vehicles, origins, destinationIds,
                dates, distances, cargoWeights, fuelUsages,
                ref count, ref nextId,
                destIds, destNames, destActive,
                ref destCount, ref nextDestId,
                ref hasUnsavedChanges);

            if (exitProgram)
            {
                return;
            }
        }
    }

    static string PathTo(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, name);
    }

    static bool ConfirmExitWithUnsavedChanges(
        int[] destIds,
        string[] destNames,
        bool[] destActive,
        int destCount,
        int[] tripIds,
        string[] drivers,
        string[] vehicles,
        string[] origins,
        int[] destinationIds,
        DateTime[] dates,
        double[] distances,
        double[] cargoWeights,
        string[] fuelUsages,
        int count,
        int[] userIds,
        string[] logins,
        int[] passwordHashes,
        string[] fullNames,
        string[] roles,
        bool[] userActive,
        int userCount,
        ref bool hasUnsavedChanges)
    {
        if (!hasUnsavedChanges)
        {
            return true;
        }

        while (true)
        {
            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні/скасувати): ");
            string answer = Normalize(Console.ReadLine()).ToLower();

            if (answer == "так")
            {
                SaveAllDataUnchecked(
                    destIds, destNames, destActive, destCount,
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, count,
                    userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                    ref hasUnsavedChanges);
                return true;
            }

            if (answer == "ні")
            {
                return true;
            }

            if (answer == "скасувати" || answer.Length == 0)
            {
                return false;
            }

            Console.WriteLine("Введіть «так», «ні» або «скасувати».");
        }
    }

    static void SaveAllData(
        string currentRole,
        int[] destIds,
        string[] destNames,
        bool[] destActive,
        int destCount,
        int[] tripIds,
        string[] drivers,
        string[] vehicles,
        string[] origins,
        int[] destinationIds,
        DateTime[] dates,
        double[] distances,
        double[] cargoWeights,
        string[] fuelUsages,
        int count,
        int[] userIds,
        string[] logins,
        int[] passwordHashes,
        string[] fullNames,
        string[] roles,
        bool[] userActive,
        int userCount,
        ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }

        SaveAllDataUnchecked(
            destIds, destNames, destActive, destCount,
            tripIds, drivers, vehicles, origins, destinationIds,
            dates, distances, cargoWeights, fuelUsages, count,
            userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
            ref hasUnsavedChanges);
    }

    static void SaveAllDataUnchecked(
        int[] destIds,
        string[] destNames,
        bool[] destActive,
        int destCount,
        int[] tripIds,
        string[] drivers,
        string[] vehicles,
        string[] origins,
        int[] destinationIds,
        DateTime[] dates,
        double[] distances,
        double[] cargoWeights,
        string[] fuelUsages,
        int count,
        int[] userIds,
        string[] logins,
        int[] passwordHashes,
        string[] fullNames,
        string[] roles,
        bool[] userActive,
        int userCount,
        ref bool hasUnsavedChanges)
    {
        bool okDest = SaveDestinations(destIds, destNames, destActive, destCount);
        bool okTrips = SaveTrips(
            tripIds, drivers, vehicles, origins, destinationIds,
            dates, distances, cargoWeights, fuelUsages, count);
        bool okUsers = SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);

        if (okDest && okTrips && okUsers)
        {
            hasUnsavedChanges = false;
        }
    }

    static void LoadAllData(
        int[] destIds,
        string[] destNames,
        bool[] destActive,
        ref int destCount,
        ref int nextDestId,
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
        ref int nextId,
        int[] userIds,
        string[] logins,
        int[] passwordHashes,
        string[] fullNames,
        string[] roles,
        bool[] userActive,
        ref int userCount,
        ref int nextUserId,
        ref bool hasUnsavedChanges)
    {
        LoadDestinations(destIds, destNames, destActive, ref destCount, ref nextDestId);
        LoadTrips(
            tripIds, drivers, vehicles, origins, destinationIds,
            dates, distances, cargoWeights, fuelUsages,
            ref count, ref nextId);
        LoadUsers(
            userIds, logins, passwordHashes, fullNames, roles, userActive,
            ref userCount, ref nextUserId);

        hasUnsavedChanges = false;
    }

    static bool SaveDestinations(
        int[] destIds,
        string[] destNames,
        bool[] destActive,
        int destCount)
    {
        string path = PathTo("destinations.txt");
        string[] lines = new string[destCount];

        for (int i = 0; i < destCount; i++)
        {
            lines[i] = destIds[i] + ";"
                + destNames[i] + ";"
                + (destActive[i] ? "1" : "0");
        }

        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено позицій довідника: {destCount}.");
            return true;
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти довідник: {e.Message}");
            return false;
        }
    }

    static void LoadDestinations(
        int[] destIds,
        string[] destNames,
        bool[] destActive,
        ref int destCount,
        ref int nextDestId)
    {
        string path = PathTo("destinations.txt");

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл довідника не знайдено, починаємо з порожнього.");
            return;
        }

        string[] lines;

        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати файл довідника: {e.Message}");
            return;
        }
        destCount = 0;
        int maxId = 0;
        int skipped = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0)
            {
                continue;
            }
            if (destCount == DestCapacity)
            {
                break;
            }
            string[] parts = lines[i].Split(';');
            if (parts.Length != 3)
            {
                skipped++;
                continue;
            }
            if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
            {
                skipped++;
                continue;
            }
            string name = Normalize(parts[1]);
            if (!LooksLikeName(name))
            {
                skipped++;
                continue;
            }
            string activeRaw = parts[2].Trim().ToLower();
            bool active = activeRaw == "1" || activeRaw == "true" || activeRaw == "так";
            destIds[destCount] = id;
            destNames[destCount] = name;
            destActive[destCount] = active;
            if (id > maxId)
            {
                maxId = id;
            }
            destCount++;
        }
        nextDestId = maxId + 1;
        Console.WriteLine($"Завантажено позицій довідника: {destCount}. Пропущено битих рядків: {skipped}.");
    }
    static bool SaveTrips(
    int[] tripIds,
    string[] drivers,
    string[] vehicles,
    string[] origins,
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    double[] cargoWeights,
    string[] fuelUsages,
    int count)
    {
        string path = PathTo("trips.txt");
        string[] lines = new string[count];
        for (int i = 0; i < count; i++)
        {
            lines[i] = tripIds[i] + ";"
            + drivers[i] + ";"
            + vehicles[i] + ";"
            + origins[i] + ";"
            + destinationIds[i] + ";"
            + dates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
            + distances[i].ToString(CultureInfo.InvariantCulture) + ";"
            + cargoWeights[i].ToString(CultureInfo.InvariantCulture) + ";"
            + fuelUsages[i];
        }
        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено рейсів: {count}.");
            return true;
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти рейси: {e.Message}");
            return false;
        }
    }
    static void LoadTrips(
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
        string path = PathTo("trips.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл рейсів не знайдено, починаємо з порожнього сховища.");
            return;
        }
        string[] lines;
        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати файл рейсів: {e.Message}");
            return;
        }
        count = 0;
        int maxId = 0;
        int skipped = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0)
            {
                continue;
            }
            if (count == Capacity)
            {
                Console.WriteLine("Досягнуто місткості масиву рейсів, решту рядків пропущено.");
                break;
            }
            string[] parts = lines[i].Split(';');
            if (parts.Length != 9)
            {
                skipped++;
                continue;
            }
            if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
            {
                skipped++;
                continue;
            }
            string driver = Normalize(parts[1]);
            string vehicle = Normalize(parts[2]).ToUpper();
            string origin = Normalize(parts[3]);
            if (!LooksLikeName(driver) || !LooksLikeVehicle(vehicle) || !LooksLikeName(origin))
            {
                skipped++;
                continue;
            }
            if (!int.TryParse(parts[4].Trim(), out int destId) || destId <= 0)
            {
                skipped++;
                continue;
            }
            bool dateOk = DateTime.TryParseExact(
            parts[5].Trim(),
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date);
            if (!dateOk || date.Year < 1900)
            {
                skipped++;
                continue;
            }
            bool distOk = double.TryParse(
            parts[6].Trim(),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double distance);
            bool weightOk = double.TryParse(
            parts[7].Trim(),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double cargoWeight);
            if (!distOk || distance <= 0 || !weightOk || cargoWeight < 0)
            {
                skipped++;
                continue;
            }
            string fuelRaw = Normalize(parts[8]).Replace(',', '.');
            if (!double.TryParse(fuelRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double fuelVal) || fuelVal < 0)
            {
                skipped++;
                continue;
            }
            tripIds[count] = id;
            drivers[count] = driver;
            vehicles[count] = vehicle;
            origins[count] = origin;
            destinationIds[count] = destId;
            dates[count] = date;
            distances[count] = distance;
            cargoWeights[count] = cargoWeight;
            fuelUsages[count] = fuelVal.ToString("0.##", CultureInfo.InvariantCulture);
            if (id > maxId)
            {
                maxId = id;
            }
            count++;
        }
        nextId = maxId + 1;
        Console.WriteLine($"Завантажено рейсів: {count}. Пропущено битих рядків: {skipped}.");
    }
    static bool SaveUsers(
    int[] userIds,
    string[] logins,
    int[] passwordHashes,
    string[] fullNames,
    string[] roles,
    bool[] userActive,
    int userCount)
    {
        string path = PathTo("users.txt");
        string[] lines = new string[userCount];
        for (int i = 0; i < userCount; i++)
        {
            lines[i] = userIds[i] + ";"
            + logins[i] + ";"
            + passwordHashes[i] + ";"
            + fullNames[i] + ";"
            + roles[i] + ";"
            + (userActive[i] ? "1" : "0");
        }
        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено користувачів: {userCount}.");
            return true;
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
            return false;
        }
    }
    static void LoadUsers(
    int[] userIds,
    string[] logins,
    int[] passwordHashes,
    string[] fullNames,
    string[] roles,
    bool[] userActive,
    ref int userCount,
    ref int nextUserId)
    {
        string path = PathTo("users.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл користувачів не знайдено, буде створено стандартного адміністратора.");
            return;
        }
        string[] lines;
        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати файл користувачів: {e.Message}");
            return;
        }
        userCount = 0;
        int maxId = 0;
        int skipped = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0)
            {
                continue;
            }
            if (userCount == UserCapacity)
            {
                break;
            }
            string[] parts = lines[i].Split(';');
            if (parts.Length != 6)
            {
                skipped++;
                continue;
            }
            if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
            {
                skipped++;
                continue;
            }
            string login = parts[1].Trim();
            if (login.Length < 3 || !LooksLikeLogin(login))
            {
                skipped++;
                continue;
            }
            if (!int.TryParse(parts[2].Trim(), out int hash))
            {
                skipped++;
                continue;
            }
            string fullName = Normalize(parts[3]);
            string role = Normalize(parts[4]).ToLower();
            if (!LooksLikeName(fullName) || (role != "адміністратор" && role != "користувач"))
            {
                skipped++;
                continue;
            }
            string activeRaw = parts[5].Trim().ToLower();
            bool active = activeRaw == "1" || activeRaw == "true" || activeRaw == "так";
            userIds[userCount] = id;
            logins[userCount] = login;
            passwordHashes[userCount] = hash;
            fullNames[userCount] = fullName;
            roles[userCount] = role;
            userActive[userCount] = active;
            if (id > maxId)
            {
                maxId = id;
            }
            userCount++;
        }
        nextUserId = maxId + 1;
        Console.WriteLine($"Завантажено користувачів: {userCount}. Пропущено битих рядків: {skipped}.");
    }
    static void EnsureDefaultAdmin(
    int[] userIds,
    string[] logins,
    int[] passwordHashes,
    string[] fullNames,
    string[] roles,
    bool[] userActive,
    ref int userCount,
    ref int nextUserId,
    ref bool hasUnsavedChanges)
    {
        if (userCount > 0)
        {
            return;
        }
        userIds[0] = nextUserId;
        logins[0] = "admin";
        passwordHashes[0] = PasswordHash("admin");
        fullNames[0] = "Головний адміністратор";
        roles[0] = "адміністратор";
        userActive[0] = true;
        userCount = 1;
        nextUserId = 2;
        hasUnsavedChanges = true;
    }
    static int AuthLoop(
    int[] userIds,
    string[] logins,
    int[] passwordHashes,
    string[] fullNames,
    string[] roles,
    bool[] userActive,
    ref int userCount,
    ref int nextUserId,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    int destCount,
    int[] tripIds,
    string[] drivers,
    string[] vehicles,
    string[] origins,
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    double[] cargoWeights,
    string[] fuelUsages,
    int count,
    ref bool hasUnsavedChanges)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Транспортна компанія: вхід у систему ===");
            Console.WriteLine("1 - увійти");
            Console.WriteLine("2 - зареєструватися");
            Console.WriteLine("0 - вихід з програми");
            Console.Write("Ваш вибір: ");
            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();
            if (choice == "1")
            {
                int index = Login(logins, passwordHashes, userActive, userCount);
                if (index >= 0)
                {
                    Console.WriteLine($"Вітаємо, {fullNames[index]} ({roles[index]})!");
                    Pause();
                    return index;
                }
                Pause();
                continue;
            }
            if (choice == "2")
            {
                Register(
                userIds, logins, passwordHashes, fullNames, roles, userActive,
                ref userCount, ref nextUserId, ref hasUnsavedChanges);
                Pause();
                continue;
            }
            if (choice == "0")
            {
                if (ConfirmExitWithUnsavedChanges(
                destIds, destNames, destActive, destCount,
                tripIds, drivers, vehicles, origins, destinationIds,
                dates, distances, cargoWeights, fuelUsages, count,
                userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                ref hasUnsavedChanges))
                {
                    return -1;
                }
                continue;
            }
            Console.WriteLine("Невідомий пункт меню.");
            Pause();
        }
    }
    static bool Register(
    int[] userIds,
    string[] logins,
    int[] passwordHashes,
    string[] fullNames,
    string[] roles,
    bool[] userActive,
    ref int userCount,
    ref int nextUserId,
    ref bool hasUnsavedChanges)
    {
        if (userCount == UserCapacity)
        {
            Console.WriteLine("Більше користувачів додати не можна.");
            return false;
        }
        string login = ReadLoginText("Логін (3-20 символів, без пробілів): ", 3, 20);
        for (int i = 0; i < userCount; i++)
        {
            if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Такий логін уже зайнятий.");
                return false;
            }
        }
        string password = ReadPassword("Пароль (мін. 4 символи): ");
        if (password.Length < 4)
        {
            Console.WriteLine("Пароль закороткий (потрібно щонайменше 4 символи).");
            return false;
        }
        string fullName = ReadNameText("Прізвище та ім'я: ", 2, 40);
        userIds[userCount] = nextUserId;
        logins[userCount] = login;
        passwordHashes[userCount] = PasswordHash(password);
        fullNames[userCount] = fullName;
        roles[userCount] = "користувач";
        userActive[userCount] = true;
        userCount++;
        nextUserId++;
        hasUnsavedChanges = true;
        Console.WriteLine($"Користувача {login} створено з роллю «користувач».");
        return true;
    }
    static int Login(
    string[] logins,
    int[] passwordHashes,
    bool[] userActive,
    int userCount)
    {
        Console.Write("Логін: ");
        string login = Normalize(Console.ReadLine());
        string password = ReadPassword("Пароль: ");
        if (login.Length == 0 || password.Length == 0)
        {
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }
        int hash = PasswordHash(password);
        for (int i = 0; i < userCount; i++)
        {
            if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
            && passwordHashes[i] == hash
            && userActive[i])
            {
                return i;
            }
        }
        Console.WriteLine("Неправильний логін або пароль.");
        return -1;
    }
    static void ChangePassword(
    int currentUserIndex,
    int[] passwordHashes,
    ref bool hasUnsavedChanges)
    {
        string currentPassword = ReadPassword("Поточний пароль: ");
        if (PasswordHash(currentPassword) != passwordHashes[currentUserIndex])
        {
            Console.WriteLine("Поточний пароль неправильний.");
            return;
        }
        string newPassword = ReadPassword("Новий пароль (мін. 4 символи): ");
        if (newPassword.Length < 4)
        {
            Console.WriteLine("Пароль закороткий (потрібно щонайменше 4 символи).");
            return;
        }
        string confirmPassword = ReadPassword("Повторіть новий пароль: ");
        if (newPassword != confirmPassword)
        {
            Console.WriteLine("Нові паролі не збігаються.");
            return;
        }
        passwordHashes[currentUserIndex] = PasswordHash(newPassword);
        hasUnsavedChanges = true;
        Console.WriteLine("Пароль успішно змінено.");
    }
    static int PasswordHash(string password)
    {
        int hash = 7;
        for (int i = 0; i < password.Length; i++)
        {
            hash = hash * 31 + (int)password[i];
        }
        return hash;
    }
    static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        string password = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                continue;
            }
            if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write("*");
            }
        }
    }
    static bool IsAdmin(string role)
    {
        return string.Equals(role, "адміністратор", StringComparison.OrdinalIgnoreCase);
    }
    static bool EnsureAdmin(string role)
    {
        if (IsAdmin(role))
        {
            return true;
        }
        Console.WriteLine("Відмовлено в доступі: ця дія доступна лише адміністратору.");
        return false;
    }
    static bool RunMainMenu(
    int currentUserIndex,
    int[] userIds,
    string[] logins,
    int[] passwordHashes,
    string[] fullNames,
    string[] roles,
    bool[] userActive,
    ref int userCount,
    ref int nextUserId,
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
    ref int nextId,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    ref int destCount,
    ref int nextDestId,
    ref bool hasUnsavedChanges)
    {
        while (true)
        {
            string currentRole = roles[currentUserIndex];
            bool admin = IsAdmin(currentRole);
            Console.Clear();
            Console.WriteLine("=== Транспортна компанія ===");
            string unsavedMark = hasUnsavedChanges ? " *" : "";
            Console.WriteLine($"Користувач: {logins[currentUserIndex]} ({currentRole}){unsavedMark}");
            Console.WriteLine();
            if (admin)
            {
                Console.WriteLine("1 - показати всі записи      7 - зберегти у файл");
                Console.WriteLine("2 - додати запис             8 - завантажити з файлу");
                Console.WriteLine("3 - знайти за умовою         9 - експорт у CSV");
                Console.WriteLine("4 - змінити запис            10 - заповнити тестовими даними");
                Console.WriteLine("5 - видалити запис           11 - підсумки");
                Console.WriteLine("6 - зведена таблиця          12 - довідник пунктів призначення");
                Console.WriteLine("13 - дослід кодів символів   14 - змінити пароль");
                Console.WriteLine("15 - змінити обліковий запис 0 - вихід з програми");
            }
            else
            {
                Console.WriteLine("1 - показати всі записи      11 - підсумки");
                Console.WriteLine("3 - знайти за умовою         13 - дослід кодів символів");
                Console.WriteLine("6 - зведена таблиця          14 - змінити пароль");
                Console.WriteLine("15 - змінити обліковий запис 0 - вихід з програми");
            }
            Console.Write("Ваш вибір: ");
            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    ShowTrips(
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, count,
                    destIds, destNames, destCount);
                    break;
                case "2":
                    AddTrip(
                    currentRole,
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages,
                    ref count, ref nextId,
                    destIds, destNames, destActive, destCount,
                    ref hasUnsavedChanges);
                    break;
                case "3":
                    SearchTrips(
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, count,
                    destIds, destNames, destCount);
                    break;
                case "4":
                    EditTrip(
                    currentRole,
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, count,
                    destIds, destNames, destActive, destCount,
                    ref hasUnsavedChanges);
                    break;
                case "5":
                    DeleteTrip(
                    currentRole,
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, ref count,
                    ref hasUnsavedChanges);
                    break;
                case "6":
                    ShowPivotReport(
                    destinationIds, dates, distances, count,
                    destIds, destNames, destCount);
                    break;
                case "7":
                    SaveAllData(
                    currentRole,
                    destIds, destNames, destActive, destCount,
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, count,
                    userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                    ref hasUnsavedChanges);
                    break;
                case "8":
                    if (EnsureAdmin(currentRole))
                    {
                        LoadAllData(
                        destIds, destNames, destActive, ref destCount, ref nextDestId,
                        tripIds, drivers, vehicles, origins, destinationIds,
                        dates, distances, cargoWeights, fuelUsages, ref count, ref nextId,
                        userIds, logins, passwordHashes, fullNames, roles, userActive,
                        ref userCount, ref nextUserId,
                        ref hasUnsavedChanges);
                    }
                    break;
                case "9":
                    if (EnsureAdmin(currentRole))
                    {
                        Console.WriteLine("Поки не зроблено.");
                    }
                    break;
                case "10":
                    SeedData(
                    currentRole,
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages,
                    ref count, ref nextId,
                    destIds, destNames, destActive,
                    ref destCount, ref nextDestId,
                    ref hasUnsavedChanges);
                    break;
                case "11":
                    ShowSummary(tripIds, vehicles, distances, fuelUsages, count);
                    break;
                case "12":
                    ManageDestinations(
                    currentRole,
                    destIds, destNames, destActive,
                    ref destCount, ref nextDestId,
                    ref hasUnsavedChanges);
                    break;
                case "13":
                    InspectEncoding();
                    break;
                case "14":
                    ChangePassword(currentUserIndex, passwordHashes, ref hasUnsavedChanges);
                    break;
                case "15":
                    return false;
                case "0":
                    if (ConfirmExitWithUnsavedChanges(
                    destIds, destNames, destActive, destCount,
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, count,
                    userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                    ref hasUnsavedChanges))
                    {
                        return true;
                    }
                    break;
                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }
            Pause();
        }
    }
    static void InspectEncoding()
    {
        Console.Write("Введіть рядок для аналізу: ");
        string text = Console.ReadLine() ?? "";
        if (text.Length == 0)
        {
            Console.WriteLine("Рядок порожній.");
            return;
        }
        Console.WriteLine();
        Console.WriteLine($"{"Символ",-10} {"Код (Unicode)",15} {"Байтів (UTF-8)",16}");
        for (int i = 0; i < text.Length; i++)
        {
            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                string pair = text.Substring(i, 2);
                int codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                int pairBytes = Encoding.UTF8.GetByteCount(pair);
                Console.WriteLine($"{pair,-10} {codePoint,15} {pairBytes,16}");
                i++;
                continue;
            }
            char c = text[i];
            int code = (int)c;
            int bytesCount = Encoding.UTF8.GetByteCount(new char[] { c });
            string display = c == ' ' ? "' '" : c.ToString();
            Console.WriteLine($"{display,-10} {code,15} {bytesCount,16}");
        }
        int totalBytes = Encoding.UTF8.GetByteCount(text);
        Console.WriteLine($"\nДовжина у char (Length): {text.Length}");
        Console.WriteLine($"Розмір у UTF-8 (байтів): {totalBytes}");
    }
    static string Normalize(string? input)
    {
        if (input == null)
        {
            return "";
        }
        string result = input.Trim();
        while (result.Contains("  "))
        {
            result = result.Replace("  ", " ");
        }
        return result;
    }
    static string Fit(string value, int width)
    {
        if (value.Length <= width)
        {
            return value.PadRight(width);
        }
        return value.Substring(0, width - 1) + "…";
    }
    static bool LooksLikeName(string value)
    {
        if (value.Length < 2)
        {
            return false;
        }
        int letterCount = 0;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (char.IsLetter(c))
            {
                letterCount++;
            }
            else if (c != ' ' && c != '-' && c != (char)39 && c != '.')
            {
                return false;
            }
        }
        return letterCount >= 2;
    }
    static bool LooksLikeVehicle(string value)
    {
        if (value.Length < 4)
        {
            return false;
        }
        int letters = 0;
        int digits = 0;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (char.IsLetter(c))
            {
                letters++;
            }
            else if (char.IsDigit(c))
            {
                digits++;
            }
            else if (c != ' ' && c != '-')
            {
                return false;
            }
        }
        return letters >= 2 && digits >= 2;
    }
    static bool LooksLikeLogin(string value)
    {
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (!char.IsLetterOrDigit(c) && c != '_' && c != '.')
            {
                return false;
            }
        }
        return true;
    }
    static bool MatchesText(string source, string query, bool startsWithOnly)
    {
        if (startsWithOnly)
        {
            return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
        }
        return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }
    static int FindIndexById(int[] ids, int count, int id)
    {
        for (int i = 0; i < count; i++)
        {
            if (ids[i] == id)
            {
                return i;
            }
        }
        return -1;
    }
    static int DestinationIndex(int[] destIds, int destCount, int id)
    {
        return FindIndexById(destIds, destCount, id);
    }
    static string DestinationName(int[] destIds, string[] destNames, int destCount, int id)
    {
        int index = DestinationIndex(destIds, destCount, id);
        return index >= 0 ? destNames[index] : "(невідома)";
    }
    static bool HasActiveDestinations(bool[] destActive, int destCount)
    {
        for (int i = 0; i < destCount; i++)
        {
            if (destActive[i])
            {
                return true;
            }
        }
        return false;
    }
    static void ManageDestinations(
    string currentRole,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    ref int destCount,
    ref int nextDestId,
    ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }
        Console.WriteLine("1 - показати всі пункти призначення");
        Console.WriteLine("2 - додати пункт призначення");
        Console.WriteLine("3 - вимкнути пункт призначення");
        int mode = ReadInt("Ваш вибір: ", 1, 3);
        Console.WriteLine();
        if (mode == 1)
        {
            ShowDestinations(destIds, destNames, destActive, destCount, false);
            return;
        }
        if (mode == 2)
        {
            AddDestination(
            currentRole, destIds, destNames, destActive,
            ref destCount, ref nextDestId, ref hasUnsavedChanges);
            return;
        }
        DisableDestination(
        currentRole, destIds, destNames, destActive, destCount,
        ref hasUnsavedChanges);
    }
    static void ShowDestinations(
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    int destCount,
    bool onlyActive)
    {
        if (destCount == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }
        Console.WriteLine($"{"Код",4} {Fit("Пункт призначення", 22)} {"Стан",-10}");
        int shown = 0;
        for (int i = 0; i < destCount; i++)
        {
            if (onlyActive && !destActive[i])
            {
                continue;
            }
            string state = destActive[i] ? "активний" : "вимкнений";
            Console.WriteLine($"{destIds[i],4} {Fit(destNames[i], 22)} {state,-10}");
            shown++;
        }
        if (shown == 0)
        {
            Console.WriteLine("Активних позицій немає.");
        }
    }
    static void AddDestination(
    string currentRole,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    ref int destCount,
    ref int nextDestId,
    ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }
        if (destCount == DestCapacity)
        {
            Console.WriteLine("Довідник заповнений.");
            return;
        }
        string name = ReadNameText("Назва пункту призначення: ", 2, 40);
        for (int i = 0; i < destCount; i++)
        {
            if (string.Equals(destNames[i], name, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Такий пункт призначення вже є.");
                return;
            }
        }
        destIds[destCount] = nextDestId;
        destNames[destCount] = name;
        destActive[destCount] = true;
        destCount++;
        nextDestId++;
        hasUnsavedChanges = true;
        Console.WriteLine($"Додано пункт №{destIds[destCount - 1]}: {name}.");
    }
    static void DisableDestination(
    string currentRole,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    int destCount,
    ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }
        if (destCount == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }
        ShowDestinations(destIds, destNames, destActive, destCount, false);
        Console.WriteLine();
        int id = ReadInt("Код для вимкнення: ", 1, int.MaxValue);
        int index = DestinationIndex(destIds, destCount, id);
        if (index == -1)
        {
            Console.WriteLine($"Позиції №{id} немає.");
            return;
        }
        if (!destActive[index])
        {
            Console.WriteLine($"Позиція «{destNames[index]}» уже вимкнена.");
            return;
        }
        destActive[index] = false;
        hasUnsavedChanges = true;
        Console.WriteLine($"Позицію №{id} ({destNames[index]}) вимкнено.");
    }
    static int ReadActiveDestinationId(
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    int destCount)
    {
        Console.WriteLine("Доступні пункти призначення:");
        ShowDestinations(destIds, destNames, destActive, destCount, true);
        while (true)
        {
            int id = ReadInt("Код пункту призначення: ", 1, int.MaxValue);
            int index = DestinationIndex(destIds, destCount, id);
            if (index >= 0 && destActive[index])
            {
                return id;
            }
            Console.WriteLine("Оберіть код активної позиції зі списку.");
        }
    }
    static int EditActiveDestinationId(
    int currentId,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    int destCount)
    {
        Console.WriteLine("Доступні пункти призначення:");
        ShowDestinations(destIds, destNames, destActive, destCount, true);
        string currentName = DestinationName(destIds, destNames, destCount, currentId);
        while (true)
        {
            Console.Write($"Код пункту призначення [{currentId} - {currentName}]: ");
            string input = Normalize(Console.ReadLine());
            if (input.Length == 0)
            {
                return currentId;
            }
            if (int.TryParse(input, out int id))
            {
                int index = DestinationIndex(destIds, destCount, id);
                if (index >= 0 && destActive[index])
                {
                    return id;
                }
            }
            Console.WriteLine("Оберіть код активної позиції або натисніть Enter.");
        }
    }
    static double[,] BuildPivotGrid(
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    int count,
    int[] destIds,
    int destCount,
    bool sumDistance)
    {
        double[,] grid = new double[destCount, 12];
        for (int k = 0; k < count; k++)
        {
            int row = DestinationIndex(destIds, destCount, destinationIds[k]);
            int col = dates[k].Month - 1;
            if (row >= 0 && col >= 0 && col < 12)
            {
                grid[row, col] += sumDistance ? distances[k] : 1;
            }
        }
        return grid;
    }
    static void ShowPivotReport(
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    int count,
    int[] destIds,
    string[] destNames,
    int destCount)
    {
        if (destCount == 0)
        {
            Console.WriteLine("Довідник пунктів призначення порожній.");
            return;
        }
        if (count == 0)
        {
            Console.WriteLine("Сховище рейсів порожнє.");
            return;
        }
        Console.WriteLine("1 - кількість рейсів");
        Console.WriteLine("2 - сумарна відстань (км)");
        int mode = ReadInt("Режим зведеної таблиці: ", 1, 2);
        bool sumDistance = mode == 2;
        Console.WriteLine();
        double[,] grid = BuildPivotGrid(
        destinationIds, dates, distances, count,
        destIds, destCount, sumDistance);
        PrintPivotGrid(grid, destNames, sumDistance);
    }
    static void PrintPivotGrid(double[,] grid, string[] destNames, bool sumDistance)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        double[] colTotals = new double[cols];
        double sumOfRowTotals = 0;
        Console.Write($"{Fit("Пункт", 16)}");
        for (int m = 1; m <= cols; m++)
        {
            Console.Write($"{m,6}");
        }
        Console.WriteLine($"{"Разом",8}");
        for (int i = 0; i < rows; i++)
        {
            double rowTotal = 0;
            Console.Write($"{Fit(destNames[i], 16)}");
            for (int j = 0; j < cols; j++)
            {
                double val = grid[i, j];
                rowTotal += val;
                colTotals[j] += val;
                Console.Write($"{val,6:F0}");
            }
            sumOfRowTotals += rowTotal;
            Console.WriteLine(sumDistance
            ? $"{rowTotal,8:F1}"
            : $"{rowTotal,8:F0}");
        }
        double sumOfColTotals = 0;
        Console.Write($"{Fit("Разом", 16)}");
        for (int j = 0; j < cols; j++)
        {
            sumOfColTotals += colTotals[j];
            Console.Write($"{colTotals[j],6:F0}");
        }
        Console.WriteLine(sumDistance
        ? $"{sumOfColTotals,8:F1}"
        : $"{sumOfColTotals,8:F0}");
        Console.WriteLine(
        sumDistance
        ? $"\nПеревірка: сума рядків = {sumOfRowTotals:F1}, сума стовпців = {sumOfColTotals:F1}."
        : $"\nПеревірка: сума рядків = {sumOfRowTotals:F0}, сума стовпців = {sumOfColTotals:F0}.");
    }
    static void AddTrip(
    string currentRole,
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
    ref int nextId,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    int destCount,
    ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }
        if (count == Capacity)
        {
            Console.WriteLine("Сховище заповнене.");
            return;
        }
        if (!HasActiveDestinations(destActive, destCount))
        {
            Console.WriteLine("Спочатку додайте активний пункт призначення (пункт 12).");
            return;
        }
        string driver = ReadNameText("Водій: ", 2, 40);
        string vehicle = ReadVehicleText("Автомобіль (держномер): ");
        string origin = ReadNameText("Пункт відправлення: ", 2, 40);
        int destinationId = ReadActiveDestinationId(
        destIds, destNames, destActive, destCount);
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
        hasUnsavedChanges = true;
        Console.WriteLine($"Додано рейс №{tripIds[count - 1]}.");
    }
    static void ShowTrips(
    int[] tripIds,
    string[] drivers,
    string[] vehicles,
    string[] origins,
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    double[] cargoWeights,
    string[] fuelUsages,
    int count,
    int[] destIds,
    string[] destNames,
    int destCount)
    {
        if (count == 0)
        {
            Console.WriteLine("Записів поки немає.");
            return;
        }
        PrintTableHeader();
        for (int i = 0; i < count; i++)
        {
            PrintTripRow(
            tripIds, drivers, vehicles, origins, destinationIds,
            dates, distances, cargoWeights, fuelUsages, i,
            destIds, destNames, destCount);
        }
        Console.WriteLine($"\nЗаписів: {count}.");
        PrintFuelPer100KmByVehicle(vehicles, distances, fuelUsages, count);
    }
    static void SearchTrips(
    int[] tripIds,
    string[] drivers,
    string[] vehicles,
    string[] origins,
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    double[] cargoWeights,
    string[] fuelUsages,
    int count,
    int[] destIds,
    string[] destNames,
    int destCount)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        Console.WriteLine("1 - за текстовим запитом (у всіх текстових полях)");
        Console.WriteLine("2 - за діапазоном відстані (км)");
        int mode = ReadInt("Спосіб пошуку: ", 1, 2);
        Console.WriteLine();
        if (mode == 1)
        {
            Console.WriteLine("Режим текстового пошуку:");
            Console.WriteLine("1 - будь-де в рядку");
            Console.WriteLine("2 - тільки з початку значення");
            int textMode = ReadInt("Режим: ", 1, 2);
            bool startsWithOnly = textMode == 2;
            Console.WriteLine();
            Console.Write("Фрагмент для пошуку: ");
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0)
            {
                Console.WriteLine("Пошуковий запит порожній.");
                return;
            }
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string destTitle = DestinationName(
                destIds, destNames, destCount, destinationIds[i]);
                string matchedFields = "";
                if (MatchesText(drivers[i], query, startsWithOnly))
                {
                    matchedFields = AppendFieldLabel(matchedFields, "Водій");
                }
                if (MatchesText(vehicles[i], query, startsWithOnly))
                {
                    matchedFields = AppendFieldLabel(matchedFields, "Автомобіль");
                }
                if (MatchesText(origins[i], query, startsWithOnly))
                {
                    matchedFields = AppendFieldLabel(matchedFields, "Звідки");
                }
                if (MatchesText(destTitle, query, startsWithOnly))
                {
                    matchedFields = AppendFieldLabel(matchedFields, "Куди");
                }
                if (matchedFields.Length > 0)
                {
                    if (found == 0)
                    {
                        PrintSearchTableHeader();
                    }
                    PrintTripRowWithMatch(
                    tripIds, drivers, vehicles, origins, destinationIds,
                    dates, distances, cargoWeights, fuelUsages, i,
                    destIds, destNames, destCount, matchedFields);
                    found++;
                }
            }
            Console.WriteLine(found == 0
            ? $"За запитом «{query}» нічого не знайдено."
            : $"\nЗнайдено записів: {found}.");
            return;
        }
        double from = ReadDouble("Відстань від, км: ", 0, 100000);
        double to = ReadDouble("Відстань до, км: ", 0, 100000);
        if (from > to)
        {
            Console.WriteLine("Нижня межа не може бути більшою за верхню.");
            return;
        }
        int rangeFound = 0;
        for (int i = 0; i < count; i++)
        {
            if (distances[i] >= from && distances[i] <= to)
            {
                if (rangeFound == 0)
                {
                    PrintTableHeader();
                }
                PrintTripRow(
                tripIds, drivers, vehicles, origins, destinationIds,
                dates, distances, cargoWeights, fuelUsages, i,
                destIds, destNames, destCount);
                rangeFound++;
            }
        }
        Console.WriteLine(rangeFound == 0
        ? "У заданому діапазоні нічого не знайдено."
        : $"\nЗнайдено: {rangeFound}.");
    }
    static string AppendFieldLabel(string current, string fieldName)
    {
        return current.Length == 0 ? fieldName : current + ", " + fieldName;
    }
    static void EditTrip(
    string currentRole,
    int[] tripIds,
    string[] drivers,
    string[] vehicles,
    string[] origins,
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    double[] cargoWeights,
    string[] fuelUsages,
    int count,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    int destCount,
    ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        int id = ReadInt("Номер рейсу: ", 1, int.MaxValue);
        int index = FindIndexById(tripIds, count, id);
        if (index == -1)
        {
            Console.WriteLine($"Рейсу №{id} немає.");
            return;
        }
        Console.WriteLine("Порожній Enter лишає поле без змін.");
        drivers[index] = EditNameText("Водій", drivers[index], 2, 40);
        vehicles[index] = EditVehicleText("Автомобіль", vehicles[index]);
        origins[index] = EditNameText("Пункт відправлення", origins[index], 2, 40);
        destinationIds[index] = EditActiveDestinationId(
        destinationIds[index], destIds, destNames, destActive, destCount);
        dates[index] = EditDate("Дата", dates[index]);
        distances[index] = EditDouble("Відстань, км", distances[index], 0.1, 100000);
        cargoWeights[index] = EditDouble("Вага вантажу, т", cargoWeights[index], 0, 200);
        fuelUsages[index] = EditFuelText("Витрата пального, л", fuelUsages[index]);
        hasUnsavedChanges = true;
        Console.WriteLine($"Рейс №{tripIds[index]} оновлено.");
    }
    static void DeleteTrip(
    string currentRole,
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
    ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        int id = ReadInt("Номер рейсу: ", 1, int.MaxValue);
        int index = FindIndexById(tripIds, count, id);
        if (index == -1)
        {
            Console.WriteLine($"Рейсу №{id} немає.");
            return;
        }
        Console.Write($"Видалити рейс №{id} ({drivers[index]}, {vehicles[index]})? (так/ні): ");
        string answer = Normalize(Console.ReadLine()).ToLower();
        if (answer != "так")
        {
            Console.WriteLine("Скасовано.");
            return;
        }
        for (int i = index; i < count - 1; i++)
        {
            tripIds[i] = tripIds[i + 1];
            drivers[i] = drivers[i + 1];
            vehicles[i] = vehicles[i + 1];
            origins[i] = origins[i + 1];
            destinationIds[i] = destinationIds[i + 1];
            dates[i] = dates[i + 1];
            distances[i] = distances[i + 1];
            cargoWeights[i] = cargoWeights[i + 1];
            fuelUsages[i] = fuelUsages[i + 1];
        }
        count--;
        hasUnsavedChanges = true;
        Console.WriteLine($"Рейс №{id} видалено. Лишилося записів: {count}.");
    }
    static void ShowSummary(
    int[] tripIds,
    string[] vehicles,
    double[] distances,
    string[] fuelUsages,
    int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє, підсумки рахувати ні з чого.");
            return;
        }
        ComputeDistanceSummary(
        tripIds,
        distances,
        count,
        out int totalCount,
        out double totalDistance,
        out double avgDistance,
        out double minDistance,
        out int minTripId,
        out double maxDistance,
        out int maxTripId);
        Console.WriteLine($"Кількість записів: {totalCount}");
        Console.WriteLine($"Загальна відстань: {totalDistance:F1} км");
        Console.WriteLine($"Середня відстань: {avgDistance:F2} км");
        Console.WriteLine($"Найкоротший рейс: №{minTripId} ({minDistance:F1} км)");
        Console.WriteLine($"Найдовший рейс: №{maxTripId} ({maxDistance:F1} км)");
        Console.WriteLine();
        PrintFuelPer100KmByVehicle(vehicles, distances, fuelUsages, count);
    }
    static void ComputeDistanceSummary(
    int[] tripIds,
    double[] distances,
    int count,
    out int totalCount,
    out double totalDistance,
    out double avgDistance,
    out double minDistance,
    out int minTripId,
    out double maxDistance,
    out int maxTripId)
    {
        totalCount = count;
        totalDistance = distances[0];
        minDistance = distances[0];
        minTripId = tripIds[0];
        maxDistance = distances[0];
        maxTripId = tripIds[0];
        for (int i = 1; i < count; i++)
        {
            totalDistance += distances[i];
            if (distances[i] < minDistance)
            {
                minDistance = distances[i];
                minTripId = tripIds[i];
            }
            if (distances[i] > maxDistance)
            {
                maxDistance = distances[i];
                maxTripId = tripIds[i];
            }
        }
        avgDistance = totalDistance / count;
    }
    static void PrintFuelPer100KmByVehicle(
    string[] vehicles,
    double[] distances,
    string[] fuelUsages,
    int count)
    {
        Console.WriteLine("Витрата пального на 100 км по автомобілях:");
        for (int i = 0; i < count; i++)
        {
            bool alreadyPrinted = false;
            for (int j = 0; j < i; j++)
            {
                if (string.Equals(vehicles[j], vehicles[i], StringComparison.OrdinalIgnoreCase))
                {
                    alreadyPrinted = true;
                    break;
                }
            }
            if (alreadyPrinted)
            {
                continue;
            }
            double per100Km = CalcFuelPer100KmForVehicle(
            vehicles, distances, fuelUsages, count, vehicles[i]);
            Console.WriteLine($"  {vehicles[i]}: {per100Km:F2} л / 100 км");
        }
    }
    static double CalcFuelPer100KmForVehicle(
    string[] vehicles,
    double[] distances,
    string[] fuelUsages,
    int count,
    string targetVehicle)
    {
        if (count == 0)
        {
            return 0;
        }
        double totalDistance = 0;
        double totalFuel = 0;
        for (int i = 0; i < count; i++)
        {
            if (!string.Equals(vehicles[i], targetVehicle, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            totalDistance += distances[i];
            if (TryParseNumber(fuelUsages[i], out double fuel))
            {
                totalFuel += fuel;
            }
        }
        return totalDistance <= 0 ? 0 : (totalFuel / totalDistance) * 100.0;
    }
    static void PrintTableHeader()
    {
        Console.WriteLine(
        $"{"№",4} {Fit("Водій", 15)} {Fit("Автомобіль", 12)} {Fit("Звідки", 12)} {Fit("Куди", 14)} {"Дата",11} {"Км",8} {"Вантаж",8} {"Пальне",8}");
    }
    static void PrintSearchTableHeader()
    {
        Console.WriteLine(
        $"{"№",4} {Fit("Водій", 15)} {Fit("Автомобіль", 12)} {Fit("Звідки", 12)} {Fit("Куди", 14)} {"Дата",11} {"Км",8} {"Збіг у полях",-24}");
    }
    static void PrintTripRow(
    int[] tripIds,
    string[] drivers,
    string[] vehicles,
    string[] origins,
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    double[] cargoWeights,
    string[] fuelUsages,
    int i,
    int[] destIds,
    string[] destNames,
    int destCount)
    {
        string destTitle = DestinationName(
        destIds, destNames, destCount, destinationIds[i]);
        Console.WriteLine(
        $"{tripIds[i],4} {Fit(drivers[i], 15)} {Fit(vehicles[i], 12)} {Fit(origins[i], 12)} {Fit(destTitle, 14)} {dates[i]:dd.MM.yyyy} {distances[i],8:F1} {cargoWeights[i],8:F1} {Fit(fuelUsages[i], 8)}");
    }
    static void PrintTripRowWithMatch(
    int[] tripIds,
    string[] drivers,
    string[] vehicles,
    string[] origins,
    int[] destinationIds,
    DateTime[] dates,
    double[] distances,
    double[] cargoWeights,
    string[] fuelUsages,
    int i,
    int[] destIds,
    string[] destNames,
    int destCount,
    string matchedFields)
    {
        string destTitle = DestinationName(
        destIds, destNames, destCount, destinationIds[i]);
        Console.WriteLine(
        $"{tripIds[i],4} {Fit(drivers[i], 15)} {Fit(vehicles[i], 12)} {Fit(origins[i], 12)} {Fit(destTitle, 14)} {dates[i]:dd.MM.yyyy} {distances[i],8:F1} {matchedFields}");
    }
    static void SeedData(
    string currentRole,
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
    ref int nextId,
    int[] destIds,
    string[] destNames,
    bool[] destActive,
    ref int destCount,
    ref int nextDestId,
    ref bool hasUnsavedChanges)
    {
        if (!EnsureAdmin(currentRole))
        {
            return;
        }
        if (destCount == 0)
        {
            string[] sampleDestNames = {
"Львів",
"Київ",
"Одеса",
"Кам'янець-Подільський (вантажний термінал)"
};
            for (int i = 0; i < sampleDestNames.Length; i++)
            {
                if (destCount == DestCapacity)
                {
                    break;
                }
                destIds[destCount] = nextDestId;
                destNames[destCount] = Normalize(sampleDestNames[i]);
                destActive[destCount] = true;
                destCount++;
                nextDestId++;
                hasUnsavedChanges = true;
            }
        }
        string[] sampleDrivers = {
"Коваль О.", "Мельник І.", "Савчук П.",
"Бойко В.", "Ткач М.", "Пилип'юк-Коваль Р."
};
        string[] sampleVehicles = {
"AO1234BC", "AO5678BK", "AO1234BC",
"AO9012BM", "AO5678BK", "AO1234BC"
};
        string[] sampleOrigins = {
"Ужгород", "Мукачево", "Ужгород",
"Львів", "Стрий", "Ужгород"
};
        int[] sampleDestinations = { 1, 2, 3, 2, 4, 1 };
        DateTime[] sampleDates =
        {
new DateTime(2026, 1, 10),
new DateTime(2026, 2, 12),
new DateTime(2026, 2, 15),
new DateTime(2026, 4, 18),
new DateTime(2026, 9, 21),
new DateTime(2026, 11, 25)
};
        double[] sampleDistances = { 260, 780, 920, 540, 220, 260 };
        double[] sampleWeights = { 12.5, 8.0, 18.2, 14.0, 9.5, 11.0 };
        string[] sampleFuels = { "78", "218.4", "285.2", "172.8", "61.6", "78" };
        int added = 0;
        for (int i = 0; i < sampleDrivers.Length; i++)
        {
            if (count == Capacity)
            {
                break;
            }
            tripIds[count] = nextId;
            drivers[count] = Normalize(sampleDrivers[i]);
            vehicles[count] = Normalize(sampleVehicles[i]);
            origins[count] = Normalize(sampleOrigins[i]);
            destinationIds[count] = sampleDestinations[i];
            dates[count] = sampleDates[i];
            distances[count] = sampleDistances[i];
            cargoWeights[count] = sampleWeights[i];
            fuelUsages[count] = sampleFuels[i];
            count++;
            nextId++;
            added++;
            hasUnsavedChanges = true;
        }
        Console.WriteLine(added == 0
        ? "Сховище вже заповнене."
        : $"Додано тестових рейсів: {added}.");
    }
    static string ReadLoginText(string prompt, int minLength, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? "").Trim();
            if (value.Contains(' '))
            {
                Console.WriteLine("Логін не повинен містити пробілів.");
                continue;
            }
            if (value.Length < minLength || value.Length > maxLength)
            {
                Console.WriteLine($"Довжина логіна має бути від {minLength} до {maxLength} символів.");
                continue;
            }
            if (!LooksLikeLogin(value))
            {
                Console.WriteLine("Логін може містити лише літери, цифри, крапку та підкреслення.");
                continue;
            }
            return value;
        }
    }
    static string ReadNameText(string prompt, int minLength, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine());
            if (value.Length < minLength)
            {
                Console.WriteLine($"Треба щонайменше {minLength} символи.");
                continue;
            }
            if (value.Length > maxLength)
            {
                Console.WriteLine($"Не більше {maxLength} символів.");
                continue;
            }
            if (!LooksLikeName(value))
            {
                Console.WriteLine("Дозволені лише літери (мінімум 2), пробіли, дефіс, апостроф та крапка. Цифри й спецсимволи заборонені.");
                continue;
            }
            return value;
        }
    }
    static string EditNameText(string label, string current, int minLength, int maxLength)
    {
        while (true)
        {
            Console.Write($"{label} [{current}]: ");
            string value = Normalize(Console.ReadLine());
            if (value.Length == 0)
            {
                return current;
            }
            if (value.Length < minLength || value.Length > maxLength)
            {
                Console.WriteLine($"Довжина має бути від {minLength} до {maxLength} символів.");
                continue;
            }
            if (!LooksLikeName(value))
            {
                Console.WriteLine("Дозволені лише літери (мінімум 2), пробіли, дефіс, апостроф та крапка.");
                continue;
            }
            return value;
        }
    }
    static string ReadVehicleText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine()).ToUpper();
            if (value.Length > 15)
            {
                Console.WriteLine("Не більше 15 символів.");
                continue;
            }
            if (!LooksLikeVehicle(value))
            {
                Console.WriteLine("Введіть коректний номер авто (літери та цифри, наприклад AO1234BC).");
                continue;
            }
            return value;
        }
    }
    static string EditVehicleText(string label, string current)
    {
        while (true)
        {
            Console.Write($"{label} [{current}]: ");
            string value = Normalize(Console.ReadLine()).ToUpper();
            if (value.Length == 0)
            {
                return current;
            }
            if (value.Length > 15 || !LooksLikeVehicle(value))
            {
                Console.WriteLine("Введіть коректний номер авто (літери та цифри, наприклад AO1234BC).");
                continue;
            }
            return value;
        }
    }
    static double EditDouble(string label, double current, double min, double max)
    {
        while (true)
        {
            Console.Write($"{label} [{current:F1}]: ");
            string input = Normalize(Console.ReadLine());
            if (input.Length == 0)
            {
                return current;
            }
            if (TryParseNumber(input, out double value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Потрібне число від {min} до {max}.");
        }
    }
    static string EditFuelText(string label, string current)
    {
        while (true)
        {
            Console.Write($"{label} [{current}]: ");
            string input = Normalize(Console.ReadLine());
            if (input.Length == 0)
            {
                return current;
            }
            if (TryParseNumber(input, out double value) && value >= 0 && value <= 50000)
            {
                return value.ToString("0.##", CultureInfo.InvariantCulture);
            }
            Console.WriteLine("Введіть невід'ємну витрату пального в літрах.");
        }
    }
    static DateTime EditDate(string label, DateTime current)
    {
        while (true)
        {
            Console.Write($"{label} [{current:dd.MM.yyyy}]: ");
            string input = Normalize(Console.ReadLine());
            if (input.Length == 0)
            {
                return current;
            }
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
    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Normalize(Console.ReadLine());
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
            string input = Normalize(Console.ReadLine());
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
            string input = Normalize(Console.ReadLine());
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
            string input = Normalize(Console.ReadLine());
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
        string normalized = Normalize(raw).Replace(',', '.');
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