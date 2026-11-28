using System;
using System.Collections.Generic;
using System.Text;
using AppStudent.Model;
namespace AppStudent.Interface
{
    public interface IStudentService 
    {
        List<student> GetStudents();
        double GetTotalGrades();
        List<student> GetStudentsByDepartment(string department);
        List<student> TopStudent();
        void AddStudent(student student);
        void UpdateStudent(student student);
        void DeleteStudent(Guid id);
        student GetStudentById(Guid id);
    }
}
