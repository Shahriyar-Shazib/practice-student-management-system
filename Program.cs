
using Day02_StudentManagement.Services;
using Day02_StudentManagement.Interfaces;

IStudentServices studentService = new StudentService();

Application app = new Application(studentService);
app.Run();

