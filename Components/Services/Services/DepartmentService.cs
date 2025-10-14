using Contracts.BindingModels;
using Contracts.ServiceContracts;
using Contracts.SearchModels;
using Contracts.StoragesContracts;
using Contracts.ViewModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ILogger _logger;

        private readonly IDepartmentStorage _departmentStorage;

        public DepartmentService(ILogger<DepartmentService> logger, IDepartmentStorage departmentStorage)
        {
            _logger = logger;
            _departmentStorage = departmentStorage;
        }

        public List<DepartmentViewModel>? ReadList(DepartmentSearchModel? model)
        {
            var list = model == null ? _departmentStorage.GetFullList() : _departmentStorage.GetFilteredList(model);
            if (list == null)
            {
                _logger.LogWarning("ReadList. Returned null list");
                return null;
            }

            _logger.LogInformation("ReadList. Count: {Count}", list.Count);
            return list;
        }

        public DepartmentViewModel? ReadElement(DepartmentSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            var element = _departmentStorage.GetElement(model!);
            if (element == null)
            {
                _logger.LogWarning("ReadElement. Element not found");
                return null;
            }

            _logger.LogInformation("ReadElement. Find Department.Id: {Id}", element.Id);
            return element;
        }

        public bool Create(DepartmentBindingModel model)
        {
            CheckModel(model);
            
            DepartmentViewModel? result = _departmentStorage.Insert(model);
            if (result == null)
            {
                _logger.LogWarning("Insert operation failed");
                return false;
            }

            _logger.LogInformation("Create. Department.Id: {Id}", result.Id);
            return true;
        }

        public bool Update(DepartmentBindingModel model)
        {
            CheckModel(model);

            DepartmentViewModel? result = _departmentStorage.Update(model);
            if (result == null)
            {
                _logger.LogWarning("Update operation failed. Department.Id: {Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Update. Department.Id: {Id}", result.Id);
            return true;
        }

        public bool Delete(DepartmentBindingModel model)
        {
            CheckModel(model, false);

            DepartmentViewModel? result = _departmentStorage.Delete(model);
            if (result == null)
            {
                _logger.LogWarning("Delete operation failed. Department.Id: {Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Delete. Department.Id: {Id}", result.Id);
            return true;
        }

        private void CheckModel(DepartmentBindingModel model, bool withParams = true)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (!withParams)
            {
                return;
            }
            if (string.IsNullOrEmpty(model.Name))
            {
                throw new ArgumentNullException("Не указано наименование подразделения", nameof(model.Name));
            }
            if (string.IsNullOrEmpty(model.Purpose))
            {
                throw new ArgumentNullException("Не указано наименование подразделения", nameof(model.Purpose));
            }
            if (string.IsNullOrEmpty(model.Type))
            {
                throw new ArgumentException("Не указан тип подразделения", nameof(model.Type));
            }

            _logger.LogInformation("CheckModel. Department.Id: {Id}", model.Id);

            var element = _departmentStorage.GetElement(new DepartmentSearchModel
            {
                Name = model.Name,
            });
            if (element != null && !element.Id.Equals(model.Id))
            {
                throw new InvalidOperationException("Подразделение с таким именованием уже существует");
            }
        }
    }
}
