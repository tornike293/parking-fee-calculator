// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. const მნიშვნელობები (უფასო წუთები, ფასდაკლებები, ლიმიტები, ღამის საფასური...)
const int FreeMinutes = 15;
const int MinutesPerHour = 60;
const int NightThresholdMinutes = 720;
const decimal NightServiceFee = 3.00m;
const decimal WeekendDiscountPercent = 50.00m;
const decimal RegularDiscountPercent = 10m;
const decimal ElectricDiscountPercent = 15m;
const decimal MaxDiscountPercent = 70m;
const decimal MaxDailyFee = 20.00m;
const string NotIntegerMessage = "All inputs must be integers.";
const string InvalidVehicleTypeMessage = "Vehicle type must be between 1 and 4.";
const string InvalidWeekdayMessage = "Weekday must be between 1 and 7.";
const string InvalidDurationMessage = "Parking duration must be between 1 and 1440 minutes.";
const string InvalidRegularMessage = "Regular customer value must be 1 or 0.";
const string InvalidElectricMessage = "Electric vehicle value must be 1 or 0.";


// 2. მონაცემების შეყვანა და შემოწმება int.TryParse()-ით
Console.Write("Vehicle Type (1-4): ");
if (!int.TryParse(Console.ReadLine(), out int vehicleType))
{
    Console.WriteLine(NotIntegerMessage);
    return;
}
if (vehicleType < 1 || vehicleType > 4)
{
    Console.WriteLine(InvalidVehicleTypeMessage);
    return;
}

Console.Write("Weekday (1-7): ");
if (!int.TryParse(Console.ReadLine(), out int weekday))
{
    Console.WriteLine(NotIntegerMessage);
    return;
}
if (weekday < 1 || weekday > 7)
{
    Console.WriteLine(InvalidWeekdayMessage);
    return;
}

Console.Write("Parking Duration (minutes): ");
if (!int.TryParse(Console.ReadLine(), out int parkingMinutes))
{
    Console.WriteLine(NotIntegerMessage);
    return;
}
if (parkingMinutes < 1 || parkingMinutes > 1440)
{
    Console.WriteLine(InvalidDurationMessage);
    return;
}

Console.Write("Regular Customer (1-Yes, 0-No): ");
if (!int.TryParse(Console.ReadLine(), out int regularCustomerInput))
{
    Console.WriteLine(NotIntegerMessage);
    return;
}
if (regularCustomerInput != 0 && regularCustomerInput != 1)
{
    Console.WriteLine(InvalidRegularMessage);
    return;
}

Console.Write("Electric Vehicle (1-Yes, 0-No): ");
if (!int.TryParse(Console.ReadLine(), out int electricVehicle))
{
    Console.WriteLine(NotIntegerMessage);
    return;
}
if (electricVehicle != 0 && electricVehicle != 1)
{
    Console.WriteLine(InvalidElectricMessage);
    return;
}


// 3. ტრანსპორტის სახელი და საათობრივი ტარიფი — switch expression
string vehicleName = vehicleType switch
{
    1 => "Car",
    2 => "Motorcycle",
    3 => "Bus",
    4 => "Truck",
    _ => "Unknown"
};

decimal hourlyRate = vehicleType switch
{
    1 => 2.00m,
    2 => 1.00m,
    3 => 5.00m,
    4 => 7.00m,
    _ => 0m
};


// 4. დაწყებული საათების დათვლა — %
int chargedHours = 0;
if (parkingMinutes > FreeMinutes)
{
    chargedHours = parkingMinutes / MinutesPerHour;
    if (parkingMinutes % MinutesPerHour != 0)
    {
        chargedHours++;
    }
}


// 5. ფასდაკლებები და დამატებითი პირობები — if / else, &&, ||, is
decimal basePrice = chargedHours * hourlyRate;
decimal nightFee = 0m;
decimal totalDiscountPercent = 0m;

if (parkingMinutes > NightThresholdMinutes)
{
    nightFee = NightServiceFee;
}

bool isWeekend = weekday is 6 or 7;
bool isRegularCustomer = regularCustomerInput is 1;
bool isElectric = electricVehicle is 1;
bool isHeavyVehicle = vehicleType is 3 or 4;

if (isWeekend)
{
    totalDiscountPercent += WeekendDiscountPercent;
}

if (isRegularCustomer)
{
    totalDiscountPercent += RegularDiscountPercent;
}

if (isElectric && !isHeavyVehicle)
{
    totalDiscountPercent += ElectricDiscountPercent;
}

if (totalDiscountPercent > MaxDiscountPercent)
{
    totalDiscountPercent = MaxDiscountPercent;
}

decimal totalPriceBeforeDiscount = basePrice + nightFee;
decimal finalPrice = totalPriceBeforeDiscount * (100m - totalDiscountPercent) / 100m;

if (finalPrice > MaxDailyFee)
{
    finalPrice = MaxDailyFee;
}

string dayType = isWeekend ? "Weekend" : "Weekday";

// 6. შედეგის დაბეჭდვა — String Interpolation
Console.WriteLine();
Console.WriteLine($"Vehicle: {vehicleName}");
Console.WriteLine($"Day Type: {dayType}");
Console.WriteLine($"Charged Hours: {chargedHours}");
Console.WriteLine();
Console.WriteLine($"Base Price: {basePrice:F2} ₾");
Console.WriteLine($"Night Service Fee: {nightFee:F2} ₾");
Console.WriteLine($"Total Discount: {totalDiscountPercent:0.##}%");
Console.WriteLine();
Console.WriteLine($"Final Price: {finalPrice:F2} ₾");


