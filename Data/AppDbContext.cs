using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using AppStudent.Model;
namespace AppStudent.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
