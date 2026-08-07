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

}

void UpdateStudent()
{

}

void DeleteStudent()
{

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

        case "6":
            return;

        default:
            Console.WriteLine("Invalid Option");
            break;
    }
}