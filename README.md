# Parcel Tracker

A C# console application that collects parcels from three delivery services and matches them with an online shop's orders. It practises asynchronous programming and LINQ to Objects. **The interface, data and code comments are in Ukrainian.**

With it you can:

- load data from all services in parallel or one by one, and compare the time taken
- view parcel counts by status and total weight for each service
- rank services by average delivery time of received parcels
- find parcels that have been in transit longer than a given number of days
- look up a customer's orders
- save the status of every order to a JSON file

| Delivery service | Method | Simulated delay | Parcels |
|---|---|---|---|
| `24 на 7` | `LoadCentralAsync` | 1.8 s | 8 |
| `Флеш-делівері` | `LoadFlashAsync` | 1.2 s | 7 |
| `Фастпарсел` | `LoadFastParcelAsync` | 1.5 s | 9 |

The services are simulated with `Task.Delay` and hard-coded data, so no network connection is needed to run the app. The shop has 11 orders. Two of them (`ORD-010` and `ORD-011`) have tracking numbers that no service knows. They are kept in the results with the status `статус невідомий` (status unknown).

## Installation

You need [Git](https://git-scm.com/) and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The project has no NuGet package dependencies.

```bash
git clone https://github.com/PavloShutz/ParcelTracker.git
cd ParcelTracker
dotnet build ParcelTracker.slnx
```

## Run Locally

From the repository root:

```bash
dotnet run --project ParcelTracker
```

Run the app in an interactive terminal, because the menu reads single key presses. The app sets console output to UTF-8. If Ukrainian text still looks wrong, use a terminal and font that support Cyrillic.

## Tech Stack

- **Language:** C#, with nullable reference types and implicit usings enabled
- **Platform:** .NET 10 (`net10.0`)
- **Application type:** console application
- **Libraries:** .NET base class library only (LINQ, `System.Text.Json`)
- **Solution format:** `.slnx`

```text
ParcelTracker/
├── ParcelTracker/
│   ├── ParcelTracker.csproj
│   └── Program.cs          # records, data sources, queries and console menu
├── ParcelTracker.slnx
└── README.md
```

## Usage/Examples

### Menu

Move with the Up and Down arrow keys and press Enter. The selected option is marked with `*`.

```text
	<<<< Меню >>>>
(*) Вийти
( ) Завантажити дані служб паралельно
( ) Завантажити дані служб послідовно
( ) Статистика за службами
( ) Середній час доставки отриманих посилок
( ) Затримані посилки
( ) Замовлення клієнта
( ) Зберегти звіт у JSON
```

| Option | Action |
|---|---|
| `Вийти` | Exit |
| `Завантажити дані служб паралельно` | Load all services in parallel |
| `Завантажити дані служб послідовно` | Load services one by one |
| `Статистика за службами` | Show statistics for each service |
| `Середній час доставки отриманих посилок` | Show average delivery time, fastest service first |
| `Затримані посилки` | Show delayed parcels |
| `Замовлення клієнта` | Show a customer's orders |
| `Зберегти звіт у JSON` | Save the JSON report |

Load the data first. The options after the two loading options need it.

The outputs below come from a run of the app. Timings and the decimal separator may differ on your system.

### Example: parallel and sequential loading

```text
Паралельне завантаження ...
Завантажено посилок: 24
Час: 1802 мс
```

```text
Послідовне завантаження ...
Завантажено посилок: 24
Час: 4499 мс
```

Parallel loading takes about as long as the slowest service. Sequential loading takes about the sum of all three delays.

### Example: delayed parcels

A parcel is listed if it is still in transit and has been for more than the number of days you enter. The number must be a positive integer.

```text
Затримка довше ніж (днів): 5
	TRK-300503 - Фастпарсел - Херсон - 10 дн.
	TRK-200105 - Флеш-делівері - Рівне - 8 дн.
	TRK-100238 - 24 на 7 - Харків - 7 дн.
	TRK-300508 - Фастпарсел - Чернівці - 6 дн.
	TRK-200103 - Флеш-делівері - Чернігів - 6 дн.
```

### Example: customer orders

Enter the customer's full name. Letter case is ignored.

```text
Клієнт: Ірина Шевченко
	ORD-003 - TRK-100236 - Отримано - Одеса
	ORD-010 - TRK-999001 - статус невідомий - місто невідоме
```

### JSON report

The report is saved as `parcels-report.json` in the current working directory, and the app prints its full path. An existing report is overwritten. Each order is one entry:

```json
{
  "OrderId": "ORD-010",
  "Customer": "Ірина Шевченко",
  "TrackingNumber": "TRK-999001",
  "Status": "статус невідомий",
  "City": null
}
```

### Known limitation

Only `IOException` is handled when saving the report. Other errors, such as `UnauthorizedAccessException` for a read-only file, stop the app.

## Authors

- Pavlo Shutz (Pavlo Shchutskyi): [github.com/PavloShutz](https://github.com/PavloShutz)
