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
    if (! (char.IsLetter(item) || item == ' '))
    {
        Console.WriteLine(" Invalid name. Use letters and spaces only");
        break;
    }
}

StringBuilder correctName = new StringBuilder();
foreach(var nameItem in name)
{
    if (correctName.Length> 0)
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

DateTime registerLocalDateTime;
while (true)
{
    Console.WriteLine("Register Date yyyy-MM-dd");
    bool isVaildDate = DateOnly.TryParseExact(Console.ReadLine().Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly resultDate);
    Console.WriteLine("Register Time  HH:mm");
    bool isVaildTime = TimeOnly.TryParseExact(Console.ReadLine().Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly resultTime);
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


