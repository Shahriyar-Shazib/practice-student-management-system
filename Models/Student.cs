namespace Day02_StudentManagement.Models;

public class Student
{
    public Student(string name, int age, string department)
    {
        Name = name;
        Age = age;
        Department = department;
    }
    public int Id { get; set; } = Guid.NewGuid().GetHashCode();

    public string Name { get; private set; } = "";

    public int Age { get; private set; }

    public string Department { get; private set; } = "";

    public void UpdateDetails(string name, int age, string department)
    {
        Name = name;
        Age = age;
        Department = department;
    }
    
}