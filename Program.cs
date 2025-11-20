using System;

Console.WriteLine("----- TASK 1: Class, Object & Fields -----");

// TASK 1 (no input needed)
Student s1 = new Student();
s1.name = "Ram";
s1.age = 20;
s1.faculty = "BIT";

Student s2 = new Student();
s2.name = "Shyam";
s2.age = 21;
s2.faculty = "BHM";

Console.WriteLine($"{s1.name}, {s1.age}, {s1.faculty}");
Console.WriteLine($"{s2.name}, {s2.age}, {s2.faculty}");
Console.WriteLine("Static field (College): " + Student.collegeName);


Console.WriteLine("\n----- TASK 2: Methods & Return Types -----");

// TASK 2 (no input needed)
Calculator cal = new Calculator();
cal.PrintWelcome();

Console.WriteLine("Add(5,10) = " + cal.Add(5, 10));
Console.WriteLine("Multiply(4) = " + cal.Multiply(4));
Console.WriteLine("Multiply(4,3) = " + cal.Multiply(4, 3));


Console.WriteLine("\n----- TASK 3: ref, out, params -----");

ParameterDemo p = new ParameterDemo();

// ref
int num = 5;
p.Increase(ref num);
Console.WriteLine("Increase(ref num): " + num);

// out
p.GetFullName(out string fullname);
Console.WriteLine("GetFullName(out): " + fullname);

// params
int sum = p.SumAll(1, 2, 3, 4, 5);
Console.WriteLine("SumAll = " + sum);


Console.WriteLine("\n----- TASK 4: Constructors -----");

// Default constructor
Player p1 = new Player();

// Parameterized
Player p2 = new Player("Hero", 10, 100);
Console.WriteLine($"{p2.playerName}, {p2.level}, {p2.health}");


Console.WriteLine("\n----- TASK 5: Enum & Record -----");

Console.Write("Enter a day: ");
string day = Console.ReadLine().ToLower();

string[] validDays = { "sunday", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday" };

// Repeat until user enters a valid day
while (!validDays.Contains(day))
{
    Console.Write("Invalid day. Please enter a valid day: ");
    day = Console.ReadLine().ToLower();
}

// Now check weekend/weekday
if (day == "friday" || day == "saturday")
    Console.WriteLine("It is: Weekend");
else
    Console.WriteLine("It is: Weekday");



// Record example
Book b1 = new Book("C# Basics", "John", 500);
Book b2 = b1 with { title = "Advanced C#", price = 700 };

Console.WriteLine("Original Book: " + b1);

var (title, author, price) = b2;
Console.WriteLine($"Updated Book → {title}, {author}, {price}");


Console.WriteLine("\n----- TASK 6: Debugging / Percentage Fix -----");

Console.Write("Enter marks: ");
int.TryParse(Console.ReadLine(), out int marks);

Console.Write("Enter total: ");
int.TryParse(Console.ReadLine(), out int total);

// FIX: convert to double
double percentage = (double)marks / total * 100;

Console.WriteLine("Percentage = " + percentage);

Console.WriteLine("\nPress ENTER to exit...");
Console.ReadLine();


// DEBUGGING OBSERVATION:
// The percentage was incorrect because marks and total were integers.
// Integer division removes decimal values (e.g., 8/20 becomes 0).
// After converting marks to double using (double)marks, the division became floating-point,
// which preserves decimals and calculates the correct percentage.