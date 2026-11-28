using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AppStudent.Model
{
    public class student
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ClassRoom { get; set; }
        public string Department { get; set; }
        public string AcademicYear { get; set; }
        public double Grade { get; set; }
    }
}
