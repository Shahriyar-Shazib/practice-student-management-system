// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using Day02_StudentManagement.Models;

void ShowWelcome()
{
    Console.WriteLine("Welcome");
    Console.WriteLine("Student Management System");
}
ShowWelcome();
void SayHello(string name)
{
    Console.WriteLine($"Hello {name}");
}

List<Student> students = new();

void ShowMenu()
{
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Search Student");
    Console.WriteLine("4. Update Student");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("6. Exit");
}

void AddStudent()
{
    Student student = new Student();
    Console.Write("Enter student name: ");
    student.Name = Console.ReadLine() ?? "";
    Console.Write("Enter student age: ");
    student.Age = int.Parse(Console.ReadLine() ?? "0");
    Console.Write("Enter student department: ");
    student.Department = Console.ReadLine() ?? "";
    student.Id = students.Count > 0 ? students.Max(s => s.Id) + 1 : 1;
    students.Add(student);
}

void ViewStudents()
{
    foreach (Student student in students)
    {
        Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}, Department: {student.Department}");
    }
}

void SearchStudent()
{
    Console.Write("Enter student name to search: ");
    string? searchTerm = Console.ReadLine();
    var foundStudents = students.Where(s => s.Name.Contains(searchTerm ?? "")).ToList();
    if (foundStudents.Any())
    {
        foreach (Student student in foundStudents)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}, Department: {student.Department}");
        }
    }
    else
    {
        Console.WriteLine("Student not found.");
    }
}

void UpdateStudent()
{
    Console.Write("Enter student Id to update: ");
    int id = int.Parse(Console.ReadLine() ?? "0");
    var student = students.FirstOrDefault(s => s.Id == id);
    if (student != null)
    {
        Console.Write("Enter new name (leave blank to keep current): ");
        string? newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName))
        {
            student.Name = newName;
        }
    }
    else
    {
        Console.WriteLine("Student not found.");
    }
}

void DeleteStudent()
{
    Console.Write("Enter student Id to delete: ");
    int id = int.Parse(Console.ReadLine() ?? "0");
    var student = students.FirstOrDefault(s => s.Id == id);
    if (student != null)
    {
        students.Remove(student);
        Console.WriteLine("Student deleted.");
    }
    else
    {
        Console.WriteLine("Student not found.");
    }
}

while (true)
{
    ShowMenu();

    Console.Write("Choose option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddStudent();
            break;

        case "2":
            ViewStudents();
            break;

        case "3":
            SearchStudent();
            break;

        case "4":
            UpdateStudent();
            break;

        case "5":
            DeleteStudent();
            break;

        case "6":
            return;

        default:
            Console.WriteLine("Invalid Option");
            break;
    }
}