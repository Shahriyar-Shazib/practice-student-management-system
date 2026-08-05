// See https://aka.ms/new-console-template for more information
// Console.WriteLine("========================");
// Console.WriteLine("Welcome Shahriyar");
// Console.WriteLine("30 Days of .NET Challenge");
// Console.WriteLine("Day 1 Started 🚀");
// Console.WriteLine("========================");
class Person
{

    public string Name { get; set; }
    public int Age { get; set; }
    public string profession { get; set; }
    public string fevLanguage { get; set; }

    static void Main(string[] args)
    {
        var p1 = new Person();
        Console.WriteLine("===================================\n     PERSONAL INFORMATION\n===================================");
        Console.Write("Enter your name: "); 
        string userName = Console.ReadLine();
        Console.Write("Enter your age: "); 
        int userAge = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter your profession: "); 
        string userProfession = Console.ReadLine();
        Console.Write("Enter your favorite language: "); 
        string userFevLanguage = Console.ReadLine();
        p1.Name = userName;
        p1.Age = userAge;
        p1.profession = userProfession;
        p1.fevLanguage = userFevLanguage;
        Console.WriteLine("===================================\n          PROFILE\n===================================");
        Console.WriteLine($"Name: {p1.Name}");
        Console.WriteLine($"Age: {p1.Age}");
        Console.WriteLine($"Profession: {p1.profession}");
        Console.WriteLine($"Favorite Language: {p1.fevLanguage}");
        Console.WriteLine("Thank you for using my first .NET program ❤️");
    }
}

