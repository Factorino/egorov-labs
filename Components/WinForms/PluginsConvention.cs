using Components.NonVisualComponents;
using ComponentsLibrary.NonVisualComponents.HelperModels;
using ComponentsLibrary.NonVisualComponents;
using ComponentsLibrary.VisualComponents;
using ComponentsLibraryNet60.DocumentWithTable;
using ComponentsLibraryNet60.Models;
using Contracts.BindingModels;
using Contracts.ViewModels;
using DatabaseImplement.Implements;
using Microsoft.Extensions.Logging;
using Plugins;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NLog.Extensions.Logging;
using Contracts.ServiceContracts;
using Services.Services;
using Contracts.SearchModels;
using MyCustomComponents.Models;
using MyCustomComponents;

namespace WinForms
{
    /// <summary>
    /// Реализация интерфейса-соглашения для плагинов
    /// </summary>
    public class PluginsConvention : IPluginsConvention
    {
        /// <summary>
        /// Название плагина
        /// </summary>
        public string PluginName => "Departments";

        /// <summary>
        /// Визуальный компонент для вывода списка в виде дерева
        /// </summary>
        private readonly UserTreeView _userTreeView;

        /// <summary>
        /// Сервис для сущности "Подразделение"
        /// </summary>
        private readonly IDepartmentService _departmentService;

        /// <summary>
        /// Сервис для сущности "Тип подразделения"
        /// </summary>
        private readonly IDepartmentTypeService _departmentTypeService;

        /// <summary>
        /// Конструктор
        /// </summary>
        public PluginsConvention()
        {
            _userTreeView = new UserTreeView();
            var hierarchy = new List<string>()
            {
                "Type",
                "ReportDate",
                "Id",
                "Name"
            };
            _userTreeView.SetHierarchy(hierarchy);

            var loggerFactory = LoggerFactory.Create(builder => builder.AddNLog());
            var departmentServiceLogger = loggerFactory.CreateLogger<DepartmentService>();
            var departmentTypeServiceLogger = loggerFactory.CreateLogger<DepartmentTypeService>();

            _departmentService = new DepartmentService(departmentServiceLogger, new DepartmentStorage());
            _departmentTypeService = new DepartmentTypeService(departmentTypeServiceLogger, new DepartmentTypeStorage());
        }

        /// <summary>
        /// Получение контрола для вывода набора данных
        /// </summary>
        public UserControl GetControl
        {
            get
            {
                ReloadData();
                return _userTreeView;
            }
        }

        /// <summary>
        /// Получение элемента, выбранного в контроле
        /// </summary>
        public PluginsConventionElement GetElement
        {
            get
            {
                var department = _userTreeView.GetSelectedObject<DepartmentViewModel>();
                int id = -1;
                if (department != null)
                {
                    id = department.Id;
                }

                byte[] bytes = new byte[16];
                BitConverter.GetBytes(id).CopyTo(bytes, 0);
                return new PluginsConventionElement { Id = new Guid(bytes) };
            }
        }

        /// <summary>
        /// Получение формы для создания/редактирования объекта
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public Form GetForm(PluginsConventionElement element)
        {
            if (element == null)
            {
                return new FormDepartment(_departmentService, _departmentTypeService);
            }

            if (element.Id.GetHashCode() >= 0)
            {
                byte[] bytes = element.Id.ToByteArray();
                int Id = BitConverter.ToInt32(bytes, 0);

                var form = new FormDepartment(_departmentService, _departmentTypeService);
                form.Id = Id;
                return form;
            }

            return null;
        }

        /// <summary>
        /// Получение формы для работы со справочником
        /// </summary>
        /// <returns></returns>
        public Form GetThesaurus()
        {
            return new FormDepartmentTypes(_departmentTypeService);
        }

        /// <summary>
        /// Удаление элемента
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public bool DeleteElement(PluginsConventionElement element)
        {
            if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return false;
            }

            byte[] bytes = element.Id.ToByteArray();
            int Id = BitConverter.ToInt32(bytes, 0);

            try
            {
                _departmentService.Delete(new DepartmentBindingModel() { Id = Id });
                ReloadData();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Обновление набора данных в контроле
        /// </summary>
        public void ReloadData()
        {
            try
            {
                var departments = _departmentService.ReadList(null);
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

                    _userTreeView.AddObjectToTree(department);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Создание простого документа
        /// </summary>
        /// <param name="saveDocument"></param>
        /// <returns></returns>
        public bool CreateSimpleDocument(PluginsConventionSaveDocument saveDocument)
        {
            try
            {
                List<DepartmentViewModel>? departments = _departmentService.ReadList(null);
                if (departments == null || departments.Count == 0)
                {
                    MessageBox.Show("Нет данных о подразделениях", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                string title = "Подразделения, не подавшие отчёт.";

                string[] dataArray = departments
                    .Where(department => string.IsNullOrEmpty(department.ReportDate))
                    .Select(department => $"Наименование подразделения: {department.Name} -- Цель работы подразделения: {department.Purpose}")
                    .ToArray();

                if (dataArray.Count() == 0)
                {
                    MessageBox.Show("Не удалось сформировать данные для документа", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                var largeTextComponent = new LargeTextComponent();
                largeTextComponent.CreateDocument(saveDocument.FileName, title, dataArray);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Создание документа с настраиваемой таблицей
        /// </summary>
        /// <param name="saveDocument"></param>
        /// <returns></returns>
        public bool CreateTableDocument(PluginsConventionSaveDocument saveDocument)
        {
            try
            {
                List<DepartmentViewModel>? departments = _departmentService.ReadList(null);
                if (departments == null || departments.Count == 0)
                {
                    MessageBox.Show("Нет данных о подразделениях", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                foreach (var department in departments)
                {
                    if (string.IsNullOrEmpty(department.ReportDate))
                    {
                        department.ReportDate = "Не подавался";
                    }
                }

                var componentDocumentWithTableMultiHeaderExcel  = new ComponentDocumentWithTableMultiHeaderExcel();
                componentDocumentWithTableMultiHeaderExcel.CreateDoc(new ComponentDocumentWithTableHeaderDataConfig<DepartmentViewModel>
                {
                    FilePath = saveDocument.FileName,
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
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Создание документа с диаграммой
        /// </summary>
        /// <param name="saveDocument"></param>
        /// <returns></returns>
        public bool CreateChartDocument(PluginsConventionSaveDocument saveDocument)
        {
            try
            {
                List<DepartmentViewModel>? departments = _departmentService.ReadList(new DepartmentSearchModel
                {
                    ReportDateYear = DateTime.Now.Year
                });
                if (departments == null || departments.Count == 0)
                {
                    MessageBox.Show("Нет данных о подразделениях", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                List<DepartmentTypeViewModel>? departmentTypes = _departmentTypeService.ReadList(null);
                if (departmentTypes == null || departmentTypes.Count == 0)
                {
                    MessageBox.Show("Нет данных о типах подразделений", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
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
                    return false;
                }

                var wordWithDiagram = new WordWithDiagram();
                wordWithDiagram.CreateDoc(new WordWithDiagramConfig
                {
                    FilePath = saveDocument.FileName,
                    Header = "Информация по оставшимся подразделениям в разрезе типов.",
                    ChartTitle = "Круговая диаграмма",
                    LegendLocation = MyCustomComponents.Models.Location.Bottom,
                    Data = new Dictionary<string, List<(int Date, double Value)>>
                    {
                        { "Series 1", data }
                    },
                });
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
