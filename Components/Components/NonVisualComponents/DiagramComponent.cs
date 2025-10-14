using Components.NonVisualComponents.HelperModels;
using PdfSharp.Charting;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Components.NonVisualComponents
{
    public partial class DiagramComponent : Component
    {
        public DiagramComponent()
        {
            InitializeComponent();
        }

        public DiagramComponent(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        public void CreateDocument(LineChartConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException("Не задана конфигурация для построения линйеной диаграммы!");
            }
            if (string.IsNullOrEmpty(config.Filepath))
            {
                throw new ArgumentNullException("Не указан путь к файлу!");
            }
            if (string.IsNullOrEmpty(config.Header))
            {
                throw new ArgumentNullException("Не указан заголовок документа!");
            }
            if (string.IsNullOrEmpty(config.ChartTitle))
            {
                throw new ArgumentNullException("Не указано название диаграммы!");
            }
            if (config.Data == null || config.Data.Count == 0)
            {
                throw new ArgumentNullException("Не заданы значения для отображения на диаграмме!");
            }

            Chart chart = new Chart(ChartType.Line);

            chart.Legend.Docking = (DockingType)config.LegendPosition;
            chart.Legend.LineFormat.Visible = true;

            foreach (var item in config.Data)
            {
                Series series = chart.SeriesCollection.AddSeries();
                series.Name = item.Key;
                double[] vals = new double[item.Value.Count];
                for (int i = 0; i < item.Value.Count; i++)
                {
                    vals.SetValue(Convert.ToDouble(item.Value[i]), i);
                }

                series.Add(vals);
            }

            chart.XAxis.MajorTickMark = TickMarkType.Outside;
            chart.YAxis.MajorTickMark = TickMarkType.Outside;
            chart.YAxis.HasMajorGridlines = true;

            chart.PlotArea.LineFormat.Color = XColors.DarkGray;
            chart.PlotArea.LineFormat.Width = 1;
            chart.PlotArea.LineFormat.Visible = true;

            chart.Legend.LineFormat.Visible = true;

            ChartFrame chartFrame = new ChartFrame();
            chartFrame.Location = new XPoint(50, 70);
            chartFrame.Size = new XSize(500, 400);
            chartFrame.Add(chart);

            PdfDocument document = new PdfDocument(config.Filepath);
            PdfPage page = document.AddPage();
            page.Size = PageSize.A4;
            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont font = new XFont("Times New Roman", 14);
            gfx.DrawString(config.ChartTitle, font, XBrushes.Black, new XRect(20, 20, page.Width, page.Height), XStringFormats.TopLeft);
            gfx.DrawString(config.Header, font, XBrushes.Black, new XRect(20, 40, page.Width, page.Height), XStringFormats.TopCenter);

            chartFrame.Draw(gfx);
            document.Close();
        }
    }
}
