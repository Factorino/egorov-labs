using Components.VisualComponents.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Components.VisualComponents
{
    public partial class CustomTextBox : UserControl
    {
        private string _numberPattern = @"^\+7\s?\(?\d{3}\)?\s?\d{3}\s?\d{2}\-\d{2}$";

        public string? NumberPattern
        {
            get { return _numberPattern; }
            set { _numberPattern = value; }
        }

        private string _numberExample = "+7 (900) 123 45-67";

        public string? TextBoxValue
        {
            get
            {
                if (string.IsNullOrEmpty(NumberPattern))
                {
                    throw new NullPatternException("Шаблон не заполнен!");
                }

                Regex regex = new Regex(NumberPattern);
                bool isValid = regex.IsMatch(textBox.Text);
                if (isValid)
                {
                    return textBox.Text;
                }
                else
                {
                    throw new InvalidInputException(textBox.Text);
                }
            }

            set
            {
                Regex regex = new Regex(NumberPattern!);
                bool isValid = regex.IsMatch(value);
                if (isValid)
                {
                    textBox.Text = value;
                }
            }
        }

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

        public CustomTextBox()
        {
            InitializeComponent();
        }

        public bool SetNumberExample(string number)
        {
            Regex regex = new Regex(NumberPattern!);
            bool isValid = regex.IsMatch(number);
            if (isValid)
            {
                _numberExample = number;
                return true;
            }

            return false;
        }

        private void textBox_Enter(object sender, EventArgs e)
        {
            int visibleTime = 2000;
            ToolTip tooltip = new ToolTip();
            tooltip.Show(_numberExample, textBox, 30, -20, visibleTime);
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            _onValueChangedEvent?.Invoke(sender, e);
        }
    }
}
