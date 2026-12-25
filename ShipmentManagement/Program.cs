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