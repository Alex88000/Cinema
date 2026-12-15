using System;
using System.Globalization;
using System.IO;

using System.Text;


namespace Cinema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // що б укр літери відображались правильно 
            Console.OutputEncoding = Encoding.UTF8;
            //змінна яка керує виходом з програми 
            bool running = true;
            const int MaxSize = 10;
            const int SoldSeats = 60;
            const int TotalSeats = 120;
            const int Capacity = 100;
            


            //паралельні масиви один запис=один і той самий індекс у всіх масивах
            int[] ids = new int[Capacity];              // код сеансу
            string[] titles = new string[Capacity];     // назва фільму
            int[] hallIds = new int[Capacity];          // код залу
            DateTime[] dates = new DateTime[Capacity];  // дата й час
            double[] prices = new double[Capacity];     // ціна квитка
            int[] sold = new int[Capacity];             // продано місць
            int[] totals = new int[Capacity];           // усього місць
            int count = 0;                              // скільки записів зайнято
            int nextId = 1;                             // наступний номер (призначає програма)
                                                        // довідник залів: друга сутність, три поля
            const int CatCapacity = 20;
            int[] catIds = new int[CatCapacity];          // код залу
            string[] catNames = new string[CatCapacity];  // назва залу
            bool[] catActive = new bool[CatCapacity];     // чи активний
            int catCount = 0;                             // скільки залів у довіднику
            int nextCatId = 1;                            // наступний код залу
                                                          // користувачі: третя сутність
            const int UserCapacity = 20;
            int[] userIds = new int[UserCapacity];          // код користувача
            string[] logins = new string[UserCapacity];     // логін
            int[] hashes = new int[UserCapacity];           // відбиток пароля, не сам пароль
            string[] fullNames = new string[UserCapacity];  // прізвище та ім'я
            string[] roles = new string[UserCapacity];      // роль: адміністратор або користувач
            bool[] userActive = new bool[UserCapacity];     // чи активний
            int userCount = 0;                              // скільки користувачів
            int nextUserId = 1;                             // наступний код
            ShowDataPaths();
            LoadAll(ids, titles, hallIds, dates, prices, sold, totals, Capacity, ref count, ref nextId,
                    catIds, catNames, catActive, CatCapacity, ref catCount, ref nextCatId,
                    userIds, logins, hashes, fullNames, roles, userActive, UserCapacity, ref userCount, ref nextUserId);
            Pause();
            // порожнє сховище: програма сама створює першого адміністратора
            if (EnsureFirstAdmin(userIds, logins, hashes, fullNames, roles, userActive, UserCapacity,
                                 ref userCount, ref nextUserId))
            {
                Pause();
            }
            while (running)
            {
                int currentUser = Authenticate(userIds, logins, hashes, fullNames, roles, userActive,
                                               UserCapacity, ref userCount, ref nextUserId);
                if (currentUser == -1)
                {
                    if (hasUnsavedChanges)
                    {
                        Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
                        string answer = Console.ReadLine();
                        if (answer != null && answer.Trim().ToLower() == "так")
                        {
                            SaveAll(ids, titles, hallIds, dates, prices, sold, totals, count,
                                    catIds, catNames, catActive, catCount,
                                    userIds, logins, hashes, fullNames, roles, userActive, userCount);
                        }
                    }
                    running = false;
                    Console.WriteLine("До побачення.");
                    break;
                }
            

                string role = roles[currentUser];   // роль того, хто увійшов
                bool loggedIn = true;
                while (loggedIn)
                {
                    ShowMenu(logins[currentUser], role);
                    string choice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            {
                                ShowAllSessions(ids, titles, hallIds, dates, prices, sold, totals, count, catIds, catNames, catCount);
                                if (count > 0)
                                {
                                    double revenue = CalculateDayRevenue(prices, sold, count);
                                    double occupancy = CalculateTotalOccupancy(sold, totals, count);
                                    Console.WriteLine($"Касовий збір за день: {revenue:F2} грн");
                                    Console.WriteLine($"Заповненість залів: {occupancy:F1}%");
                                }
                                Pause();
                                break;
                            }
                        case "2":
                            AddSession(ids, titles, hallIds, dates, prices, sold, totals, Capacity, ref count, ref nextId,
                                       catIds, catNames, catActive, catCount, role);
                            Pause();
                            break;
                        case "3":
                            FillTestHalls(catIds, catNames, catActive, CatCapacity, ref catCount, ref nextCatId, role);
                            FillTestData(ids, titles, hallIds, dates, prices, sold, totals, Capacity, ref count, ref nextId, role);
                            Pause();
                            break;

                        case "4": ShowAbout(); Pause(); break;
                        case "5":
                            {
                                double priceFrom = ReadDouble("Початкова ціна грн (1-1000): ", 1, 1000);
                                double priceTo = ReadDouble("Кінцева ціна грн: ", priceFrom, 1000);
                                double priceStep = ReadDouble("Крок ціни грн (0,5-1000): ", 0.5, 1000);
                                Console.WriteLine();
                                ShowCostTable(priceFrom, priceTo, priceStep, SoldSeats, TotalSeats);
                                Pause();
                                break;
                            }
                        case "6":
                            {
                                int rows = ReadInt($"Скільки залів (1–{MaxSize}): ", 1, MaxSize);
                                int cols = ReadInt($"Скільки сеансів на день (1–{MaxSize}): ", 1, MaxSize);
                                ShowRevenueTable(rows, cols);
                                Pause();
                                break;
                            }
                        case "7":
                            FindByText(ids, titles, hallIds, dates, prices, sold, totals, count, catIds, catNames, catCount);
                            Pause();
                            break;
                        case "8":
                            FindByPrice(ids, titles, hallIds, dates, prices, sold, totals, count, catIds, catNames, catCount);
                            Pause();
                            break;
                        case "9":
                            ChangeSession(ids, titles, hallIds, dates, prices, sold, totals, count, catIds, catNames, catActive, catCount, role);
                            Pause();
                            break;
                        case "10":
                            DeleteSession(ids, titles, hallIds, dates, prices, sold, totals, ref count, role);
                            Pause();
                            break;
                        case "11":
                            {
                                CalculateSummary(ids, prices, sold, totals, count,
                                                 out double dayRevenue, out double occupancyPct,
                                                 out double maxPrice, out int maxId,
                                                 out double minPrice, out int minId,
                                                 out double avgPrice);
                                Console.WriteLine("Підсумки");
                                if (count == 0)
                                {
                                    Console.WriteLine("Сховище порожнє, підсумків немає.");
                                }
                                else
                                {
                                    Console.WriteLine($"Кількість сеансів:    {count}");
                                    Console.WriteLine($"Касовий збір за день: {dayRevenue:F2} грн");
                                    Console.WriteLine($"Заповненість залів:   {occupancyPct:F1}%");
                                    Console.WriteLine($"Найдорожчий квиток:   {maxPrice:F2} грн (сеанс №{maxId})");
                                    Console.WriteLine($"Найдешевший квиток:   {minPrice:F2} грн (сеанс №{minId})");
                                    Console.WriteLine($"Середня ціна:         {avgPrice:F2} грн");
                                }
                                Pause();
                                break;
                            }
                        case "12":
                            AddCategory(catIds, catNames, catActive, CatCapacity, ref catCount, ref nextCatId, role);
                            Pause();
                            break;
                        case "13":
                            ShowCategories(catIds, catNames, catActive, catCount);
                            Pause();
                            break;
                        case "14":
                            DisableCategory(catIds, catNames, catActive, catCount, role);
                            Pause();
                            break;
                        case "15":
                            {
                                if (catCount == 0)
                                {
                                    Console.WriteLine("Довідник залів порожній.");
                                }
                                else
                                {
                                    int mode = ReadInt("Режим: 1 - кількість сеансів, 2 - касовий збір (грн): ", 1, 2);
                                    bool sumRevenue = mode == 2;
                                    double[,] grid = BuildGrid(hallIds, dates, prices, sold, count, catIds, catCount, sumRevenue);
                                    Console.WriteLine(sumRevenue ? "Касовий збір, грн: зали за місяцями" : "Кількість сеансів: зали за місяцями");
                                    Console.WriteLine();
                                    PrintGrid(grid, catNames);
                                }
                                Pause();
                                break;

                            }
                        case "16": ShowCodes(); Pause(); break;
                        case "17": ShowHashDemo(); Pause(); break;
                        case "18": ChangePassword(currentUser, hashes); Pause(); break;
                        case "19":
                            SaveAll(ids, titles, hallIds, dates, prices, sold, totals, count,
                                    catIds, catNames, catActive, catCount,
                                    userIds, logins, hashes, fullNames, roles, userActive, userCount);
                            Pause();
                            break;
                        case "20":
                            {
                                if (RequireAdmin(role))
                                {
                                    string loginBefore = logins[currentUser];
                                    LoadAll(ids, titles, hallIds, dates, prices, sold, totals, Capacity, ref count, ref nextId,
                                            catIds, catNames, catActive, CatCapacity, ref catCount, ref nextCatId,
                                            userIds, logins, hashes, fullNames, roles, userActive, UserCapacity,
                                            ref userCount, ref nextUserId);
                                    currentUser = FindUserByLogin(logins, userCount, loginBefore);
                                    if (currentUser == -1 || !userActive[currentUser])
                                    {
                                        Console.WriteLine("Вашого облікового запису у файлі немає або його вимкнено. Увійдіть заново.");
                                        loggedIn = false;
                                    }
                                    else
                                    {
                                        role = roles[currentUser];
                                    }
                                }
                                Pause();
                                break;
                            }
                        case "21":
                            ExportCsv(ids, titles, hallIds, dates, prices, sold, totals, count, catIds, catNames, catCount);
                            Pause();
                            break;
                        case "22":
                            ImportCsv(ids, titles, hallIds, dates, prices, sold, totals, Capacity, ref count, ref nextId,
                                      catIds, catNames, catActive, catCount, role);
                            Pause();
                            break;
                        case "23":
                            ShowEscapeDemo();
                            Pause();
                            break;

                        case "0": loggedIn = false; Console.WriteLine("Вихід з облікового запису."); Pause(); break;
                        default:
                            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                            Pause();
                            break;
                    }
                }
            }
        }
        const string Separator = ";";
        const string CsvFile = "records.csv";
        const string CsvHeader = "Номер" + Separator + "Фільм" + Separator + "Зал" + Separator
                               + "Дата й час" + Separator + "Ціна" + Separator + "Продано"
                               + Separator + "Усього місць";

        //Значення з роздільником, лапками чи переносом беремо в лапки.
        //Порядок важливий: спершу подвоюємо внутрішні лапки, потім огортаємо.
        static string Escape(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(Separator)
                           || value.Contains("\"")
                           || value.Contains("\n")
                           || value.Contains("\r");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string SessionToCsvLine(int id, string title, string hall, DateTime date,
                                       double price, int soldSeats, int totalSeats)
        {
            return string.Join(Separator,
                id.ToString(CultureInfo.InvariantCulture),
                Escape(title),
                Escape(hall),
                date.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),   //формат дати явний
                price.ToString("F2", CultureInfo.InvariantCulture),                //дробове з крапкою
                soldSeats.ToString(CultureInfo.InvariantCulture),
                totalSeats.ToString(CultureInfo.InvariantCulture));
        }
        static bool hasUnsavedChanges = false;   //є зміни після останнього збереження чи завантаження
        const string RoleAdmin = "адміністратор";
        const string RoleUser = "користувач";

        static bool IsAdmin(string role)
        {
            return role == RoleAdmin;
        }
        static string Unquote(string value)
        {
            if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
            {
                return value.Substring(1, value.Length - 2).Replace("\"\"", "\"");
            }
            return value;
        }

        // Перше поле першого рядка не число: значить це заголовок
        static bool IsHeader(string line)
        {
            string first = Unquote(line.Split(Separator)[0].Trim());
            return !int.TryParse(first, out _);
        }

        static int FindHallByName(string[] catNames, int catCount, string name)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }
        static bool TryParseCsvLine(string line, int[] catIds, string[] catNames, bool[] catActive, int catCount,
                            out string title, out int hallId, out DateTime date, out double price,
                            out int soldSeats, out int totalSeats, out string error)
        {
            title = ""; hallId = 0; date = DateTime.MinValue; price = 0;
            soldSeats = 0; totalSeats = 0; error = "";

            string[] parts = line.Split(Separator);
            if (parts.Length != 7)
            {
                error = $"полів {parts.Length} замість 7";
                return false;
            }
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = Unquote(parts[i].Trim());
            }
            if (!int.TryParse(parts[0], out _))
            {
                error = $"номер «{parts[0]}» не є числом";
                return false;
            }
            string name = Normalize(parts[1]);
            if (CheckName(name, 60) != null)
            {
                error = $"назва «{parts[1]}» порожня, задовга або має недопустимі символи";
                return false;
            }
            title = name;
            int hallIndex = FindHallByName(catNames, catCount, Normalize(parts[2]));
            if (hallIndex == -1)
            {
                error = $"зал «{parts[2]}» відсутній у довіднику";
                return false;
            }
            if (!catActive[hallIndex])
            {
                error = $"зал «{parts[2]}» вимкнено";
                return false;
            }
            hallId = catIds[hallIndex];

            string[] formats = { "dd.MM.yyyy HH:mm", "d.M.yyyy H:mm", "dd.MM.yyyy", "d.M.yyyy" };
            if (!DateTime.TryParseExact(parts[3], formats, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
            {
                error = $"дата «{parts[3]}» не існує або формат не дд.мм.рррр гг:хх";
                return false;
            }
            string priceText = parts[4].Replace(',', '.');   // Excel може дати кому
            if (!double.TryParse(priceText, NumberStyles.Float, CultureInfo.InvariantCulture, out price))
            {
                error = $"ціна «{parts[4]}» не є числом";
                return false;
            }
            if (!(price >= 1 && price <= 1000))              // так відсіюється і NaN
            {
                error = $"ціна {parts[4]} поза межами 1–1000";
                return false;
            }
            if (!int.TryParse(parts[5], out soldSeats))
            {
                error = $"«{parts[5]}» (продано) не є цілим числом";
                return false;
            }
            if (!int.TryParse(parts[6], out totalSeats))
            {
                error = $"«{parts[6]}» (усього місць) не є цілим числом";
                return false;
            }
            if (totalSeats < 1 || totalSeats > 500)
            {
                error = $"усього місць {totalSeats} поза межами 1–500";
                return false;
            }
            if (soldSeats < 0 || soldSeats > totalSeats)
            {
                error = $"продано {soldSeats} при {totalSeats} місцях";
                return false;
            }
            return true;
        }
        static void ImportCsv(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                      double[] prices, int[] sold, int[] totals,
                      int capacity, ref int count, ref int nextId,
                      int[] catIds, string[] catNames, bool[] catActive, int catCount, string role)
        {
            if (!RequireAdmin(role))
            {
                return;
            }
            int mode = ReadInt("Режим: 1 - додати до наявних, 2 - замінити все сховище: ", 1, 2);
            bool replace = mode == 2;

            Console.Write($"Файл для імпорту (Enter — {CsvFile}): ");
            string fileName = Normalize(Console.ReadLine());
            if (fileName == "") fileName = CsvFile;
            string path = PathTo(fileName);

            if (replace && count > 0)
            {
                Console.Write($"Усі наявні сеанси ({count}) буде замінено. Продовжити? (так/ні): ");
                string answer = Console.ReadLine();
                if (answer == null || answer.Trim().ToLower() != "так")
                {
                    Console.WriteLine("Скасовано.");
                    return;
                }
            }

            string[] lines = ReadCsvLines(path);
            if (lines == null)
            {
                return;   // повідомлення вже виведено, сховище не чіпали
            }

            int oldCount = count;
            int oldNextId = nextId;
            if (replace)
            {
                count = 0;       // файл прочитано успішно, тепер можна починати з порожнього
                nextId = 1;
            }

            string[] errors = new string[lines.Length];
            int read = 0;
            int accepted = 0;
            int rejected = 0;
            int overflow = 0;
            bool headerChecked = false;
            bool headerSkipped = false;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (!headerChecked)
                {
                    headerChecked = true;
                    if (IsHeader(lines[i]))
                    {
                        headerSkipped = true;
                        continue;
                    }
                }
                read++;
                if (count == capacity)
                {
                    overflow++;      // місця немає: рядок не розбираємо, лише рахуємо
                    continue;
                }
                if (!TryParseCsvLine(lines[i], catIds, catNames, catActive, catCount,
                                     out string title, out int hallId, out DateTime date,
                                     out double price, out int soldSeats, out int totalSeats,
                                     out string error))
                {
                    errors[rejected] = $"рядок {i + 1}: {error}";
                    rejected++;
                    continue;
                }
                AddRecord(ids, titles, hallIds, dates, prices, sold, totals,
                          capacity, ref count, ref nextId,
                          title, hallId, date, price, soldSeats, totalSeats);
                accepted++;
            }

            if (replace && accepted == 0)
            {
                count = oldCount;    // нічого не прийнято: наявні сеанси лишаються
                nextId = oldNextId;
                Console.WriteLine("У файлі немає жодного прийнятного рядка: наявні сеанси лишено без змін.");
            }

            Console.WriteLine();
            Console.WriteLine(replace ? "Режим: заміна сховища." : "Режим: додавання до наявних.");
            if (headerSkipped) Console.WriteLine("Заголовок пропущено.");
            Console.WriteLine($"Прочитано рядків: {read}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто: {rejected}");
            for (int k = 0; k < rejected; k++)
            {
                Console.WriteLine("  " + errors[k]);
            }
            if (overflow > 0)
            {
                Console.WriteLine($"Не вмістилося (сховище заповнене, максимум {capacity}): {overflow}");
            }
        

        Console.WriteLine();
            if (headerSkipped) Console.WriteLine("Заголовок пропущено.");
            Console.WriteLine($"Прочитано рядків: {read}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто: {rejected}");
            for (int k = 0; k < rejected; k++)
            {
                Console.WriteLine("  " + errors[k]);
            }
        }
        static string[] ReadCsvLines(string path)
        {
            try
            {
                return File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл не знайдено: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Папку не знайдено: {Path.GetDirectoryName(path)}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на читання цього файлу.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл (можливо, він відкритий в іншій програмі, наприклад Excel): {e.Message}");
            }
            return null;
        }

        static bool WriteCsvLines(string path, string[] lines)
        {
            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Папку не знайдено: {Path.GetDirectoryName(path)}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на запис у цей файл або папку.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати файл (можливо, він відкритий в Excel): {e.Message}");
            }
            return false;
        }

        //Перевірка прав усередині самої дії.Сховати пункт меню мало
        //метод має відмовити сам навіть якщо його викликали в обхід меню.
        static bool RequireAdmin(string role)
        {
            if (IsAdmin(role))
            {
                return true;
            }
            Console.WriteLine("Відмовлено: ця дія доступна лише адміністратору.");
            return false;
        }

        //Зміна пароля:поточний потім двічі новий.
        static void ChangePassword(int userIndex, int[] hashes)
        {
            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != hashes[userIndex])
            {
                Console.WriteLine("Поточний пароль неправильний.");
                return;
            }
            string first = ReadPassword("Новий пароль (щонайменше 4 символи): ");
            if (first.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }
            string second = ReadPassword("Повторіть новий пароль: ");
            if (first != second)
            {
                Console.WriteLine("Паролі не збіглися. Пароль не змінено.");
                return;
            }
            if (PasswordHash(first) == hashes[userIndex])
            {
                Console.WriteLine("Новий пароль збігається з поточним.");
                return;
            }
            hashes[userIndex] = PasswordHash(first);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль змінено.");
        }

        //місце де пишуться масиви користувачів. false якщо сховище заповнене.
        static bool AddUserRecord(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                                  string[] roles, bool[] userActive, int userCapacity,
                                  ref int userCount, ref int nextUserId,
                                  string login, int hash, string fullName, string role)
        {
            if (userCount == userCapacity)
            {
                return false;
            }
            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = hash;          //пароль не зберігаємо,лише відбиток
            fullNames[userCount] = fullName;
            roles[userCount] = role;
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
            return true;
        }

        //Порожнє сховище. програма сама створює першого адміністратора.
        static bool EnsureFirstAdmin(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                                     string[] roles, bool[] userActive, int userCapacity,
                                     ref int userCount, ref int nextUserId)
        {
            if (userCount > 0)
            {
                return false;
            }
            AddUserRecord(userIds, logins, hashes, fullNames, roles, userActive, userCapacity,
                          ref userCount, ref nextUserId,
                          "admin", PasswordHash("admin123"), "Адміністратор системи", RoleAdmin);
            Console.WriteLine("Сховище користувачів порожнє. Створено першого адміністратора.");
            Console.WriteLine("Логін: admin, пароль: admin123.");
            return true;
        }

        //Логін. літери цифри й _ без пробілів.
        static bool IsValidLogin(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!char.IsLetterOrDigit(c) && c != '_')
                {
                    return false;
                }
            }
            return true;
        }

        static string ReadLogin(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length < minLength || value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: від {minLength} до {maxLength} символів.");
                    continue;
                }
                if (!IsValidLogin(value))
                {
                    Console.WriteLine("Помилка: лише літери, цифри й підкреслення, без пробілів.");
                    continue;
                }
                return value;
            }
        }

        //Реєстрація.Роль не питаємо вона завжди "користувач".
        static bool Register(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                             string[] roles, bool[] userActive, int userCapacity,
                             ref int userCount, ref int nextUserId)
        {
            if (userCount == userCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }
            string login = ReadLogin("Логін (3-20 символів): ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }
            string password = ReadPassword("Пароль (щонайменше 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }
            string fullName = ReadName("Прізвище та ім'я: ", 40);
            AddUserRecord(userIds, logins, hashes, fullNames, roles, userActive, userCapacity,
                          ref userCount, ref nextUserId,
                          login, PasswordHash(password), fullName, RoleUser);
            Console.WriteLine($"Користувача {login} створено.");
            return true;
        }

        //Вхід. Повертає позицію користувача або -1.
        //Повідомлення одне на обидва випадки, щоб не підказувати, які логіни існують.
        static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            string login = ReadText("Логін: ");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && hashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        //Стартовий екран. До входу жодна дія меню недоступна.
        //Повертає позицію користувача що увійшов, або -1 (вихід із програми).
        static int Authenticate(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                                string[] roles, bool[] userActive, int userCapacity,
                                ref int userCount, ref int nextUserId)
        {
            while (true)
            {
                Console.WriteLine("Кінотеатр: вхід");
                Console.WriteLine("1-увійти");
                Console.WriteLine("2-зареєструватися");
                Console.WriteLine("0-вихід із програми");
                Console.Write("Ваш вибір: ");
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();
                if (choice == "1")
                {
                    int index = Login(logins, hashes, userActive, userCount);
                    if (index != -1)
                    {
                        Console.WriteLine($"Вхід виконано: {fullNames[index]} ({roles[index]}).");
                        Pause();
                        return index;
                    }
                    Pause();
                }
                else if (choice == "2")
                {
                    Register(userIds, logins, hashes, fullNames, roles, userActive, userCapacity,
                             ref userCount, ref nextUserId);
                    Pause();
                }
                else if (choice == "0")
                {
                    return -1;
                }
                else
                {
                    Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                    Pause();
                }
            }
        }
        static void ExportCsv(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                      double[] prices, int[] sold, int[] totals, int count,
                      int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, нічого вивантажувати.");
                return;
            }
            Console.Write($"Файл для експорту (Enter — {CsvFile}): ");
            string fileName = Normalize(Console.ReadLine());
            if (fileName == "") fileName = CsvFile;
            string path = PathTo(fileName);

            string[] lines = new string[count + 1];
            lines[0] = CsvHeader;
            for (int i = 0; i < count; i++)
            {
                string hall = CategoryName(catIds, catNames, catCount, hallIds[i]);
                lines[i + 1] = SessionToCsvLine(ids[i], titles[i], hall, dates[i], prices[i], sold[i], totals[i]);
            }
            if (WriteCsvLines(path, lines))
            {
                Console.WriteLine($"Вивантажено сеансів: {count}.");
                Console.WriteLine($"Файл: {path}");
            }
        }
        static void ShowEscapeDemo()
        {
            string[] samples = { "Інтерстеллар", "Тіні; забутих предків",
                         "Екран 15\" Full HD", "Він сказав \"так\"; пішов" };
            string[] lines = new string[samples.Length + 1];
            lines[0] = CsvHeader;
            Console.WriteLine($"{"Було",-30}Стало");
            Console.WriteLine(new string('-', 62));
            for (int i = 0; i < samples.Length; i++)
            {
                Console.WriteLine($"{samples[i],-30}{Escape(samples[i])}");
                lines[i + 1] = SessionToCsvLine(i + 1, samples[i], "Малий зал",
                                                new DateTime(2026, 12, 20, 18, 30, 0), 150, 40, 80);
            }
            if (WriteLines("escape-demo.csv", lines))
            {
                Console.WriteLine();
                Console.WriteLine("Файл: " + PathTo("escape-demo.csv"));
            }
        }

        //Таблиця:символ, його код Unicode і скільки байтів він займає в UTF-8.
        static void PrintCodeTable(string text)
        {
            Console.WriteLine($"{"Символ",-10}{"Код",9}{"U+",9}{"Байтів",8}  {"UTF-8 (hex)",-12}");
            Console.WriteLine(new string('-', 52));
            int symbols = 0;
            int i = 0;
            while (i < text.Length)
            {
                int step = char.IsSurrogatePair(text, i) ? 2 : 1;   //емодзі займає два char
                string symbol = text.Substring(i, step);
                int code = step == 2 ? char.ConvertToUtf32(text, i) : (int)text[i];
                byte[] bytes = Encoding.UTF8.GetBytes(symbol);
                string shown = symbol == " " ? "(пробіл)" : symbol;
                string u = "U+" + code.ToString("X4");
                string hex = BitConverter.ToString(bytes).Replace('-', ' ');
                Console.WriteLine($"{shown,-10}{code,9}{u,9}{bytes.Length,8}  {hex,-12}");
                symbols++;
                i += step;
            }
            Console.WriteLine();
            Console.WriteLine($"Символів (кодових позицій): {symbols}");
            Console.WriteLine($"Length (елементів char):    {text.Length}");
            Console.WriteLine($"Байтів у UTF-8:             {Encoding.UTF8.GetByteCount(text)}");
        }

        //Читає рядок як є(пробіли не обрізаємо вони теж символи).
        static void ShowCodes()
        {
            Console.Write("Рядок для досліду (латиниця, кирилиця, цифри, емодзі): ");
            string text = Console.ReadLine();
            if (string.IsNullOrEmpty(text))
            {
                Console.WriteLine("Порожній рядок.");
                return;
            }
            Console.WriteLine();
            PrintCodeTable(text);
        }

        //Пароль не зберігається, зберігається число з нього.
        //Множення на 31 робить так, що «абв» і «вба» дають різні числа.
        static int PasswordHash(string password)
        {
            unchecked   //переповнення int тут нормальне
            {
                int hash = 7;
                for (int i = 0; i < password.Length; i++)
                {
                    hash = hash * 31 + (int)password[i];
                }
                return hash;
            }
        }

        //Введення пароля зірочками.ReadKey(true) не показує натиснуту клавішу.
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
                        Console.Write("\b \b");   //крок назад, пробіл, ще крок назад
                    }
                    continue;
                }
                if (char.IsControl(key.KeyChar))
                {
                    continue;   // Esc, Tab та інші службові клавіші ігноруємо
                }
                password += key.KeyChar;
                Console.Write("*");
            }
        }

        //Дослід:чотири пароля й їхні відбитки.
        static void ShowHashDemo()
        {
            string[] passwords = { "Pass1234", "Secret77", "Pass1243", "Pass1234" };
            string[] notes = { "перший пароль",
                       "інший пароль",
                       "ті самі символи, дві останні переставлено",
                       "перший пароль удруге" };
            int first = PasswordHash(passwords[0]);
            Console.WriteLine($"{"№",2}  {"Пароль",-10}{"Відбиток",13}  {"Збіг із №1",-11}Пояснення");
            Console.WriteLine(new string('-', 78));
            for (int i = 0; i < passwords.Length; i++)
            {
                int hash = PasswordHash(passwords[i]);
                string same = i == 0 ? "—" : (hash == first ? "так" : "ні");
                Console.WriteLine($"{i + 1,2}  {passwords[i],-10}{hash,13}  {same,-11}{notes[i]}");
            }
        }
        const string RecordsFile = "records.txt";
        const string CategoriesFile = "categories.txt";
        const string UsersFile = "users.txt";

        //Файл лежить у робочій папці програми (bin\Debug\net8.0), а не поруч із кодом
        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void ShowDataPaths()
        {
            Console.WriteLine("Файли даних:");
            Console.WriteLine("  " + PathTo(CategoriesFile));
            Console.WriteLine("  " + PathTo(UsersFile));
            Console.WriteLine("  " + PathTo(RecordsFile));
        }

        //Один виклик WriteAllLines на весь файл: він затирає попередній вміст.
        // Помилка (файл відкрито в іншій програмі. папка лише для читання) не валить програму.
        static bool WriteLines(string fileName, string[] lines)
        {
            try
            {
                File.WriteAllLines(PathTo(fileName), lines, Encoding.UTF8);
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти {fileName}: {e.Message}");
                return false;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Не вдалося зберегти {fileName}: {e.Message}");
                return false;
            }
        }
        static bool SaveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string[] lines = new string[catCount];
            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + catNames[i] + ";" + (catActive[i] ? "1" : "0");
            }
            if (!WriteLines(CategoriesFile, lines))
            {
                return false;
            }
            Console.WriteLine($"Збережено залів: {catCount}.");
            return true;
        }

        static bool SaveUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                              string[] roles, bool[] userActive, int userCount)
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";" + logins[i] + ";"
                         + hashes[i].ToString(CultureInfo.InvariantCulture) + ";"
                         + fullNames[i] + ";" + roles[i] + ";" + (userActive[i] ? "1" : "0");
            }
            if (!WriteLines(UsersFile, lines))
            {
                return false;
            }
            Console.WriteLine($"Збережено користувачів: {userCount}.");
            return true;
        }

        static bool SaveRecords(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                                double[] prices, int[] sold, int[] totals, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";" + titles[i] + ";" + hallIds[i] + ";"
                         + dates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ";"   //формат дати явний
                         + prices[i].ToString(CultureInfo.InvariantCulture) + ";"                      //дробове з крапкою
                         + sold[i] + ";" + totals[i];
            }
            if (!WriteLines(RecordsFile, lines))
            {
                return false;
            }
            Console.WriteLine($"Збережено сеансів: {count}.");
            return true;
        }
        static bool SaveAll(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                    double[] prices, int[] sold, int[] totals, int count,
                    int[] catIds, string[] catNames, bool[] catActive, int catCount,
                    int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                    string[] roles, bool[] userActive, int userCount)
        {
            bool okCat = SaveCategories(catIds, catNames, catActive, catCount);
            bool okUsers = SaveUsers(userIds, logins, hashes, fullNames, roles, userActive, userCount);
            bool okRec = SaveRecords(ids, titles, hallIds, dates, prices, sold, totals, count);
            bool ok = okCat && okUsers && okRec;
            if (ok)
            {
                hasUnsavedChanges = false;   // скидає саме збереження
            }
            return ok;
        }
        //Повертає рядки файлу або null, якщо файлу немає чи його не вдалося прочитати
        static string[] ReadLines(string fileName)
        {
            string path = PathTo(fileName);
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {fileName} не знайдено, дані не змінено (при першому запуску це нормально).");
                return null;
            }
            try
            {
                return File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати {fileName}: {e.Message}");
                return null;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Не вдалося прочитати {fileName}: {e.Message}");
                return null;
            }
        }

        static int FindUserByLogin(string[] logins, int userCount, string login)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }
        static bool TryParseCategory(string line, out int id, out string name, out bool active)
        {
            id = 0; name = ""; active = false;
            string[] parts = line.Split(';');
            if (parts.Length != 3) return false;                       // битий рядок
            if (!int.TryParse(parts[0], out id) || id < 1) return false;
            if (CheckName(parts[1], 12) != null) return false;
            if (parts[2] != "0" && parts[2] != "1") return false;
            name = parts[1];
            active = parts[2] == "1";
            return true;
        }

        static bool TryParseUser(string line, out int id, out string login, out int hash,
                                 out string fullName, out string role, out bool active)
        {
            id = 0; login = ""; hash = 0; fullName = ""; role = ""; active = false;
            string[] parts = line.Split(';');
            if (parts.Length != 6) return false;
            if (!int.TryParse(parts[0], out id) || id < 1) return false;
            if (parts[1].Length < 3 || parts[1].Length > 20 || !IsValidLogin(parts[1])) return false;
            if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out hash)) return false;
            if (CheckName(parts[3], 40) != null) return false;
            if (parts[4] != RoleAdmin && parts[4] != RoleUser) return false;
            if (parts[5] != "0" && parts[5] != "1") return false;
            login = parts[1];
            fullName = parts[3];
            role = parts[4];
            active = parts[5] == "1";
            return true;
        }

        static bool TryParseSession(string line, out int id, out string title, out int hallId,
                                    out DateTime date, out double price, out int soldSeats, out int totalSeats)
        {
            id = 0; title = ""; hallId = 0; date = DateTime.MinValue;
            price = 0; soldSeats = 0; totalSeats = 0;
            string[] parts = line.Split(';');
            if (parts.Length != 7) return false;
            if (!int.TryParse(parts[0], out id) || id < 1) return false;
            if (CheckName(parts[1], 60) != null) return false;
            if (!int.TryParse(parts[2], out hallId) || hallId < 1) return false;
            if (!DateTime.TryParseExact(parts[3], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date)) return false;
            if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out price)) return false;
            if (!(price >= 1 && price <= 1000)) return false;           // так відсіюється і NaN
            if (!int.TryParse(parts[5], out soldSeats) || !int.TryParse(parts[6], out totalSeats)) return false;
            if (totalSeats < 1 || totalSeats > 500 || soldSeats < 0 || soldSeats > totalSeats) return false;
            title = parts[1];
            return true;
        }
        static bool LoadCategories(int[] catIds, string[] catNames, bool[] catActive,
                           int catCapacity, ref int catCount, ref int nextCatId)
        {
            string[] lines = ReadLines(CategoriesFile);
            if (lines == null) return false;
            catCount = 0;                       //без цього записи подвоїлись би
            int maxId = 0;
            int bad = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;     //порожній останній рядок
                if (catCount == catCapacity)
                {
                    Console.WriteLine("У файлі більше залів, ніж уміщає довідник. Решту пропущено.");
                    break;
                }
                if (!TryParseCategory(lines[i], out int id, out string name, out bool active)
                    || CategoryIndex(catIds, catCount, id) != -1)
                {
                    bad++;
                    continue;
                }
                catIds[catCount] = id;
                catNames[catCount] = name;
                catActive[catCount] = active;
                catCount++;
                if (id > maxId) maxId = id;
            }
            nextCatId = maxId + 1;              //наступний код не збігається з наявними
            Console.WriteLine($"Завантажено залів: {catCount}.");
            if (bad > 0) Console.WriteLine($"Пропущено пошкоджених рядків: {bad}.");
            return true;
        }

        static bool LoadUsers(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                              string[] roles, bool[] userActive, int userCapacity,
                              ref int userCount, ref int nextUserId)
        {
            string[] lines = ReadLines(UsersFile);
            if (lines == null) return false;
            userCount = 0;
            int maxId = 0;
            int bad = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == userCapacity)
                {
                    Console.WriteLine("У файлі більше користувачів, ніж уміщає сховище. Решту пропущено.");
                    break;
                }
                if (!TryParseUser(lines[i], out int id, out string login, out int hash,
                                  out string fullName, out string role, out bool active)
                    || FindIndexById(userIds, userCount, id) != -1
                    || FindUserByLogin(logins, userCount, login) != -1)
                {
                    bad++;
                    continue;
                }
                userIds[userCount] = id;
                logins[userCount] = login;
                hashes[userCount] = hash;
                fullNames[userCount] = fullName;
                roles[userCount] = role;
                userActive[userCount] = active;
                userCount++;
                if (id > maxId) maxId = id;
            }
            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
            if (bad > 0) Console.WriteLine($"Пропущено пошкоджених рядків: {bad}.");
            return true;
        }

        static bool LoadRecords(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                                double[] prices, int[] sold, int[] totals,
                                int capacity, ref int count, ref int nextId,
                                int[] catIds, int catCount)
        {
            string[] lines = ReadLines(RecordsFile);
            if (lines == null) return false;
            count = 0;
            int maxId = 0;
            int bad = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == capacity)
                {
                    Console.WriteLine("У файлі більше сеансів, ніж уміщає сховище. Решту пропущено.");
                    break;
                }
                //код залу звіряємо з довідником, тому довідник має бути завантажений раніше
                if (!TryParseSession(lines[i], out int id, out string title, out int hallId,
                                     out DateTime date, out double price, out int soldSeats, out int totalSeats)
                    || CategoryIndex(catIds, catCount, hallId) == -1
                    || FindIndexById(ids, count, id) != -1)
                {
                    bad++;
                    continue;
                }
                ids[count] = id;
                titles[count] = title;
                hallIds[count] = hallId;
                dates[count] = date;
                prices[count] = price;
                sold[count] = soldSeats;
                totals[count] = totalSeats;
                count++;
                if (id > maxId) maxId = id;
            }
            nextId = maxId + 1;
            Console.WriteLine($"Завантажено сеансів: {count}.");
            if (bad > 0) Console.WriteLine($"Пропущено пошкоджених рядків: {bad}.");
            return true;
        }
        static void LoadAll(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                    double[] prices, int[] sold, int[] totals,
                    int capacity, ref int count, ref int nextId,
                    int[] catIds, string[] catNames, bool[] catActive,
                    int catCapacity, ref int catCount, ref int nextCatId,
                    int[] userIds, string[] logins, int[] hashes, string[] fullNames,
                    string[] roles, bool[] userActive,
                    int userCapacity, ref int userCount, ref int nextUserId)
        {
           
            bool okCat = LoadCategories(catIds, catNames, catActive, catCapacity, ref catCount, ref nextCatId);
            bool okUsers = LoadUsers(userIds, logins, hashes, fullNames, roles, userActive, userCapacity,
                                     ref userCount, ref nextUserId);
            bool okRec = LoadRecords(ids, titles, hallIds, dates, prices, sold, totals, capacity, ref count, ref nextId,
                                     catIds, catCount);
            if (okCat && okUsers && okRec)
            {
                hasUnsavedChanges = false;   // пам'ять збігається з файлами
            }
        }

        //меню 
        //меню залежить від ролі
        static void ShowMenu(string login, string role)
        {
            bool admin = IsAdmin(role);
            Console.WriteLine($"Кінотеатр. Ви увійшли як {login} ({role})");
            Console.WriteLine("1-показати всі сеанси");
            if (admin) Console.WriteLine("2-додати сеанс");
            if (admin) Console.WriteLine("3-заповнити тестовими даними");
            Console.WriteLine("4-довідка про програму");
            Console.WriteLine("5-вартість квитків");
            Console.WriteLine("6-можлива виручка");
            Console.WriteLine("7-пошук за текстом (назва, зал)");
            Console.WriteLine("8-пошук за діапазоном ціни");
            if (admin) Console.WriteLine("9-змінити сеанс");
            if (admin) Console.WriteLine("10-видалити сеанс");
            Console.WriteLine("11-підсумки");
            if (admin) Console.WriteLine("12-додати зал");
            Console.WriteLine("13-показати довідник залів");
            if (admin) Console.WriteLine("14-вимкнути зал");
            Console.WriteLine("15-зведена таблиця: зали і місяці");
            Console.WriteLine("16-дослід: коди символів і байти UTF-8");
            Console.WriteLine("17-дослід: відбитки паролів");
            Console.WriteLine("18-змінити пароль");
            Console.WriteLine("19-зберегти дані у файли");
            if (admin) Console.WriteLine("20-завантажити дані з файлів");
            Console.WriteLine("21-експорт сеансів у CSV");
            if (admin) Console.WriteLine("22-імпорт сеансів із CSV");
            Console.WriteLine("23-дослід: Escape і CSV");
            Console.WriteLine("0-вийти з облікового запису");
            Console.Write("Ваш вибір: ");
        }

        // пауза що б результат не зникав після очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
        // Довідка 
        static void ShowAbout()
        {
            Console.WriteLine("Тема: Кінотеатр.");
            Console.WriteLine("Облік кіносеансів у залах кінотеатру.");
            Console.WriteLine("Сутності: Користувач, Сеанс, Зал (довідник).");
            Console.WriteLine("Головна сутність: Сеанс. Полів: 7.");
            Console.WriteLine();
            Console.WriteLine("Поля сутності «Сеанс»:");
            Console.WriteLine("  int      — код сеансу (призначає програма)");
            Console.WriteLine("  string   — назва фільму");
            Console.WriteLine("  int      — код залу (з довідника «Зал»)");
            Console.WriteLine("  DateTime — дата й час сеансу");
            Console.WriteLine("  double   — ціна квитка");
            Console.WriteLine("  int      — продано місць");
            Console.WriteLine("  int      — усього місць");
            Console.WriteLine();
            Console.WriteLine("Підсумкова величина: заповненість залів у відсотках");
            Console.WriteLine("і касовий збір за день.");
        }
        // рахує заповненість у % нічого не виводить
        static double CalculateOccupancy(int sold, int total)
        {
            if (total <= 0)
            {
                return 0;      // рання відмова, на нуль ділити не можна
            }
            return 100.0 * sold / total;
        }
        // Сума ціна * продані місця за всіма сеансами. Порожнє сховище дає0.
        static double CalculateDayRevenue(double[] prices, int[] sold, int count)
        {
            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += CalculateRevenue(prices[i], sold[i]);
            }
            return sum;
        }

        // Заповненість у % усього продано /  місць.Порожнє сховище дає 0.
        static double CalculateTotalOccupancy(int[] sold, int[] totals, int count)
        {
            int soldSum = 0;
            int totalSum = 0;
            for (int i = 0; i < count; i++)
            {
                soldSum += sold[i];
                totalSum += totals[i];
            }
            return CalculateOccupancy(soldSum, totalSum);
        }
        static double CalculateRevenue(double price, int seats)
        {
            return price * seats;
        }

        //таблиця сеанса 
        static void ShowCostTable(double priceFrom, double priceTo, double priceStep,
                           int soldSeats, int totalSeats)
        {
            Console.WriteLine("Касовий збір за сеанс залежно від ціни квитка");
            Console.WriteLine($"Заповненість залу: {CalculateOccupancy(soldSeats, totalSeats):F1}%");
            Console.WriteLine();
            PrintCostTable(priceFrom, priceTo, priceStep, soldSeats, totalSeats);
        }
        // табулювання: початок, кінець, крок
        static void PrintCostTable(double priceFrom, double priceTo, double priceStep, int soldSeats, int totalSeats)
        {
            Console.WriteLine($"{"Ціна, грн",12}{$"Збір ({soldSeats} міс.)",18}{$"Збір ({totalSeats} міс.)",18}");
            Console.WriteLine(new string('-', 48));

            // цикл малює рівну таблицю розрахунків
            for (double price = priceFrom; price <= priceTo + 1e-9; price += priceStep)
            {
                double soldRevenue = CalculateRevenue(price, soldSeats);
                double fullRevenue = CalculateRevenue(price, totalSeats);
                Console.WriteLine($"{price,12:F2}{soldRevenue,18:F2}{fullRevenue,18:F2}");
            }
        }
        // місце де записуються всі масиви.Повертає false якщо сховище заповнене.
        static bool AddRecord(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                              double[] prices, int[] sold, int[] totals,
                              int capacity, ref int count, ref int nextId,
                              string title, int hallId, DateTime date, double price,
                              int soldSeats, int totalSeats)

        {
            if (count == capacity)
            {
                return false;       //перевірка ДО запису
            }
            ids[count] = nextId;    //номер призначає програма
            titles[count] = title;
            hallIds[count] = hallId;
            dates[count] = date;
            prices[count] = price;
            sold[count] = soldSeats;
            totals[count] = totalSeats;
            count++;
            nextId++;
            return true;
        }

        
        //збір все в локальні змінні і потім пишемо в масиви
        static void AddSession(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                               double[] prices, int[] sold, int[] totals,
                                                             int capacity, ref int count, ref int nextId, int[] catIds, string[] catNames, bool[] catActive, int catCount, string role)
        {
            if (!RequireAdmin(role))
            {
                return;
            }
            int hallId = ChooseHall(catIds, catNames, catActive, catCount);
            if (hallId == -1)
            {
                return;
            }
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }
            string title = ReadName("Назва фільму: ", 60);

            DateTime date = ReadDate("Дата й час (дд.мм.рррр гг:хх): ");
            double price = ReadDouble("Ціна квитка грн (1-1000): ", 1, 1000);
            int totalSeats = ReadInt("Усього місць (1–500): ", 1, 500);
            int soldSeats = ReadInt($"Продано місць (0–{totalSeats}): ", 0, totalSeats);

            AddRecord(ids, titles, hallIds, dates, prices, sold, totals,
                      capacity, ref count, ref nextId,
                      title, hallId, date, price, soldSeats, totalSeats);
            Console.WriteLine($"Додано сеанс №{ids[count - 1]}.");   // count уже збільшено
        }

        //Рядок незмінний:Trim і Replace повертають НОВИЙ рядок, тому присвоюємо назад.
        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  "))              //у лапках ДВА пробіли
            {
                result = result.Replace("  ", " ");    //два пробіли -> один
            }
            return result;
        }

        static int CountLetters(string value)
        {
            int n = 0;
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsLetter(value[i])) n++;
            }
            return n;
        }

        //Літери, пробіли, дефіси, апострофи;щонайменше дві літери.
        static bool LooksLikeName(string value)
        {
            if (CountLetters(value) < 2) return false;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];   // char порівнюємо з одинарними лапками
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }
            return true;
        }

        //Повертає текст помилки або null, якщо значення добре.
        static string CheckName(string value, int maxLength)
        {
            if (value.Length > maxLength)
            {
                return $"Помилка: не більше {maxLength} символів.";
            }
            if (!LooksLikeName(value))
            {
                return "Помилка: лише літери, пробіли, дефіси й апострофи, щонайменше дві літери.";
            }
            return null;
        }

        static string ReadName(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                string error = CheckName(value, maxLength);
                if (error == null)
                {
                    return value;
                }
                Console.WriteLine(error);
            }
        }
        //рядок не може бути порожнім
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine());
                if (text != "")
                {
                    return text;
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }

        //дата і час у форматі дд.мм.рррр гг:хх
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                if (DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime value))
                {
                    return value;
                }
                Console.WriteLine("Помилка: формат дд.мм.рррр гг:хх, наприклад 28.11.2026 18:30.");
            }
        }
        // Будує сітку: рядки це зали (позиція в довіднику), стовпці це місяці.
        // Один метод для двох режимів: кількість сеансів або сума збору. Нічого не виводить.
        static double[,] BuildGrid(int[] hallIds, DateTime[] dates, double[] prices, int[] sold, int count,
                                   int[] catIds, int catCount, bool sumRevenue)
        {
            double[,] grid = new double[catCount, 12];   // новий масив уже заповнений нулями
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(catIds, catCount, hallIds[k]);   // позиція залу в довіднику
                int col = dates[k].Month - 1;                            // місяць 1..12 -> індекс 0..11
                if (row >= 0)
                {
                    if (sumRevenue)
                    {
                        grid[row, col] += CalculateRevenue(prices[k], sold[k]);
                    }
                    else
                    {
                        grid[row, col] += 1;
                    }
                }
            }
            return grid;
        }

        //Виводить сітку з підсумками по краях і перевіркою
        static void PrintGrid(double[,] grid, string[] catNames)
        {
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            int rows = grid.GetLength(0);   // рядки;не grid.Length, це кількість усіх комірок
            int cols = grid.GetLength(1);   // стовпці
            double[] colTotals = new double[cols];   // накопичуються через усю таблицю
            double grandTotal = 0;

            Console.Write($"{"Зал",-14}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{months[j],7}");
            }
            Console.WriteLine($"{"Разом",9}");
            Console.WriteLine(new string('-', 14 + 7 * cols + 9));

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;   //свій для кожного рядка, тому оголошено всередині зовнішнього циклу
                Console.Write($"{catNames[i],-14}");
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    Console.Write($"{grid[i, j],7:F0}");
                }
                Console.WriteLine($"{rowTotal,9:F0}");   //після внутрішнього циклу
                grandTotal += rowTotal;
            }

            Console.WriteLine(new string('-', 14 + 7 * cols + 9));
            Console.Write($"{"Разом",-14}");
            double sumOfColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colTotals[j],7:F0}");
                sumOfColTotals += colTotals[j];
            }
            Console.WriteLine($"{grandTotal,9:F0}");

            Console.WriteLine();
            Console.WriteLine($"Сума підсумків рядків:   {grandTotal:F0}");
            Console.WriteLine($"Сума підсумків стовпців: {sumOfColTotals:F0}");
            if (Math.Abs(grandTotal - sumOfColTotals) < 1e-6)
            {
                Console.WriteLine("Перевірка пройшла: суми збігаються.");
            }
            else
            {
                Console.WriteLine("ПОМИЛКА: суми не збігаються!");
            }
        }
        //Обрізає задовге значення з «…» і доповнює закоротке пробілами до width.
        static string Fit(string value, int width)
        {
            if (value.Length <= width)
            {
                return value.PadRight(width);   // перевірка ДО Substring
            }
            return value.Substring(0, width - 1) + "…";
        }

       
      
        static void PrintTableHeader(bool showMatch = false)
        {
            string line = $"{"№",4}{"Фільм",-26}{"Зал",-14}{"Дата й час",18}{"Ціна",9}{"Продано",9}{"Місць",7}";
            if (showMatch)
            {
                line += "  Збіг у";
            }
            Console.WriteLine(line);
            Console.WriteLine(new string('-', showMatch ? 99 : 87));
        }
        static void PrintSessionRow(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                            double[] prices, int[] sold, int[] totals, int i,
                            int[] catIds, string[] catNames, int catCount, string match = null)
        {
            string hall = CategoryName(catIds, catNames, catCount, hallIds[i]);
            string when = dates[i].ToString("dd.MM.yyyy HH:mm");
            string line = $"{ids[i],4}{Fit(titles[i], 25),-26}{Fit(hall, 13),-14}{when,18}{prices[i],9:F2}{sold[i],9}{totals[i],7}";
            if (match != null)
            {
                line += "  " + match;
            }
            Console.WriteLine(line);
        }

        // Виводить таблицю.Перебираємо до count, а не до Length.
        static void ShowAllSessions(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                                    double[] prices, int[] sold, int[] totals, int count,int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintSessionRow(ids, titles, hallIds, dates, prices, sold, totals, i, catIds, catNames, catCount);
            }
            Console.WriteLine($"\nЗаписів: {count}.");
        }
        
        // Один порівнювач для обох режимів: будь-де або з початку. Регістр не важливий.
        static bool TextMatches(string value, string query, bool fromStart)
        {
            if (fromStart)
            {
                return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }
            return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Пошук одного запиту в усіх текстових полях сеансу (назва фільму, назва залу).
        static void FindByText(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                               double[] prices, int[] sold, int[] totals, int count,
                               int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }
            string query = ReadText("Що шукати (фільм або зал): ");
            int mode = ReadInt("Режим: 1 - будь-де в тексті, 2 - тільки з початку: ", 1, 2);
            bool fromStart = mode == 2;
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string hall = CategoryName(catIds, catNames, catCount, hallIds[i]);
                bool hallKnown = CategoryIndex(catIds, catCount, hallIds[i]) >= 0;
                bool inTitle = TextMatches(titles[i], query, fromStart);
                bool inHall = hallKnown && TextMatches(hall, query, fromStart);
                if (inTitle || inHall)
                {
                    string matchIn = inTitle && inHall ? "назва, зал" : (inTitle ? "назва" : "зал");
                    if (found == 0)
                    {
                        PrintTableHeader(true);
                    }
                    PrintSessionRow(ids, titles, hallIds, dates, prices, sold, totals, i,
                                    catIds, catNames, catCount, matchIn);
                    found++;
                }
            }
            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"\nЗнайдено записів: {found}.");
            }
        }

        // Пошук за діапазоном ціни від і до
        static void FindByPrice(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                                double[] prices, int[] sold, int[] totals, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }
            double from = ReadDouble("Ціна від (1-1000): ", 1, 1000);
            double to = ReadDouble("Ціна до: ", from, 1000);   //нижня межа мінімум = from. from <= to
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintSessionRow(ids, titles, hallIds, dates, prices, sold, totals, i, catIds, catNames, catCount);
                    found++;
                }
            }
            if (found == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"\nЗнайдено: {found}.");
            }
        }
        //6 готових записів без запитань
        static void FillTestData(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                                 double[] prices, int[] sold, int[] totals,
                                                                 int capacity, ref int count, ref int nextId, string role)
        {
            if (!RequireAdmin(role))
            {
                return;
            }
            if (count + 6 > capacity)
            {
                Console.WriteLine("Недостатньо місця для тестових даних.");
                return;
            }
            AddRecord(ids, titles, hallIds, dates, prices, sold, totals, capacity, ref count, ref nextId,
                      "Інтерстеллар", 1, new DateTime(2026, 9, 14, 10, 0, 0), 120, 45, 80);
            AddRecord(ids, titles, hallIds, dates, prices, sold, totals, capacity, ref count, ref nextId,
                      "Тіні забутих предків", 2, new DateTime(2026, 10, 5, 12, 30, 0), 100, 60, 100);
            AddRecord(ids, titles, hallIds, dates, prices, sold, totals, capacity, ref count, ref nextId,
                      "Аватар", 3, new DateTime(2026, 10, 19, 15, 0, 0), 150, 120, 120);
            AddRecord(ids, titles, hallIds, dates, prices, sold, totals, capacity, ref count, ref nextId,
                      "Захар Беркут", 1, new DateTime(2026, 11, 28, 18, 0, 0), 140, 30, 80);
            AddRecord(ids, titles, hallIds, dates, prices, sold, totals, capacity, ref count, ref nextId,
                      "Інтерстеллар", 2, new DateTime(2026, 11, 28, 20, 15, 0), 160, 95, 100);
            AddRecord(ids, titles, hallIds, dates, prices, sold, totals, capacity, ref count, ref nextId,
                      "Аватар", 3, new DateTime(2026, 12, 12, 22, 30, 0), 150, 70, 120);
            Console.WriteLine($"Додано 6 сеансів. Записів: {count}.");
        }
        //питає доки не отримає число в межах min max
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                if (text == null) text = "";
                text = text.Trim().Replace(',', '.');   //щоб приймало і кому і крапку

                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        //те саме для цілих чисел
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();

                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }
        //Лінійний пошук повертає індекс або -1 якщо номера немає
        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;   //знайшли виходимо одразу
                }
            }
            return -1;
        }
        //місце де пишуться масиви довідника.false якщо довідник заповнений.
        static bool AddCategoryRecord(int[] catIds, string[] catNames, bool[] catActive,
                                      int catCapacity, ref int catCount, ref int nextCatId, string name)
        {
            if (catCount == catCapacity)
            {
                return false;
            }
            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;   // новий зал одразу активний
            catCount++;
            nextCatId++;
            return true;
        }
        //Додавання залу:назва унікальна,порівнюємо без урахування регістру
        static void AddCategory(int[] catIds, string[] catNames, bool[] catActive,
                                                                int catCapacity, ref int catCount, ref int nextCatId, string role)
        {
            if (!RequireAdmin(role))
            {
                return;
            }
            if (catCount == catCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }
            string name = ReadName("Назва залу (до 12 символів): ", 12);
            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий зал уже є.");
                    return;
                }
            }
            AddCategoryRecord(catIds, catNames, catActive, catCapacity, ref catCount, ref nextCatId, name);
            Console.WriteLine($"Додано зал №{catIds[catCount - 1]}: {name}.");   //catCount уже збільшено
        }

        // Позиція залу в довіднику за кодом або -1
        static int CategoryIndex(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        //Код у назву. Невідомий код не валить програму.
        static string CategoryName(int[] catIds, string[] catNames, int catCount, int id)
        {
            int index = CategoryIndex(catIds, catCount, id);
            if (index == -1)
            {
                return "(невідома)";
            }
            return catNames[index];
        }

        //Усі зали з позначкою активності
        static void ShowCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }
            Console.WriteLine($"{"Код",4}  {"Назва",-14}{"Стан",-10}");
            Console.WriteLine(new string('-', 30));
            for (int i = 0; i < catCount; i++)
            {
                string state = catActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{catIds[i],4}  {catNames[i],-14}{state,-10}");
            }
        }

        //Вимикаємо а не видаляємо.старі записи не втратять назву залу
        static void DisableCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount, string role)
        {
            if (!RequireAdmin(role))
            {
                return;
            }
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }
            ShowCategories(catIds, catNames, catActive, catCount);
            int id = ReadInt("Код залу для вимкнення: ", 1, int.MaxValue);
            int index = CategoryIndex(catIds, catCount, id);
            if (index == -1)
            {
                Console.WriteLine($"Залу №{id} немає.");
                return;
            }
            if (!catActive[index])
            {
                Console.WriteLine("Зал уже вимкнено.");
                return;
            }
            catActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Зал «{catNames[index]}» вимкнено.");
        }
        //Показує активні зали, повертає їх кількість
        static int ShowActiveHalls(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            int active = 0;
            Console.WriteLine("Доступні зали:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  {catIds[i]} - {catNames[i]}");
                    active++;
                }
            }
            return active;
        }

        //Вибір залу зі списку Повертає код або -1, якщо активних залів немає.
        static int ChooseHall(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            int active = ShowActiveHalls(catIds, catNames, catActive, catCount);
            if (active == 0)
            {
                Console.WriteLine("Немає активних залів. Спершу додайте зал (пункт 12).");
                return -1;
            }
            while (true)
            {
                int id = ReadInt("Код залу: ", 1, int.MaxValue);
                int index = CategoryIndex(catIds, catCount, id);
                if (index == -1)
                {
                    Console.WriteLine("Такого залу немає.");
                    continue;
                }
                if (!catActive[index])
                {
                    Console.WriteLine("Цей зал вимкнено.");
                    continue;
                }
                return id;
            }
        }

        //Тестові зали. лише якщо довідник порожній
        static void FillTestHalls(int[] catIds, string[] catNames, bool[] catActive,
                                                                    int catCapacity, ref int catCount, ref int nextCatId, string role)
        {
            if (!IsAdmin(role))
            {
                return;
            }
            if (catCount > 0)
            {
                return;
            }
            AddCategoryRecord(catIds, catNames, catActive, catCapacity, ref catCount, ref nextCatId, "Малий зал");
            AddCategoryRecord(catIds, catNames, catActive, catCapacity, ref catCount, ref nextCatId, "Великий зал");
            AddCategoryRecord(catIds, catNames, catActive, catCapacity, ref catCount, ref nextCatId, "IMAX");
            AddCategoryRecord(catIds, catNames, catActive, catCapacity, ref catCount, ref nextCatId, "VIP");
        }

        //Видалення зсуваємо всі паралельні масиви вліво й зменшуємо count
        static void DeleteSession(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                                                                    double[] prices, int[] sold, int[] totals, ref int count, string role)
        {
            if (!RequireAdmin(role))
            {
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }
            int id = ReadInt("Номер сеансу: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Сеансу №{id} немає.");
                return;
            }
            Console.Write($"Видалити сеанс №{id} ({titles[index]})? (так/ні): ");
            string answer = Console.ReadLine();
            if (answer == null || answer.Trim().ToLower() != "так")
            {
                Console.WriteLine("Скасовано.");
                return;
            }
            for (int i = index; i < count - 1; i++)   //до count - 1 
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                hallIds[i] = hallIds[i + 1];
                dates[i] = dates[i + 1];
                prices[i] = prices[i + 1];
                sold[i] = sold[i + 1];
                totals[i] = totals[i + 1];
            }
            count--;
            hasUnsavedChanges = true;
            Console.WriteLine($"Сеанс №{id} видалено. Лишилося записів: {count}.");
        }

        //Зміна запису.показує поточні значення.порожній Enter лишає поле як було
        static void ChangeSession(int[] ids, string[] titles, int[] hallIds, DateTime[] dates,
                                                                    double[] prices, int[] sold, int[] totals, int count, int[] catIds, string[] catNames, bool[] catActive, int catCount, string role)
        {
            if (!RequireAdmin(role))
            {
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }
            int id = ReadInt("Номер сеансу: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Сеансу №{id} немає.");
                return;
            }
            Console.WriteLine("Порожній Enter лишає поле без змін. Номер не редагується.");
            string title = ReadNameKeep("Назва фільму", titles[index], 60);
            ShowActiveHalls(catIds, catNames, catActive, catCount);
            int hallId;
            while (true)
            {
                hallId = ReadIntKeep($"Код залу (зараз {CategoryName(catIds, catNames, catCount, hallIds[index])})",
                                     1, int.MaxValue, hallIds[index]);
                int hallIndex = CategoryIndex(catIds, catCount, hallId);
                if (hallIndex == -1)
                {
                    Console.WriteLine("Такого залу немає.");
                    continue;
                }
                if (!catActive[hallIndex] && hallId != hallIds[index])
                {
                    Console.WriteLine("Цей зал вимкнено.");
                    continue;
                }
                break;
            }
            DateTime date = ReadDateKeep("Дата й час (дд.мм.рррр гг:хх)", dates[index]);
            double price = ReadDoubleKeep("Ціна квитка грн (1-1000)", 1, 1000, prices[index]);
            int totalSeats = ReadIntKeep("Усього місць (1–500)", 1, 500, totals[index]);
            int currentSold = Math.Min(sold[index], totalSeats);   //продано не може бути більше за місць
            int soldSeats = ReadIntKeep($"Продано місць (0–{totalSeats})", 0, totalSeats, currentSold);

            // усе зібрано й перевірено тепер пишемо в масиви
            titles[index] = title;
            hallIds[index] = hallId;
            dates[index] = date;
            prices[index] = price;
            totals[index] = totalSeats;
            sold[index] = soldSeats;
            hasUnsavedChanges = true;
            Console.WriteLine($"Сеанс №{id} змінено.");
        }

        //Помічники. порожній рядок повертає поточне значення
        static string ReadNameKeep(string prompt, string current, int maxLength)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string value = Normalize(Console.ReadLine());
                if (value == "")
                {
                    return current;   // порожній Enter лишає як було
                }
                string error = CheckName(value, maxLength);
                if (error == null)
                {
                    return value;
                }
                Console.WriteLine(error);
            }
        }

        static int ReadIntKeep(string prompt, int min, int max, int current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string text = Console.ReadLine();
                if (text == null) text = "";
                text = text.Trim();
                if (text == "")
                {
                    return current;
                }
                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static double ReadDoubleKeep(string prompt, double min, double max, double current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current:F2}]: ");
                string text = Console.ReadLine();
                if (text == null) text = "";
                text = text.Trim().Replace(',', '.');
                if (text == "")
                {
                    return current;
                }
                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static DateTime ReadDateKeep(string prompt, DateTime current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current:dd.MM.yyyy HH:mm}]: ");
                string text = Console.ReadLine();
                if (text == null) text = "";
                text = text.Trim();
                if (text == "")
                {
                    return current;
                }
                if (DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime value))
                {
                    return value;
                }
                Console.WriteLine("Помилка: формат дд.мм.рррр гг:хх, наприклад 28.11.2026 18:30.");
            }
        }
        //Усі підсумки за один прохід.Порожнє сховище усе по нулях без ділення на нуль.
        static void CalculateSummary(int[] ids, double[] prices, int[] sold, int[] totals, int count,
                                     out double revenue, out double occupancy,
                                     out double maxPrice, out int maxId,
                                     out double minPrice, out int minId,
                                     out double avgPrice)
        {
            revenue = 0;
            occupancy = 0;
            maxPrice = 0;
            maxId = 0;
            minPrice = 0;
            minId = 0;
            avgPrice = 0;
            if (count <= 0)
            {
                return;   //порожній набір обробляєм до звернення до prices[0]
            }
            maxPrice = prices[0];   //початкове значення перший елемент 
            maxId = ids[0];
            minPrice = prices[0];
            minId = ids[0];
            double priceSum = 0;
            int soldSum = 0;
            int totalSum = 0;
            for (int i = 0; i < count; i++)
            {
                revenue += CalculateRevenue(prices[i], sold[i]);
                priceSum += prices[i];
                soldSum += sold[i];
                totalSum += totals[i];
                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxId = ids[i];
                }
                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minId = ids[i];
                }
            }
            occupancy = CalculateOccupancy(soldSum, totalSum);
            avgPrice = priceSum / count;   //count > 0
        }


        //Таблиця виручки рядки,зали,стовпці,сеанси.
        //Справа й знизу підсумки.
        static void ShowRevenueTable(int rows, int cols)
        {
            
            

            int ticketPrice = 120;               //ціна квитка в грн
            int[] colSums = new int[cols];       //підсумки стовпців
            int grandTotal = 0;                  // загальний підсумок

            Console.WriteLine();
            Console.WriteLine("Можлива виручка за день, грн (усі місця продано, квиток 120 грн)");
            Console.WriteLine("Рядки — зали, стовпці — кількість сеансів на день");
            Console.WriteLine();

            //Шапка друкується до зовнішнього циклу
            Console.Write($"{"Зал",8}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{col,9}");
            }
            Console.WriteLine($"{"Разом",11}");
            Console.WriteLine(new string('-', 8 + 9 * cols + 11));

            for (int row = 1; row <= rows; row++)
            {
                int seats = 60 + 20 * row;   //місткість залу залежить від його номера
                int rowSum = 0;              //підсумок рядка обнуляється для кожного залу

                Console.Write($"{row,8}");
                for (int col = 1; col <= cols; col++)
                {
                    int value = seats * ticketPrice * col;
                    rowSum += value;
                    colSums[col - 1] += value;
                    Console.Write($"{value,9}");
                }
                grandTotal += rowSum;
                //Новий рядок таблиці
                Console.WriteLine($"{rowSum,11}");
            }

            //Рядок підсумків під таблицею, вирівняний зі стовпцями
            Console.WriteLine(new string('-', 8 + 9 * cols + 11));
            Console.Write($"{"Разом",8}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colSums[col],9}");
            }
            Console.WriteLine($"{grandTotal,11}");
        }
    }
}


