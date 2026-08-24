using Day02_StudentManagement.Interfaces;

public class Application
{
    private readonly IStudentServices _studentService;

    public Application(IStudentServices studentService)
    {
        _studentService = studentService;
    }

    // IStudentServices studentService = new StudentService();
    void ShowMenu()
    {  
        Console.WriteLine("1. Add Student");
        Console.WriteLine("2. View Students");
        Console.WriteLine("3. Search Student");
        Console.WriteLine("4. Update Student");
        Console.WriteLine("5. Delete Student");
        Console.WriteLine("6. Exit");
    }
    public void ShowWelcome()
    {
        Console.WriteLine("Welcome");
        Console.WriteLine("Student Management System");
    }
    

    public void Run()
    {
        ShowWelcome();  
        while (true)   
        {
            ShowMenu();

            Console.Write("Choose option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    _studentService.AddStudent();
                    break;

                case "2":
                    _studentService.ViewStudents();
                    break;

                case "3":
                    _studentService.SearchStudent();
                    break;

                case "4":
                    _studentService.UpdateStudent();
                    break;

                case "5":
                    _studentService.DeleteStudent();
                    break;

                case "6":
                    return;

                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }
        }
    }
    // while (true)   
    // {
    //     ShowMenu();

    //     Console.Write("Choose option: ");

    //     string? choice = Console.ReadLine();

    //     switch (choice)
    //     {
    //         case "1":
    //             studentService.AddStudent();
    //             break;

    //         case "2":
    //             studentService.ViewStudents();
    //             break;

    //         case "3":
    //             studentService.SearchStudent();
    //             break;

    //         case "4":
    //             studentService.UpdateStudent();
    //             break;

    //         case "5":
    //             studentService.DeleteStudent();
    //             break;

    //         case "6":
    //             return;

    //         default:
    //             Console.WriteLine("Invalid Option");
    //             break;
    //     }
    // }
}