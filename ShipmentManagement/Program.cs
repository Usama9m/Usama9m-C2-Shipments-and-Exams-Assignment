using System;
using System.Data;
using System.Globalization;
using System.Text;

Console.Write("Shipment Reference:  ");
string reference = Console.ReadLine();

reference = reference.Trim().ToUpper();
bool isVaild = reference.Length == 7 &&
    reference.StartsWith("SH-") &&
    char.IsDigit(reference[3]) &&
    char.IsDigit(reference[4]) &&
    char.IsDigit(reference[5]) &&
    char.IsDigit(reference[6]);
if (!isVaild)
{
    Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
    return;
}

Console.Write(" Customer Name:  ");

string customerName = Console.ReadLine();

string[] name = customerName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);//no any empty word

foreach (var item in customerName)
{
    if (!(char.IsLetter(item) || item == ' '))
    {
        Console.WriteLine(" Invalid name. Use letters and spaces only");
        break;
    }
}

StringBuilder correctName = new StringBuilder();
foreach (var nameItem in name)
{
    if (correctName.Length > 0)
    {
        correctName.Append(" ");
    }


    correctName.Append(char.ToUpper(nameItem[0]));
    correctName.Append(nameItem.Substring(1).ToLower());
}
correctName.ToString();


Console.WriteLine("OriginCity: Berlin, Cairo or Dubai ");
string originCity = string.Empty;
string inputOrigin = Console.ReadLine().Trim().ToLowerInvariant();

if (inputOrigin == "berlin")
    originCity = "Berlin";
else if (inputOrigin == "cairo")
    originCity = "Cairo";
else if (inputOrigin == "dubai")
    originCity = "Dubai";
else
    Console.WriteLine("Unknown center");


Console.WriteLine("Destination: Berlin, Cairo or Dubai ");
string destinationCity = string.Empty;
string inputDestination = Console.ReadLine().Trim().ToLowerInvariant();
if (inputDestination == "berlin")
    destinationCity = "Berlin";
else if (inputDestination == "cairo")
    destinationCity = "Cairo";
else if (inputDestination == "dubai")
    destinationCity = "Dubai";
else
{
    Console.WriteLine("Unknown center");
    return;
}

if (originCity == destinationCity)
{
    Console.WriteLine(" Destination must be different from origin.");
    return;
}


Console.WriteLine("Category:  Express, Standard or Heavy Cargo.");
string category = string.Empty;
string inputCategory = Console.ReadLine().Trim().ToLowerInvariant();
if (inputCategory == "express")
    category = "Express";
else if (inputCategory == "standard")
    category = "Standard";
else if (inputCategory == "heavy cargo")
    category = "Heavy Cargo";
else
{
    Console.WriteLine(" Unknown category");
    return;
}



string originTimeZoneId = string.Empty;
if (originCity == "Berlin")
    originTimeZoneId = "Europe/Berlin";
else if (originCity == "Cairo")
    originTimeZoneId = "Africa/Cairo";
else if (originCity == "Dubai")
    originTimeZoneId = "Asia/Dubai";


TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(originTimeZoneId);



string destinationTimeZoneId = string.Empty;
if (destinationCity == "Berlin")
    destinationTimeZoneId = "Europe/Berlin";
else if (destinationCity == "Cairo")
    destinationTimeZoneId = "Africa/Cairo";
else if (destinationCity == "Dubai")
    destinationTimeZoneId = "Asia/Dubai";


TimeZoneInfo destinationTimeZone = TimeZoneInfo.FindSystemTimeZoneById(destinationTimeZoneId);



DateOnly resultDate;
TimeOnly resultTime;
DateTime registerLocalDateTime;
while (true)
{
    Console.WriteLine("Register Date yyyy-MM-dd");
    bool isVaildDate = DateOnly.TryParseExact(Console.ReadLine().Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out resultDate);
    Console.WriteLine("Register Time  HH:mm");
    bool isVaildTime = TimeOnly.TryParseExact(Console.ReadLine().Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out resultTime);
    if (!isVaildDate || !isVaildTime)
    {
        Console.WriteLine("Invalid date or time format.");
        continue;
    }


    registerLocalDateTime = resultDate.ToDateTime(resultTime, DateTimeKind.Unspecified);

    if (timeZone.IsInvalidTime(registerLocalDateTime))
    {
        Console.WriteLine("Time not Exist");
        continue;
    }
    if (timeZone.IsAmbiguousTime(registerLocalDateTime))
    {
        Console.WriteLine("The time happens twice");
        continue;
    }
    break;
}
TimeOnly openingTime;
TimeOnly cuttingTime;
if (originCity == "Berlin")
{
    openingTime = new TimeOnly(8, 0);
    cuttingTime = new TimeOnly(15, 0);
}
else if (originCity == "Cairo")
{
    openingTime = new TimeOnly(9, 0);
    cuttingTime = new TimeOnly(14, 0);
}
else
{
    openingTime = new TimeOnly(8, 0);
    cuttingTime = new TimeOnly(16, 0);
}

