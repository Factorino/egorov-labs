using DatabaseImplement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement
{
    public class Database : DbContext
    {
        private string _DSN = "Host=localhost;Port=5432;Database=COPLabWorkss;Username=postgres;Password=postgres.";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured == false)
            {
                optionsBuilder.UseNpgsql(_DSN);
            }
            base.OnConfiguring(optionsBuilder);
        }

        public virtual DbSet<Department> Departments { get; set; }

        public virtual DbSet<DepartmentType> DepartmentTypes { get; set; }
    }
}