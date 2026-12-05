using AppStudent.Interface;
using AppStudent.Model;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using AppStudent.Data;
using Radzen;

namespace AppStudent.Service
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }
        public void AddStudent(student student)
        {
            if (student == null){ return; }
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void DeleteStudent(Guid id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }

        public List<student> GetStudents()
        {
            return _context.Students.Include(s=>s.Department).AsNoTracking<student>().ToList();
        }

        public List<student> GetStudentsByDepartment(Guid department)
        {
            return _context.Students.Include(s => s.Department).AsNoTracking().Where(s => s.DepartmentId == department).OrderByDescending(s => s.Grade).ToList();
        }

        public double GetTotalGrades()
        {
            return _context.Students.Sum(s => s.Grade);
        }

        public List<student> TopStudent()
        {
            return _context.Students.Include(s => s.Department).AsNoTracking().OrderByDescending(s => s.Grade).Take(3).ToList();
        }

        public void UpdateStudent(student student)
        {
            if (student == null) { return; }
            _context.Students.Update(student);
            _context.SaveChanges();
        }
        public student GetStudentById(Guid id)
        {
            return _context.Students.FirstOrDefault(s => s.Id == id);
        }

        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _context.Departments.AsNoTracking().OrderByDescending(d => d.Name).ToListAsync();
        }

        public void AddDepartment(Department department)
        {
            if(department == null) { return; }
            _context.Departments.Add(department);
            _context.SaveChanges();
        }

        public void DeleteDepartment(Guid id)
        {
            var department = _context.Departments.FirstOrDefault(d => d.Id == id);
            if (department != null)
            {
                _context.Departments.Remove(department);
                _context.SaveChanges();
            }
        }

        public void UpdateDepartment(Department department)
        {
            if(department == null) { return; }
            var dpnm=_context.Departments.FirstOrDefault(d => d.Id == department.Id);
            if (dpnm != null)
            {
                dpnm.Name = department.Name;
                _context.SaveChanges();
            }
        }
    }
}
