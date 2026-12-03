using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace ParcelTracker
{
    public static class Program
    {
        record Parcel(string TrackingNumber, string Carrier,
            string City, string Status, double WeightKg, int DaysInTransit);

        record Order(string OrderId, string Customer, string TrackingNumber);

        record OrderStatus(string OrderId, string Customer, string TrackingNumber,
            string Status, string? City);

        private const string CentralCarrier = "24 на 7";
        private const string FlashCarrier = "Флеш-делівері";
        private const string FastParcelCarrier = "Фастпарсел";
        private const string InTransit = "В дорозі";
        private const string AtBranch = "У відділенні";
        private const string Received = "Отримано";
        private const string UnknownStatus = "статус невідомий";
        private const string ReportPath = "parcels-report.json";

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        private static readonly List<Order> _orders =
        [
            new("ORD-001", "Олена Коваль",     "TRK-100234"),
            new("ORD-002", "Андрій Мельник",   "TRK-100235"),
            new("ORD-003", "Ірина Шевченко",   "TRK-100236"),
            new("ORD-004", "Олена Коваль",     "TRK-200101"),
            new("ORD-005", "Максим Бондар",    "TRK-200103"),
            new("ORD-006", "Андрій Мельник",   "TRK-200105"),
            new("ORD-007", "Софія Ткаченко",   "TRK-300501"),
            new("ORD-008", "Олена Коваль",     "TRK-300504"),
            new("ORD-009", "Максим Бондар",    "TRK-300507"),
            new("ORD-010", "Ірина Шевченко",   "TRK-999001"), // немає в жодній службі
            new("ORD-011", "Дмитро Поліщук",   "TRK-999002")  // немає в жодній службі
        ];

        private static List<Parcel> _parcels = [];

        static async Task<List<Parcel>> LoadCentralAsync()
        {
            await Task.Delay(1800);

            return
            [
                new("TRK-100234", CentralCarrier, "Київ",    InTransit, 2.4,  2),
                new("TRK-100235", CentralCarrier, "Львів",   AtBranch,  0.8,  4),
                new("TRK-100236", CentralCarrier, "Одеса",   Received,  12.5, 9),
                new("TRK-100237", CentralCarrier, "Вінниця", Received,  1.1,  3),
                new("TRK-100238", CentralCarrier, "Харків",  InTransit, 5.0,  7),
                new("TRK-100239", CentralCarrier, "Дніпро",  InTransit, 3.2,  5),
                new("TRK-100240", CentralCarrier, "Полтава", AtBranch,  0.4,  2),
                new("TRK-100241", CentralCarrier, "Луцьк",   Received,  7.6,  4)
            ];
        }

        static async Task<List<Parcel>> LoadFlashAsync()
        {
            await Task.Delay(1200);

            return
            [
                new("TRK-200101", FlashCarrier, "Київ",      Received,  0.5,  1),
                new("TRK-200102", FlashCarrier, "Житомир",   Received,  2.0,  2),
                new("TRK-200103", FlashCarrier, "Чернігів",  InTransit, 4.3,  6),
                new("TRK-200104", FlashCarrier, "Суми",      AtBranch,  1.7,  3),
                new("TRK-200105", FlashCarrier, "Рівне",     InTransit, 9.9,  8),
                new("TRK-200106", FlashCarrier, "Тернопіль", Received,  3.1,  3),
                new("TRK-200107", FlashCarrier, "Ужгород",   InTransit, 0.9,  1)
            ];
        }

        static async Task<List<Parcel>> LoadFastParcelAsync()
        {
            await Task.Delay(1500);

            return
            [
                new("TRK-300501", FastParcelCarrier, "Одеса",            AtBranch,  6.2,  5),
                new("TRK-300502", FastParcelCarrier, "Миколаїв",         Received,  1.5,  6),
                new("TRK-300503", FastParcelCarrier, "Херсон",           InTransit, 2.8,  10),
                new("TRK-300504", FastParcelCarrier, "Вінниця",          InTransit, 0.3,  4),
                new("TRK-300505", FastParcelCarrier, "Черкаси",          Received,  15.0, 8),
                new("TRK-300506", FastParcelCarrier, "Кропивницький",    AtBranch,  4.4,  7),
                new("TRK-300507", FastParcelCarrier, "Івано-Франківськ", Received,  2.2,  5),
                new("TRK-300508", FastParcelCarrier, "Чернівці",         InTransit, 8.1,  6),
                new("TRK-300509", FastParcelCarrier, "Запоріжжя",        InTransit, 1.0,  2)
            ];
        }

        public static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // щоб у Windows коректно зчитувалася кирилиця
            if (OperatingSystem.IsWindows())
                Console.InputEncoding = Encoding.Unicode;

            // Керування
            // * Вгору/Вниз
            // * Enter
            // обраний пункт позначено (*)

            string[] menuOptions =
            [
                "Вийти",
                "Завантажити дані служб паралельно",
                "Завантажити дані служб послідовно",
                "Статистика за службами",
                "Середній час доставки отриманих посилок",
                "Затримані посилки",
                "Замовлення клієнта",
                "Зберегти звіт у JSON"
            ];

            int menuItemIndex = 0;

            while (true)
            {
                menuItemIndex = SelectOption("Меню", menuOptions, menuItemIndex);

                if (menuItemIndex == 0)
                    break;

                await HandleMenuChoiceAsync(menuItemIndex);
                AwaitAnyKeyToProceed();
            }
        }

        private static int SelectOption(string title, string[] options, int index = 0)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"\n\t<<<< {title} >>>>");

                for (int i = 0; i < options.Length; i++)
                    Console.WriteLine($"({(i == index ? '*' : ' ')}) {options[i]}");

                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.UpArrow when index > 0:
                        index--;
                        break;
                    case ConsoleKey.DownArrow when index < options.Length - 1:
                        index++;
                        break;
                    case ConsoleKey.Enter:
                        Console.Clear();
                        return index;
                }
            }
        }

        private static void AwaitAnyKeyToProceed()
        {
            Console.Write("\nНатисніть будь-яку клавішу щоб продовжити ...");
            _ = Console.ReadKey(true);
        }

        private static async Task HandleMenuChoiceAsync(int index)
        {
            // пункти 3..7 потребують завантажених даних
            if (index >= 3 && _parcels.Count == 0)
            {
                Console.WriteLine("Спочатку завантажте дані служб доставки.");
                return;
            }

            switch (index)
            {
                case 1:
                    await HandleLoadParallelAsync();
                    break;
                case 2:
                    await HandleLoadSequentialAsync();
                    break;
                case 3:
                    HandleCarrierStatistics();
                    break;
                case 4:
                    HandleAverageDeliveryTime();
                    break;
                case 5:
                    HandleDelayedParcels();
                    break;
                case 6:
                    HandleCustomerOrders();
                    break;
                case 7:
                    await HandleSaveReportAsync();
                    break;
            }
        }

        private static async Task HandleLoadParallelAsync()
        {
            Console.WriteLine("Паралельне завантаження ...");
            var stopwatch = Stopwatch.StartNew();

            List<Parcel>[] results = await Task.WhenAll(
                LoadCentralAsync(), LoadFlashAsync(), LoadFastParcelAsync());

            stopwatch.Stop();
            _parcels = [.. results.SelectMany(list => list)];

            Console.WriteLine($"Завантажено посилок: {_parcels.Count}");
            Console.WriteLine($"Час: {stopwatch.ElapsedMilliseconds} мс");
        }

        private static async Task HandleLoadSequentialAsync()
        {
            Console.WriteLine("Послідовне завантаження ...");
            var stopwatch = Stopwatch.StartNew();

            List<Parcel> central = await LoadCentralAsync();
            List<Parcel> flash = await LoadFlashAsync();
            List<Parcel> fastParcel = await LoadFastParcelAsync();

            stopwatch.Stop();
            _parcels = [.. central, .. flash, .. fastParcel];

            Console.WriteLine($"Завантажено посилок: {_parcels.Count}");
            Console.WriteLine($"Час: {stopwatch.ElapsedMilliseconds} мс");
        }

        private static void HandleCarrierStatistics()
        {
            var statistics = _parcels
                .GroupBy(p => p.Carrier)
                .Select(g => new
                {
                    Carrier = g.Key,
                    InTransit = g.Count(p => p.Status == InTransit),
                    AtBranch = g.Count(p => p.Status == AtBranch),
                    Received = g.Count(p => p.Status == Received),
                    TotalWeight = g.Sum(p => p.WeightKg)
                });

            Console.WriteLine("Статистика за службами:");
            foreach (var s in statistics)
            {
                Console.WriteLine($"\n\t{s.Carrier}");
                Console.WriteLine($"\t\t{InTransit}: {s.InTransit}");
                Console.WriteLine($"\t\t{AtBranch}: {s.AtBranch}");
                Console.WriteLine($"\t\t{Received}: {s.Received}");
                Console.WriteLine($"\t\tЗагальна вага: {s.TotalWeight:F1} кг");
            }
        }

        private static void HandleAverageDeliveryTime()
        {
            var averages =
                from p in _parcels
                where p.Status == Received
                group p by p.Carrier into g
                let average = g.Average(p => p.DaysInTransit)
                orderby average
                select new { Carrier = g.Key, Days = average };

            Console.WriteLine("Середній час доставки (від найшвидшої служби):");
            foreach (var a in averages)
            {
                Console.WriteLine($"\t{a.Carrier} - {a.Days:F1} дн.");
            }
        }

        private static void HandleDelayedParcels()
        {
            int days = ReadPositiveInt("Затримка довше ніж (днів): ");

            var delayed = _parcels
                .Where(p => p.Status == InTransit && p.DaysInTransit > days)
                .OrderByDescending(p => p.DaysInTransit)
                .ThenBy(p => p.Carrier)
                .ToList();

            if (delayed.Count == 0)
            {
                Console.WriteLine("Затриманих посилок немає.");
                return;
            }

            foreach (Parcel p in delayed)
            {
                Console.WriteLine($"\t{p.TrackingNumber} - {p.Carrier} - {p.City} - {p.DaysInTransit} дн.");
            }
        }

        // GroupJoin зберігає замовлення, для яких посилку не знайдено
        private static IEnumerable<OrderStatus> GetOrderStatuses(IEnumerable<Order> orders)
            => orders.GroupJoin(
                _parcels,
                order => order.TrackingNumber,
                parcel => parcel.TrackingNumber,
                (order, found) =>
                {
                    Parcel? parcel = found.FirstOrDefault();
                    return new OrderStatus(order.OrderId, order.Customer, order.TrackingNumber,
                        parcel?.Status ?? UnknownStatus, parcel?.City);
                });

        private static void HandleCustomerOrders()
        {
            string customers = string.Join(", ", _orders.Select(o => o.Customer).Distinct());
            Console.WriteLine($"Клієнти: {customers}\n");

            string customer = ReadNonEmpty("Клієнт: ");

            var customerOrders = _orders
                .Where(o => o.Customer.Equals(customer, StringComparison.CurrentCultureIgnoreCase))
                .ToList();

            if (customerOrders.Count == 0)
            {
                Console.WriteLine("Замовлень не знайдено");
                return;
            }

            foreach (OrderStatus o in GetOrderStatuses(customerOrders))
            {
                Console.WriteLine($"\t{o.OrderId} - {o.TrackingNumber} - {o.Status} - {o.City ?? "місто невідоме"}");
            }
        }

        private static async Task HandleSaveReportAsync()
        {
            string json = JsonSerializer.Serialize(GetOrderStatuses(_orders), _jsonOptions);

            try
            {
                await File.WriteAllTextAsync(ReportPath, json);
                Console.WriteLine($"Звіт збережено: {Path.GetFullPath(ReportPath)}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти звіт: {ex.Message}");
            }
        }

        private static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Поле не може бути порожнім!");
            }
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Некоректне значення!");
            }
        }
    }
}