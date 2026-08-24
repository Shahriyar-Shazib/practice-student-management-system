namespace Day02_StudentManagement.Services;

using Day02_StudentManagement.Models;
using System.Text.Json;
using Day02_StudentManagement.Interfaces;

public class StudentService : IStudentServices
{
    private readonly List<Student> students;

    public StudentService()
    {
        string json = File.ReadAllText("Data/students.json");
        students = JsonSerializer.Deserialize<List<Student>>(json) ?? [];
    }

    public void AddStudent()
    {
        // Student student = new Student("", 0, "");
        Console.Write("Enter student name: ");
        string? name = Console.ReadLine() ?? "";
        Console.Write("Enter student age: ");
        int ageInput = int.TryParse(Console.ReadLine() ?? "0", out int age) ? age : 0;
        Console.Write("Enter student department: ");
        string? department = Console.ReadLine() ?? "";
        Student student = new Student(name, ageInput, department);
        // Console.WriteLine(student);
        students.Add(student);
        SaveStudents();
        // string json = JsonSerializer.Serialize(
        //     students,
        //     new JsonSerializerOptions
        //     {
        //         WriteIndented = true
        //     }
        // );
        // File.WriteAllText("Data/students.json", json);

    }

    public void ViewStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }
        else
        {
            foreach (Student student in students)
            {
                Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}, Department: {student.Department}");
            }
        }
    }

    public void SearchStudent()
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

    public void UpdateStudent()
    {
        Console.Write("Enter student Id to update: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        var student = students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            Console.Write("Enter new name (leave blank to keep current): ");
            string? newName = Console.ReadLine();
            // if (!string.IsNullOrWhiteSpace(newName))
            // {
            //     student.Name = newName;
            // }
            Console.Write("Enter new age (leave blank to keep current): ");
            string? newAgeInput = Console.ReadLine();
            // if (int.TryParse(newAgeInput, out int newAge))
            // {
            //     student.Age = newAge;
            // }
            Console.Write("Enter new department (leave blank to keep current): ");
            string? newDepartment = Console.ReadLine();
            // if (!string.IsNullOrWhiteSpace(newDepartment))
            // {
            //     student.Department = newDepartment;
            // }

            student.UpdateDetails(
                string.IsNullOrWhiteSpace(newName) ? student.Name : newName,
                int.TryParse(newAgeInput, out int newAge) ? newAge : student.Age,
                string.IsNullOrWhiteSpace(newDepartment) ? student.Department : newDepartment
            );
            SaveStudents();
            // string json = JsonSerializer.Serialize(
            //     students,
            //     new JsonSerializerOptions
            //     {
            //         WriteIndented = true
            //     }
            // );
            // File.WriteAllText("Data/students.json", json);
            Console.WriteLine("Student updated.");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }

    public void DeleteStudent()
    {
        Console.Write("Enter student Id to delete: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        var student = students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            students.Remove(student);

            SaveStudents();
            // string json = JsonSerializer.Serialize(
            //     students,
            //     new JsonSerializerOptions
            //     {
            //         WriteIndented = true
            //     }
            // );
            // File.WriteAllText("Data/students.json", json);
            Console.WriteLine("Student deleted.");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }
    private void SaveStudents()
    {
        string json = JsonSerializer.Serialize(
            students,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        );
        File.WriteAllText("Data/students.json", json);
    }
}
