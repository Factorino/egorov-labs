using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Components.NonVisualComponents
{
    public partial class LargeTextComponent : Component
    {
        private Document? _document;

        private Section? _section;

        public LargeTextComponent()
        {
            InitializeComponent();
        }

        public LargeTextComponent(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        public void CreateDocument(string filepath, string title, string[] rows)
        {
            if (string.IsNullOrEmpty(filepath))
            {
                throw new ArgumentNullException("Не указан путь к файлу!");
            }
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentNullException("Не указан заголовок документа!");
            }
            if (rows == null || rows.Length == 0)
            {
                throw new ArgumentNullException("Массив с текстом не заполнен!");
            }

            _document = new Document();
            var style = _document.Styles["Normal"];
            style!.Font.Name = "Times New Roman";
            style.Font.Size = 14;

            _section = _document.AddSection();

            var paragraph = _section.AddParagraph(title);
            paragraph.Format.SpaceAfter = "0.1cm";
            paragraph.Format.Font.Bold = true;
            foreach (var row in rows)
            {
                _section.AddParagraph(row);
            }

            var renderer = new PdfDocumentRenderer();
            renderer.Document = _document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filepath);
        }
    }
}
