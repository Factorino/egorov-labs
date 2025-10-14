using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.StoragesContracts
{
    public interface IDepartmentTypeStorage
    {
        List<DepartmentTypeViewModel> GetFullList();

        List<DepartmentTypeViewModel> GetFilteredList(DepartmentTypeSearchModel model);

        DepartmentTypeViewModel? GetElement(DepartmentTypeSearchModel model);

        DepartmentTypeViewModel? Insert(DepartmentTypeBindingModel model);

        DepartmentTypeViewModel? Update(DepartmentTypeBindingModel model);

        DepartmentTypeViewModel? Delete(DepartmentTypeBindingModel model);
    }
}
