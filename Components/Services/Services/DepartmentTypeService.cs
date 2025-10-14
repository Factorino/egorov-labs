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
    public class DepartmentTypeService : IDepartmentTypeService
    {
        private readonly ILogger _logger;

        private readonly IDepartmentTypeStorage _departmentTypeStorage;

        public DepartmentTypeService(ILogger<DepartmentTypeService> logger, IDepartmentTypeStorage departmentTypeStorage)
        {
            _logger = logger;
            _departmentTypeStorage = departmentTypeStorage;
        }

        public List<DepartmentTypeViewModel>? ReadList(DepartmentTypeSearchModel? model)
        {
            var list = model == null ? _departmentTypeStorage.GetFullList() : _departmentTypeStorage.GetFilteredList(model);
            if (list == null)
            {
                _logger.LogWarning("ReadList. Returned null list");
                return null;
            }

            _logger.LogInformation("ReadList. Count: {Count}", list.Count);
            return list;
        }

        public DepartmentTypeViewModel? ReadElement(DepartmentTypeSearchModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            var element = _departmentTypeStorage.GetElement(model!);
            if (element == null)
            {
                _logger.LogWarning("ReadElement. Element not found");
                return null;
            }

            _logger.LogInformation("ReadElement. Find DepartmentType.Id: {Id}", element.Id);
            return element;
        }

        public bool Create(DepartmentTypeBindingModel model)
        {
            CheckModel(model);

            DepartmentTypeViewModel? result = _departmentTypeStorage.Insert(model);
            if (result == null)
            {
                _logger.LogWarning("Insert operation failed");
                return false;
            }

            _logger.LogInformation("Create. DepartmentType.Id: {Id}", result.Id);
            return true;
        }

        public bool Update(DepartmentTypeBindingModel model)
        {
            CheckModel(model);

            DepartmentTypeViewModel? result = _departmentTypeStorage.Update(model);
            if (result == null)
            {
                _logger.LogWarning("Update operation failed. DepartmentType.Id: {Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Update. DepartmentType.Id: {Id}", result.Id);
            return true;
        }

        public bool Delete(DepartmentTypeBindingModel model)
        {
            CheckModel(model, false);

            DepartmentTypeViewModel? result = _departmentTypeStorage.Delete(model);
            if (result == null)
            {
                _logger.LogWarning("Delete operation failed. DepartmentType.Id: {Id}", model.Id);
                return false;
            }

            _logger.LogInformation("Delete. DepartmentType.Id: {Id}", result.Id);
            return true;
        }

        private void CheckModel(DepartmentTypeBindingModel model, bool withParams = true)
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
                throw new ArgumentNullException("Не указано наименование типа подразделения", nameof(model.Name));
            }

            _logger.LogInformation("CheckModel. DepartmentType.Id: {Id}", model.Id);

            var element = _departmentTypeStorage.GetElement(new DepartmentTypeSearchModel
            {
                Name = model.Name,
            });
            if (element != null && !element.Id.Equals(model.Id))
            {
                throw new InvalidOperationException("Тип подразделения с таким именованием уже существует");
            }
        }
    }
}
