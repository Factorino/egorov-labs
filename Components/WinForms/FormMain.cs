using ComponentsLibrary.NonVisualComponents.HelperModels;
using ComponentsLibraryNet60.DocumentWithTable;
using ComponentsLibraryNet60.Models;
using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ServiceContracts;
using Contracts.ViewModels;
using DatabaseImplement.Models;
using MyCustomComponents.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForms
{
    public partial class FormMain : Form
    {
        private readonly IDepartmentService _departmentService;

        private readonly IDepartmentTypeService _departmentTypeService;

        public FormMain(IDepartmentService departmentService, IDepartmentTypeService departmentTypeService)
        {
            InitializeComponent();

            _departmentService = departmentService;
            _departmentTypeService = departmentTypeService;

            userTreeView.ContextMenuStrip = contextMenuStrip;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            var hierarchy = new List<string>()
            {
                "Type",
                "ReportDate",
                "Id",
                "Name"
            };
            userTreeView.SetHierarchy(hierarchy);

            LoadData();
        }

        private void createElementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddElement();
        }

        private void updateElementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateElement();
        }

        private void deleteElementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteElement();
        }

        private void createWordDocumentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateWordDocument();
        }

        private void createExcelDocumentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateExcelDocument();
        }

        private void createPdfDocumentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreatePdfDocument();
        }

        private void departmentTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowFormDepartmentTypes();
        }

        private void LoadData()
        {
            try
            {
                List<DepartmentViewModel>? departments = _departmentService.ReadList(null);
                if (departments == null)
                {
                    return;
                }

                foreach (var department in departments)
                {
                    if (string.IsNullOrEmpty(department.ReportDate))
                    {
                        department.ReportDate = "Не подавался";
                    }

                    userTreeView.AddObjectToTree(department);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddElement()
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormDepartment));
            if (!(service is FormDepartment form))
            {
                return;
            }

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void UpdateElement()
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormDepartment));
            if (!(service is FormDepartment form))
            {
                return;
            }

            var selectedDepartment = userTreeView.GetSelectedObject<DepartmentViewModel>();
            if (selectedDepartment == null)
            {
                MessageBox.Show("Выберите подразделение для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            form.Id = Convert.ToInt32(selectedDepartment.Id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void DeleteElement()
        {
            if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var selectedDepartment = userTreeView.GetSelectedObject<DepartmentViewModel>();
            int id = Convert.ToInt32(selectedDepartment.Id);
            try
            {
                _departmentService.Delete(new DepartmentBindingModel { Id = id });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadData();
        }

        private void CreateWordDocument()
        {
            string fileName = "";
            using (var dialog = new SaveFileDialog { Filter = "docx|*.docx" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    fileName = dialog.FileName.ToString();
                }
                else
                {
                    return;
                }
            }

            List<DepartmentViewModel>? departments = _departmentService.ReadList(new DepartmentSearchModel
            {
                ReportDateYear = DateTime.Now.Year
            });            
            if (departments == null || departments.Count == 0)
            {
                MessageBox.Show("Нет данных о подразделениях", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<DepartmentTypeViewModel>? departmentTypes = _departmentTypeService.ReadList(null);
            if (departmentTypes == null || departmentTypes.Count == 0)
            {
                MessageBox.Show("Нет данных о типах подразделений", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var groupedDepartments = departments
                .GroupBy(d => d.Type)
                .Select(g => new
                {
                    DepartmentType = g.Key,
                    Count = g.Count()
                })
                .Where(x => x.Count > 0)
                .ToList();

            var data = groupedDepartments
                .Select((x, index) => (Date: index + 1, Value: (double)x.Count))
                .ToList();

            if (data.Count == 0)
            {
                MessageBox.Show("Не удалось сформировать данные для документа", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            { 
                wordWithDiagram.CreateDoc(new WordWithDiagramConfig
                {
                    FilePath = fileName,
                    Header = "Информация по оставшимся подразделениям в разрезе типов.",
                    ChartTitle = "Круговая диаграмма",
                    LegendLocation = MyCustomComponents.Models.Location.Bottom,
                    Data = new Dictionary<string, List<(int Date, double Value)>>
                    {
                        { "Series 1", data }
                    },
                });
                MessageBox.Show("Выполнено", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании документа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateExcelDocument()
        {
            string fileName = "";
            using (var dialog = new SaveFileDialog { Filter = "xlsx|*.xlsx" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    fileName = dialog.FileName.ToString();
                }
                else
                {
                    return;
                }
            }

            List<DepartmentViewModel>? departments = _departmentService.ReadList(null);
            if (departments == null || departments.Count == 0)
            {
                MessageBox.Show("Нет данных о подразделениях", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var department in departments)
            {
                if (string.IsNullOrEmpty(department.ReportDate))
                {
                    department.ReportDate = "Не подавался";
                }
            }

            try
            {
                componentDocumentWithTableMultiHeaderExcel.CreateDoc(new ComponentDocumentWithTableHeaderDataConfig<DepartmentViewModel>
                {
                    FilePath = fileName,
                    Header = "Информация по подразделениям.",
                    ColumnsRowsWidth = new List<(int Column, int Row)>()
                    {
                        (5, 5),
                        (25, 5),
                        (25, 0),
                        (25, 0),
                    },
                    Headers = new List<(int ColumnIndex, int RowIndex, string Header, string PropertyName)>()
                    {
                        (0, 0, "Id", "Id"),
                        (1, 0, "Наименование", "Name"),
                        (2, 0, "Тип подразделения", "Type"),
                        (3, 0, "Дата отчёта", "ReportDate")
                    },
                    Data = departments,
                });
                MessageBox.Show("Выполнено", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании документа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreatePdfDocument()
        {
            string fileName = "";
            using (var dialog = new SaveFileDialog { Filter = "pdf|*.pdf" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    fileName = dialog.FileName.ToString();
                }
                else
                {
                    return;
                }
            }

            List<DepartmentViewModel>? departments = _departmentService.ReadList(null);
            if (departments == null || departments.Count == 0)
            {
                MessageBox.Show("Нет данных о подразделениях", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string title = "Подразделения, не подавшие отчёт.";

            string[] dataArray = departments
                .Where(department => string.IsNullOrEmpty(department.ReportDate))
                .Select(department => $"Наименование подразделения: {department.Name} -- Цель работы подразделения: {department.Purpose}")
                .ToArray();

            if (dataArray.Count() == 0)
            {
                MessageBox.Show("Не удалось сформировать данные для документа", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                largeTextComponent.CreateDocument(fileName, title, dataArray);
                MessageBox.Show("Выполнено", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании документа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowFormDepartmentTypes()
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormDepartmentTypes));
            if (!(service is FormDepartmentTypes form))
            {
                return;
            }

            form.ShowDialog();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Ctrl+A - добавить запись
            if (keyData == (Keys.Control | Keys.A))
            {
                AddElement();
                return true;
            }
            // Ctrl+U - редактировать запись
            if (keyData == (Keys.Control | Keys.U))
            {
                UpdateElement();
                return true;
            }
            // Ctrl+D - удалить запись
            if (keyData == (Keys.Control | Keys.D))
            {
                DeleteElement();
                return true;
            }
            // Ctrl+W - создать документ Word
            if (keyData == (Keys.Control | Keys.W))
            {
                CreateWordDocument();
                return true;
            }
            // Ctrl+E - создать документ Excel
            if (keyData == (Keys.Control | Keys.E))
            {
                CreateExcelDocument();
                return true;
            }
            // Ctrl+P - создать документ Pdf
            if (keyData == (Keys.Control | Keys.P))
            {
                CreatePdfDocument();
                return true;
            }
            // Ctrl+M - вывести форму списка типов заказов
            if (keyData == (Keys.Control | Keys.M))
            {
                ShowFormDepartmentTypes();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
