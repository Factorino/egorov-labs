using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Components.NonVisualComponents.HelperModels
{
    public class LineChartConfig
    {
        public string Filepath { get; set; } = string.Empty;

        public string Header { get; set; } = string.Empty;

        public string ChartTitle { get; set; } = string.Empty;

        public Dictionary<string, List<double>> Data { get; set; } = new();

        public LegendPosition LegendPosition { get; set; } = LegendPosition.Top;
    }
}
