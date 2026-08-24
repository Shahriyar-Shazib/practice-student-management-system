namespace Day02_StudentManagement.Interfaces;

using Day02_StudentManagement.Models;

public interface IStudentServices
{
    void AddStudent();

    void ViewStudents();

    void SearchStudent();
    void UpdateStudent();
    void DeleteStudent();
    // public Student GetStudentById(int id);
}   