using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Components.VisualComponents.HelperModels
{
    public class CustomListBoxConfig
    {
        public string LayoutString { get; set; } = string.Empty;

        public string StartSymbol { get; set; } = string.Empty;

        public string EndSymbol { get; set; } = string.Empty;

        public string Pattern => $"{StartSymbol}{"[\\w]+"}{EndSymbol}";
    }
}
