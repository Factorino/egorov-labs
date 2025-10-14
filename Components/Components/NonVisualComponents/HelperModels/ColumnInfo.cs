using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Components.NonVisualComponents.HelperModels
{
    public class ColumnInfo
    {
        public string PropertyName { get; set; } = string.Empty;

        public string Header { get; set; } = string.Empty;

        public int Width { get; set; }

        public ColumnInfo(string propertyName, string header, int width)
        {
            PropertyName = propertyName;
            Header = header;
            Width = width;
        }
    }
}
