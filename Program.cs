// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// using Day02_StudentManagement.Models;
using Day02_StudentManagement.Services;
using Day02_StudentManagement.Interfaces;
void ShowWelcome()
{
    Console.WriteLine("Welcome");
    Console.WriteLine("Student Management System");
}
ShowWelcome();


// List<Student> students = new();
// StudentService studentService = new StudentService();
IStudentServices studentService = new StudentService();
void ShowMenu()
{  
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Search Student");
    Console.WriteLine("4. Update Student");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("6. Exit");
}


while (true)
{
    ShowMenu();

    Console.Write("Choose option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            studentService.AddStudent();
            break;

        case "2":
            studentService.ViewStudents();
            break;

        case "3":
            studentService.SearchStudent();
            break;

        case "4":
            studentService.UpdateStudent();
            break;

        case "5":
            studentService.DeleteStudent();
            break;

        case "6":
            return;

        default:
            Console.WriteLine("Invalid Option");
            break;
    }
}