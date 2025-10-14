using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class DepartmentViewModel
    {
        [DisplayName("Идентификатор подразделения")]
        public int Id { get; set; }

        [DisplayName("Наименование подразделения")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Цель работы подразделения")]        
        public string Purpose { get; set; } = string.Empty;

        [DisplayName("Тип подразделения")]
        public string Type { get; set; } = string.Empty;

        [DisplayName("Дата годового отчёта")]        
        public string? ReportDate { get; set; }
    }
}