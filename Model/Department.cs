using System;
using System.Collections.Generic;
using System.Text;
using AppStudent.Interface;

namespace AppStudent.Model
{
    public class Department:IStudentId
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
