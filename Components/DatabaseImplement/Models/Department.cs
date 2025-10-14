using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
    public class Department : IDepartmentModel
    {
        public int Id { get; private set; }

        [Required]
        public string Name { get; private set; } = string.Empty;

        [Required]
        public string Purpose { get; private set; } = string.Empty;

        [Required]
        public string Type { get; private set; } = string.Empty;

        public DateTime? ReportDate { get; private set; }

        public static Department? Create(DepartmentBindingModel model)
        {
            if (model == null)
            {
                return null;
            }

            return new Department
            {
                Id = model.Id,
                Name = model.Name,
                Purpose = model.Purpose,
                Type = model.Type,
                ReportDate = model.ReportDate,
            };
        }

        public void Update(DepartmentBindingModel model)
        {
            if (model == null)
            {
                return;
            }

            Name = model.Name;
            Purpose = model.Purpose;
            Type = model.Type;
            ReportDate = model.ReportDate;
        }

        public DepartmentViewModel GetViewModel => new()
        {
            Id = Id,
            Name = Name,
            Purpose = Purpose,
            Type = Type,
            ReportDate = ReportDate.ToString(),
        };
    }
}
