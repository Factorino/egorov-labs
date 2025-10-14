using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Components.VisualComponents
{
    public partial class CustomComboBox : UserControl
    {
        private EventHandler _onValueChangedEvent;

        public event EventHandler ValueChanged
        {
            add
            {
                _onValueChangedEvent += value;
            }

            remove
            {
                _onValueChangedEvent -= value;
            }
        }

        public string SelectedItem
        {
            get
            {
                if (comboBox.Items.Count == 0)
                {
                    return "";
                }
                if (comboBox.SelectedItem == null)
                {
                    return "";
                }

                return comboBox.SelectedItem.ToString()!;
            }

            set
            {
                if (comboBox.Items.Contains(value))
                {
                    comboBox.SelectedItem = value;
                }
            }
        }

        public CustomComboBox()
        {
            InitializeComponent();
        }

        public ComboBox.ObjectCollection Items
        {
            get { return comboBox.Items; }
        }

        public void Clear()
        {
            comboBox.Items.Clear();
            comboBox.SelectedItem = null;
        }

        private void comboBox_SelectedValueChanged(object sender, EventArgs e)
        {
            _onValueChangedEvent?.Invoke(sender, e);
        }
    }
}
