using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class DepartmentTypeViewModel
    {
        [DisplayName("Идентификатор типа подразделения")]
        public int Id { get; set; }

        [DisplayName("Наименование типа подразделения")]
        public string Name { get; set; } = string.Empty;
    }
}
