
Console.WriteLine("Is the lecture topic interesting?");
var q1 = Console.ReadLine().Trim();

Console.WriteLine("Does one of your friends join?");
var q2 = Console.ReadLine().Trim();

Console.WriteLine("Do you have problems with the assignment?");
var q3 = Console.ReadLine().Trim();

static bool FromString(string str) {
    return Convert.ToBoolean(Enum.Parse(typeof(BooleanAliases), str));
}

// sørger for summen basseres på BooleanAliases fra enum liste og convertes till int for at lægge tallene sammen
var sum = (int)Enum.Parse(typeof(BooleanAliases), q1) +
          (int)Enum.Parse(typeof(BooleanAliases), q2) +
          (int)Enum.Parse(typeof(BooleanAliases), q3);

if (sum >= 2)
{
 Console.WriteLine("go to class");   
}
else
{
    Console.WriteLine("stay home");
}
enum BooleanAliases
{
    Yes = 1,
    ja = 1,
    Ja = 1,
    Jaaa = 1,
    Cool = 1,
    Naw = 0,
    No = 0,
    Nej = 0,
    Nope = 0,
    Naj = 0,
    nej = 0,
}