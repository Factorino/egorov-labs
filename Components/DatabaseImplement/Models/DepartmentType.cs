using Contracts.BindingModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Models
{
    public class DepartmentType
    {
        public int Id { get; private set; }

        [Required]
        public string Name { get; private set; } = string.Empty;

        public static DepartmentType? Create(DepartmentTypeBindingModel model)
        {
            if (model == null)
            {
                return null;
            }

            return new DepartmentType
            {
                Id = model.Id,
                Name = model.Name,
            };
        }

        public static DepartmentType? Create(DepartmentTypeViewModel model)
        {
            if (model == null)
            {
                return null;
            }

            return new DepartmentType
            {
                Id = model.Id,
                Name = model.Name,
            };
        }

        public void Update(DepartmentTypeBindingModel model)
        {
            if (model == null)
            {
                return;
            }

            Name = model.Name;
        }

        public DepartmentTypeViewModel GetViewModel => new()
        {
            Id = Id,
            Name = Name,
        };
    }
}
