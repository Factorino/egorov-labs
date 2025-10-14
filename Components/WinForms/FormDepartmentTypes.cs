using Contracts.BindingModels;
using Contracts.ServiceContracts;
using Contracts.ViewModels;
using Microsoft.Extensions.Logging;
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
    public partial class FormDepartmentTypes : Form
    { 
        private readonly IDepartmentTypeService _departmentTypeService;

        private BindingList<DepartmentTypeBindingModel> _bindingList;

        public FormDepartmentTypes(IDepartmentTypeService departmentTypeService)
        {
            InitializeComponent();

            _departmentTypeService = departmentTypeService;
            _bindingList = new BindingList<DepartmentTypeBindingModel>();
        }

        private void FormDepartmentTypes_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var typeName = dataGridView.CurrentRow.Cells[1].Value.ToString();
            if (!string.IsNullOrEmpty(typeName))
            {
                int id = dataGridView.CurrentRow.Cells[0].Value != null
                    ? Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value)
                    : 0;
                string name = dataGridView.CurrentRow.Cells[1].EditedFormattedValue.ToString()!;
                var model = new DepartmentTypeBindingModel
                {
                    Id = id,
                    Name = name
                };

                var operatingResult = id != 0 ? _departmentTypeService.Update(model) : _departmentTypeService.Create(model);
                if (!operatingResult)
                {
                    throw new Exception("Ошибка при создании сущности 'Тип подразделения'!");
                }
            }
            else
            {
                MessageBox.Show("Введена пустая строка!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadData();
        }

        private void dataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Insert)
            {
                if (dataGridView.Rows.Count == 0)
                {
                    _bindingList.Add(new DepartmentTypeBindingModel());
                    dataGridView.DataSource = new BindingList<DepartmentTypeBindingModel>(_bindingList);
                    dataGridView.CurrentCell = dataGridView.Rows[0].Cells[1];
                    return;
                }
                if (dataGridView.Rows[dataGridView.Rows.Count - 1].Cells[1].Value != null)
                {
                    _bindingList.Add(new DepartmentTypeBindingModel());
                    dataGridView.DataSource = new BindingList<DepartmentTypeBindingModel>(_bindingList);
                    dataGridView.CurrentCell = dataGridView.Rows[dataGridView.Rows.Count - 1].Cells[1];
                    return;
                }
            }

            if (e.KeyData == Keys.Delete)
            {
                if (MessageBox.Show("Удалить выбранный элемент?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _departmentTypeService.Delete(new DepartmentTypeBindingModel { Id = (int)dataGridView.CurrentRow.Cells[0].Value });
                    LoadData();
                }
            }
        }

        private void LoadData()
        {
            try
            {
                List<DepartmentTypeViewModel>? types = _departmentTypeService.ReadList(null);
                if (types == null)
                {
                    return;
                }

                _bindingList.Clear();
                foreach (var type in types)
                {
                    _bindingList.Add(new DepartmentTypeBindingModel
                    {
                        Id = type.Id,
                        Name = type.Name,
                    });
                }

                if (_bindingList != null)
                {
                    dataGridView.DataSource = _bindingList;
                    dataGridView.Columns[0].Visible = false;
                    dataGridView.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
