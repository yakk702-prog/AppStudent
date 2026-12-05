using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using AppStudent.Interface;

namespace AppStudent.Model
{
    public class student:IStudentId
    {
        [Key]
        public Guid Id { get; set; }
        [ForeignKey(nameof(Department))]
        public Guid DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string Name { get; set; }
        public string ClassRoom { get; set; }
        public string AcademicYear { get; set; }
        public double Grade { get; set; }
    }
}
