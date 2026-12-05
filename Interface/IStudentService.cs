using System;
using System.Collections.Generic;
using System.Text;
using AppStudent.Model;
using Microsoft.EntityFrameworkCore;

namespace AppStudent.Interface
{
    public interface IStudentService 
    {
        List<student> GetStudents();
        double GetTotalGrades();
        List<student> GetStudentsByDepartment(Guid department);
        List<student> TopStudent();
        void AddStudent(student student);
        void UpdateStudent(student student);
        void DeleteStudent(Guid id);
        student GetStudentById(Guid id);
        Task<List<Department>> GetDepartmentsAsync();
        void AddDepartment(Department department);
        void DeleteDepartment(Guid id);
        void UpdateDepartment(Department department);
    }
}
