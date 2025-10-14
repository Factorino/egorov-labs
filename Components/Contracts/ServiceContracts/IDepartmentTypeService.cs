using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ServiceContracts
{
    public interface IDepartmentTypeService
    {
        List<DepartmentTypeViewModel>? ReadList(DepartmentTypeSearchModel? model);

        DepartmentTypeViewModel? ReadElement(DepartmentTypeSearchModel model);

        bool Create(DepartmentTypeBindingModel model);

        bool Update(DepartmentTypeBindingModel model);

        bool Delete(DepartmentTypeBindingModel model);
    }
}
