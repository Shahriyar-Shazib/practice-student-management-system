namespace Day02_StudentManagement.Models;

public class Student
{
    public Student(string name, int age, string department)
    {
        Id = Guid.NewGuid().GetHashCode();
        Name = name;
        Age = age;
        Department = department;
    }
    public int Id { get; set; } = Guid.NewGuid().GetHashCode();

    public string Name { get; set; } = "";

    public int Age { get; set; }

    public string Department { get; set; } = "";
}