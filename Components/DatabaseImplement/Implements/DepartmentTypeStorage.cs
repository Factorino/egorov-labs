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
    public class DepartmentTypeStorage : IDepartmentTypeStorage
    {
        public List<DepartmentTypeViewModel> GetFullList()
        {
            using var context = new Database();
            return context.DepartmentTypes
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<DepartmentTypeViewModel> GetFilteredList(DepartmentTypeSearchModel model)
        {
            using var context = new Database();
            var query = context.DepartmentTypes.AsQueryable();

            // Фильтрация по наименованию типа подразделения
            if (!string.IsNullOrEmpty(model.Name))
            {
                query = query.Where(x => x.Name.Contains(model.Name));
            }

            return query.Select(x => x.GetViewModel).ToList();
        }

        public DepartmentTypeViewModel? GetElement(DepartmentTypeSearchModel model)
        {
            // Поиск по ID  типаподразделения
            if (model.Id.HasValue)
            {
                using var context = new Database();
                return context.DepartmentTypes
                    .FirstOrDefault(x => x.Id.Equals(model.Id))
                    ?.GetViewModel;
            }

            // Поиск по наименованию типа подразделения
            if (!string.IsNullOrEmpty(model.Name))
            {
                using var context = new Database();
                return context.DepartmentTypes
                    .FirstOrDefault(x => x.Name.Equals(model.Name))
                    ?.GetViewModel;
            }

            return null;
        }

        /// <summary>
        /// Добавить элемент
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public DepartmentTypeViewModel? Insert(DepartmentTypeBindingModel model)
        {
            using var context = new Database();
            var newDepartmentType = DepartmentType.Create(model);
            if (newDepartmentType == null)
            {
                return null;
            }

            context.DepartmentTypes.Add(newDepartmentType);
            context.SaveChanges();
            return newDepartmentType.GetViewModel;
        }

        /// <summary>
        /// Редактировать элемент
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public DepartmentTypeViewModel? Update(DepartmentTypeBindingModel model)
        {
            using var context = new Database();
            var departmentType = context.DepartmentTypes
                .FirstOrDefault(x => x.Id.Equals(model.Id));
            if (departmentType == null)
            {
                return null;
            }

            departmentType.Update(model);
            context.SaveChanges();
            return departmentType.GetViewModel;
        }

        /// <summary>
        /// Удалить элемент
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public DepartmentTypeViewModel? Delete(DepartmentTypeBindingModel model)
        {
            using var context = new Database();
            var departmentType = context.DepartmentTypes
                .FirstOrDefault(x => x.Id.Equals(model.Id));
            if (departmentType == null)
            {
                return null;
            }

            context.DepartmentTypes.Remove(departmentType);
            context.SaveChanges();
            return departmentType.GetViewModel;
        }
    }
}
