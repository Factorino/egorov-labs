using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.StoragesContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement.Implements
{
    public class DepartmentStorage : IDepartmentStorage
    {
        public List<DepartmentViewModel> GetFullList()
        {
            using var context = new Database();
            return context.Departments
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<DepartmentViewModel> GetFilteredList(DepartmentSearchModel model)
        {
            using var context = new Database();
            var query = context.Departments.AsQueryable();

            // Фильтрация по наименованию подразделения
            if (!string.IsNullOrEmpty(model.Name))
            {
                query = query.Where(x => x.Name.Contains(model.Name));
            }

            // Фильтрация по типу подразделения
            if (!string.IsNullOrEmpty(model.Type))
            {
                query = query.Where(x => x.Type.Contains(model.Type));
            }

            // Фильтрация по году даты отчёта
            if (model.ReportDateYear != null)
            {
                query = query.Where(x => x.ReportDate!.Value.Year.Equals(model.ReportDateYear));
            }

            return query.Select(x => x.GetViewModel).ToList();
        }

        public DepartmentViewModel? GetElement(DepartmentSearchModel model)
        {
            // Поиск по ID подразделения
            if (model.Id.HasValue)
            {
                using var context = new Database();
                return context.Departments
                    .FirstOrDefault(x => x.Id.Equals(model.Id))
                    ?.GetViewModel;
            }

            // Поиск по наименованию подразделения
            if (!string.IsNullOrEmpty(model.Name))
            {
                using var context = new Database();
                return context.Departments
                    .FirstOrDefault(x => x.Name.Equals(model.Name))
                    ?.GetViewModel;
            }

            return null;
        }

        public DepartmentViewModel? Insert(DepartmentBindingModel model)
        {
            using var context = new Database();
            var newDepartment = Department.Create(model);
            if (newDepartment == null)
            {
                return null;
            }

            context.Departments.Add(newDepartment);
            context.SaveChanges();
            return newDepartment.GetViewModel;
        }

        public DepartmentViewModel? Update(DepartmentBindingModel model)
        {
            using var context = new Database();
            var department = context.Departments
                .FirstOrDefault(x => x.Id.Equals(model.Id));
            if (department == null)
            {
                return null;
            }

            department.Update(model);
            context.SaveChanges();
            return department.GetViewModel;
        }

        public DepartmentViewModel? Delete(DepartmentBindingModel model)
        {
            using var context = new Database();
            var department = context.Departments
                .FirstOrDefault(x => x.Id.Equals(model.Id));
            if (department == null)
            {
                return null;
            }

            context.Departments.Remove(department);
            context.SaveChanges();
            return department.GetViewModel;
        }
    }
}