bool isWorkingDay;
if (originCity == "Berlin")
{
    isWorkingDay = resultDate.DayOfWeek != DayOfWeek.Sunday &&
        resultDate.DayOfWeek != DayOfWeek.Saturday;
}
else if (originCity == "Cairo")
{
    isWorkingDay = resultDate.DayOfWeek != DayOfWeek.Friday &&
        resultDate.DayOfWeek != DayOfWeek.Saturday;
}
else
{
    isWorkingDay = resultDate.DayOfWeek != DayOfWeek.Sunday;
}


DateOnly dispatchDate = default;
TimeOnly dispatchTime = default;

if (isWorkingDay && resultTime >= openingTime && resultTime <= cuttingTime)
{
    dispatchDate = resultDate;
    dispatchTime = resultTime;
}
else if (isWorkingDay && resultTime < openingTime)
{
    dispatchDate = resultDate;
    dispatchTime = openingTime;
}
else if (isWorkingDay && cuttingTime >= resultTime)
{
    dispatchDate = resultDate;
    while (
       (originCity == "Berlin" &&
        (dispatchDate.DayOfWeek == DayOfWeek.Saturday || dispatchDate.DayOfWeek != DayOfWeek.Sunday)) ||
            (originCity == "Cairo" &&
            (dispatchDate.DayOfWeek == DayOfWeek.Friday || dispatchDate.DayOfWeek == DayOfWeek.Saturday)) ||
            (originCity == "Dubai" &&
            (dispatchDate.DayOfWeek == DayOfWeek.Sunday)))
    {
        dispatchDate = dispatchDate.AddDays(1);
    }
    dispatchTime = openingTime;

}
DateTime dispatchLocalDateTime = dispatchDate.ToDateTime(dispatchTime, DateTimeKind.Unspecified);

DateTime dispatchUtcDateTime = TimeZoneInfo.ConvertTimeToUtc(dispatchLocalDateTime, timeZone);

DateTime dispatchDestinationLocalTime = TimeZoneInfo.ConvertTimeToUtc(dispatchUtcDateTime, destinationTimeZone);





//What is the last moment we can deliver?”
//WHAT YOU DO

//Start from the dispatch date in the destination’s local time. This day is not counted.
//Count the working days of the destination center: 1, 3 or 5, depending on the category.
//The deadline is the closing time of the destination center on the last counted day.




int deliveryWorkingDay;
if (category == "Express")
    deliveryWorkingDay = 1;
else if (category == "Standard")
    deliveryWorkingDay = 3;
else
    deliveryWorkingDay = 5;

TimeOnly destinationCloseingTime;
if (destinationCity == "Berlin")
    destinationCloseingTime = new TimeOnly(17, 0);
else if (destinationCity == "Cairo")
{
    destinationCloseingTime = new TimeOnly(16, 0);
}
else
    destinationCloseingTime = new TimeOnly(18, 0);

DateOnly deadLineDate = DateOnly.FromDateTime(dispatchDestinationLocalTime);
int remainingWorkingDay = deliveryWorkingDay;
while (remainingWorkingDay > 0)
{
    deadLineDate = deadLineDate.AddDays(1);
    bool isDestinationWorkingDay;
    if (destinationCity == "Berlin")
    {
        isDestinationWorkingDay =
            deadLineDate.DayOfWeek != DayOfWeek.Saturday &&
            deadLineDate.DayOfWeek != DayOfWeek.Sunday;
    }
    else if (destinationCity == "Cairo")
    {
        isDestinationWorkingDay =
            deadLineDate.DayOfWeek != DayOfWeek.Friday &&
            deadLineDate.DayOfWeek != DayOfWeek.Saturday;
    }
    else
    {
        isDestinationWorkingDay =
            deadLineDate.DayOfWeek != DayOfWeek.Sunday;
    }
    if (isDestinationWorkingDay)
    {

        remainingWorkingDay--;
    }
}

DateTime deadLineDestinationClosing = deadLineDate.ToDateTime(destinationCloseingTime);
DateTime deadLineUtcDateTime = TimeZoneInfo.ConvertTime(deadLineDestinationClosing, destinationTimeZone);

bool isDelivered;
string status = String.Empty;
DateTime deliveryDestinationDateTime = default;
DateTime deliveryDestinationUtcDateTime = default;

