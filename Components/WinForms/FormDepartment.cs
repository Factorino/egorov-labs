using Contracts.BindingModels;
using Contracts.ServiceContracts;
using Contracts.SearchModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Contracts.ViewModels;

namespace WinForms
{
    public partial class FormDepartment : Form
    {
        private readonly IDepartmentService _departmentService;

        private readonly IDepartmentTypeService _departmentTypeService;

        private int? _id;

        public int Id { set { _id = value; } }

        public FormDepartment(IDepartmentService departmentService, IDepartmentTypeService departmentTypeService)
        {
            InitializeComponent();

            _departmentService = departmentService;
            _departmentTypeService = departmentTypeService;
        }

        private void FormDepartment_Load(object sender, EventArgs e)
        {
            List<DepartmentTypeViewModel>? listDepartmentTypes = _departmentTypeService.ReadList(null);
            if (listDepartmentTypes != null)
            {
                foreach (var type in listDepartmentTypes)
                {
                    customComboBox.Items.Add(type.Name);
                }
            }

            if (!_id.HasValue)
            {
                return;
            }

            try
            {
                DepartmentViewModel? department = _departmentService.ReadElement(new DepartmentSearchModel { Id = _id.Value });
                if (department == null)
                {
                    return;
                }

                textBoxDepartmentName.Text = department.Name;
                textBoxPurpose.Text = department.Purpose;
                customComboBox.SelectedItem = department.Type;
                if (!string.IsNullOrEmpty(department.ReportDate))
                {
                    controlInputNullableDate.Value = DateTime.Parse(department.ReportDate);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxDepartmentName.Text))
            {
                MessageBox.Show("Заполните наименование подразделения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(textBoxPurpose.Text))
            {
                MessageBox.Show("Введите цель работы подразделения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(customComboBox.SelectedItem))
            {
                MessageBox.Show("Выберите тип подразделения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var model = new DepartmentBindingModel
                {
                    Id = _id ?? 0,
                    Name = textBoxDepartmentName.Text,
                    Purpose = textBoxPurpose.Text,
                    Type = customComboBox.SelectedItem,
                    ReportDate = controlInputNullableDate.Value,
                };

                var operatingResult = _id.HasValue ? _departmentService.Update(model) : _departmentService.Create(model);
                if (!operatingResult)
                {
                    throw new Exception("Ошибка при создании сущности 'Подразделение'!");
                }

                MessageBox.Show("Создание сущности 'Подразделение' прошло успешно", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
