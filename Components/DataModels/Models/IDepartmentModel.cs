using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModels.Models
{
    public interface IDepartmentModel : IId
    {
        string Name { get; }

        string Purpose { get; }

        public string Type { get; }

        public DateTime? ReportDate { get; }
    }
}
