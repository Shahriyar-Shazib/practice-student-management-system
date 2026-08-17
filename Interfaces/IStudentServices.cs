namespace Day02_StudentManagement.Interfaces;

using Day02_StudentManagement.Models;

public interface IStudentServices
{
    public void AddStudent();

    public void ViewStudents();

    public void SearchStudent();
    public void UpdateStudent();
    public void DeleteStudent();
    // public Student GetStudentById(int id);
}   