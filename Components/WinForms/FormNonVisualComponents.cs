using Components.NonVisualComponents.HelperModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForms.DataModels;

namespace WinForms
{
    public partial class FormNonVisualComponents : Form
    {
        public FormNonVisualComponents()
        {
            InitializeComponent();
        }

        private void buttonCreateTextDocument_Click(object sender, EventArgs e)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filepath = Path.Combine(desktopPath, "LargeTextDocument.pdf");
            string title = "Документ с большим текстом";

            string[] rows =
            {
                "Съешь еще",
                "этих мягких",
                "французских булок",
                "да выпей чаю"
            };

            largeTextComponent1.CreateDocument(filepath, title, rows);
        }

        private void buttonCreateTableDocument_Click(object sender, EventArgs e)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filepath = Path.Combine(desktopPath, "TableDocument.pdf");
            string title = "Документ с таблицей";

            List<MergeCells> mergeCells = new List<MergeCells>()
            {
                new MergeCells("Данные", new int[] { 0, 2, 2 })
            };

            List<ColumnInfo> columns = new List<ColumnInfo>()
            {
                new ColumnInfo("FirstName", "Имя", 150),
                new ColumnInfo("LastName", "Фамилия", 150),
                new ColumnInfo("Age", "Возраст", 75),
            };

            List<Person> data = new List<Person>()
            {
                new Person("FirstName 01", "LastName 01", "1"),
                new Person("FirstName 02", "LastName 02", "2"),
                new Person("FirstName 03", "LastName 03", "3"),
            };

            tableComponent1.CreateDocument(filepath, title, 
                                           mergeCells, columns, 
                                           data);
        }

        private void buttonCreateDiagramDocument_Click(object sender, EventArgs e)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filepath = Path.Combine(desktopPath, "DiagramDocument.pdf");
            string header = "Документ с диаграммой";
            string chartTitle = "Моя диаграмма";
            string[] charts = { "График 1", "График 2" };

            var data = new Dictionary<string, List<double>>();
            for (int i = 0; i < 2; i++)
            {
                var row = new List<double>();
                for (var j = 0; j < 5; j++)
                {
                    row.Add(5 * i + j + 1);
                }

                data.Add(charts[i], row);
            }

            LineChartConfig config = new LineChartConfig();
            config.Filepath = filepath;
            config.Header = header;
            config.ChartTitle = chartTitle;
            config.Data = data;
            config.LegendPosition = LegendPosition.Bottom;

            diagramComponent1.CreateDocument(config);
        }
    }
}
