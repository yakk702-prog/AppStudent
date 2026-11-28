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
            return _context.Students.AsNoTracking<student>().ToList();
        }

        public List<student> GetStudentsByDepartment(string department)
        {
            return _context.Students.Where(s => s.Department == department).OrderByDescending(s => s.Grade).ToList();
        }

        public double GetTotalGrades()
        {
            return _context.Students.Sum(s => s.Grade);
        }

        public List<student> TopStudent()
        {
            return _context.Students.OrderByDescending(s => s.Grade).Take(3).ToList();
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
    }
}