DateTime currentUtcDateTime = new DateTime(2026,12,24,15,0,0,DateTimeKind.Utc);
while (true)
{
    Console.WriteLine("DeLivered  [Y/N]");
    string inputDelivered = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";
    if (inputDelivered == "Y")
    {
        isDelivered = true; break;
    }
    if (inputDelivered == "N")
    {
        isDelivered = false; break;
    }
    Console.WriteLine("Invaild Input Enter (Y / N)");

}
if (isDelivered)
{
    Console.Write("Delivered Time (yyyy-MM-dd HH:mm)");
    string delivaredTimeinput = (Console.ReadLine() ?? "");
    while (true)
    {
        bool isValidDeliveredTime = DateTime.TryParseExact(delivaredTimeinput,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out deliveryDestinationDateTime);

        if (!isValidDeliveredTime)
        {
            Console.WriteLine("Invalid Date or Time");
            continue;
        }

        deliveryDestinationUtcDateTime = TimeZoneInfo.ConvertTimeToUtc(deliveryDestinationDateTime, destinationTimeZone);

        if (deliveryDestinationUtcDateTime < dispatchUtcDateTime||deliveryDestinationUtcDateTime>currentUtcDateTime)
        {
            Console.WriteLine("invaild DateTime");
            continue;
        }



        break;
    }

}
TimeSpan  tripTime = TimeSpan.Zero;
if (isDelivered)
{
    tripTime = deliveryDestinationUtcDateTime - dispatchUtcDateTime;
    status = deliveryDestinationUtcDateTime <= deadLineUtcDateTime ? "Delivered on Time" : "Delivere Late";

}
else if (currentUtcDateTime < dispatchUtcDateTime)
{
    status = "Scheduled";
}
else if (currentUtcDateTime > deadLineUtcDateTime)
{
    status = "Overdue";
}
else
    status = "In Transit";

Console.WriteLine("========================================");
Console.WriteLine("        SHIPMENT REPORT                 ");


Console.WriteLine($"Reference   {reference}");
       
Console.WriteLine($"Customer    {customerName }");
Console.WriteLine($"Route       {originCity} to {destinationCity}");

Console.WriteLine($"Category    {category}");

Console.WriteLine($"Registered    {registerLocalDateTime}");
Console.WriteLine($"Dispatch    {dispatchLocalDateTime}");
Console.WriteLine($"Dispatch UTC    {dispatchUtcDateTime}");
Console.WriteLine($"Destination Time     {dispatchDestinationLocalTime}");
Console.WriteLine($"Deadline     {deadLineDestinationClosing:yyyy-MM-dd HH:mm} {destinationCity}");
Console.WriteLine($"Delivered     {deliveryDestinationDateTime}");






if (isDelivered)
{
    Console.WriteLine($"Trip Time {tripTime.Days} Days, {tripTime.Hours} Hours , {tripTime.Minutes} Minutes");
}
Console.WriteLine($"Status {status}");



StringBuilder shipmentList = new StringBuilder();

int shipmentCount = 0;
int scheduledCount = 0;
int intransitCount = 0;
int overdueCount = 0;
int deliveredOnTimeCount = 0;
int deliveredLateTimeCount = 0;
int deliveredCount = 0;
TimeSpan totalTrip = TimeSpan.Zero;

shipmentCount++;
shipmentList.Append($"{shipmentCount}, {reference}, {customerName} , {originCity} to {destinationCity} | {status} ");
if (status == "Scheduled")
    scheduledCount++;
else if (status == "In Transit")
    intransitCount++;
else if (status == "Overdue") overdueCount++;
else if (status == "Delivered On Time") deliveredCount++;
else if (status == "Delivere Late") deliveredLateTimeCount++;

if (isDelivered)
{
    deliveredCount++;
    totalTrip += tripTime; 
}


string anotherProcess = string.Empty;

do
{
    Console.WriteLine("Process another shipment? (Y/N) ");
    anotherProcess = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
    if (anotherProcess != "Y" && anotherProcess != "N")
    {
        Console.WriteLine("InVaild answer , Enter Y or N");
    }
}
while (anotherProcess != "Y" && anotherProcess!="N");
if (anotherProcess == "N")
    return;


shipmentList.Insert(0, $"SHIPMENTS TODAY: {shipmentCount}");
Console.Write(shipmentList.ToString());

Console.WriteLine($"Scheduled             {scheduledCount}");
Console.WriteLine($"Scheduled             {scheduledCount}");
Console.WriteLine($"Overdue               {overdueCount}");
Console.WriteLine($"Delivered On Time     {deliveredOnTimeCount}");
Console.WriteLine($"Delivered Late        {deliveredLateTimeCount}");

if (deliveredCount == 0)
{
    Console.WriteLine("            N / A");
}
TimeSpan avarageTripTime = TimeSpan.FromTicks(totalTrip.Ticks/deliveredCount);
string days = avarageTripTime.Days == 1 ? "day" : "days";
string hours = avarageTripTime.Hours == 1 ? "hour" : "hours";
string minutes = avarageTripTime.Minutes == 1 ? "minute" : "minutes";

Console.WriteLine($"Avarage Trip Time          {avarageTripTime.Days} {days} , {avarageTripTime.Hours} {hours} ,  {avarageTripTime.Minutes} {minutes} ");

