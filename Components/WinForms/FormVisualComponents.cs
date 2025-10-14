using Components.VisualComponents.HelperModels;
using System.Reflection;
using WinForms.DataModels;

namespace WinForms
{
    public partial class FormVisualComponents : Form
    {
        public FormVisualComponents()
        {
            InitializeComponent();

            customComboBox.Items.Add("Элемент 1");
            customComboBox.Items.Add("Элемент 2");
            customComboBox.Items.Add("Элемент 3");

            CustomListBoxConfig config = new CustomListBoxConfig();
            config.LayoutString = "Имя: {FirstName}, Фамилия: {LastName}, Возраст: {Age}";
            config.StartSymbol = "{";
            config.EndSymbol = "}";
            customListBox.SetConfig(config);
        }

        private void buttonAddItems_Click(object sender, EventArgs e)
        {
            customComboBox.Items.Add("Элемент 3");
            customComboBox.Items.Add("Элемент 4");
            customComboBox.Items.Add("Элемент 5");
        }

        private void buttonClearItems_Click(object sender, EventArgs e)
        {
            customComboBox.Clear();
        }

        private void buttonGetItem_Click(object sender, EventArgs e)
        {
            labelItem.Text = customComboBox.SelectedItem.ToString();
        }

        private void buttonValidate_Click(object sender, EventArgs e)
        {
            try
            {
                if (customTextBox.TextBoxValue != null)
                {
                    checkBoxValidate.Text = "Подходит";
                    checkBoxValidate.Checked = true;
                    checkBoxValidate.BackColor = Color.LightGreen;
                }
            }
            catch (Exception ex)
            {
                checkBoxValidate.Text = "Не подходит";
                checkBoxValidate.Checked = false;
                checkBoxValidate.BackColor = Color.Red;

                MessageBox.Show(ex.Message);
            }
        }

        private void buttonSetNumberExample_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxNumberExample.Text))
            {
                return;
            }

            if (customTextBox.SetNumberExample(textBoxNumberExample.Text))
            {
                MessageBox.Show("Пример заданного шаблона успешно изменён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Пример заданного шаблона не подходит!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddObjects_Click(object sender, EventArgs e)
        {
            List<Person> data = new List<Person>()
            {
                new Person("FirstName 01", "LastName 01", "1"),
                new Person("FirstName 02", "LastName 02", "2"),
                new Person("FirstName 03", "LastName 03", "3"),
            };

            for (int i = 0; i < data.Count; i++)
            {
                Person person = data[i];
                foreach (PropertyInfo property in person.GetType().GetProperties()) 
                {
                    customListBox.FillProperty<Person>(person, i, property.Name);
                }
            }
        }

        private void buttonGetObject_Click(object sender, EventArgs e)
        {
            Person? person = customListBox.GetObject<Person>();
            if (person == null)
            {
                labelObjectInfo.Text = "Объект не найден";
                return;
            }

            string objectInfo = $"{person.FirstName} {person.LastName} {person.Age}";
            labelObjectInfo.Text = objectInfo;
        }
    }
}
