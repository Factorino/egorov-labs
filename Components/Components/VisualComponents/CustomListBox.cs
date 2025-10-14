using Components.VisualComponents.HelperModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Components.VisualComponents
{
    public partial class CustomListBox : UserControl
    {
        private CustomListBoxConfig _config;

        public int SelectedIndex
        {
            get { return listBox.SelectedIndex; }

            set
            {
                if (listBox.SelectedItems.Count != 0)
                {
                    listBox.SelectedIndex = value;
                }
            }
        }

        public CustomListBox()
        {
            InitializeComponent();
        }

        public void SetConfig(CustomListBoxConfig config)
        {
            if (_config != null)
            {
                throw new Exception("Конфигурация уже задана!");
            }
            if (string.IsNullOrEmpty(config.LayoutString) || string.IsNullOrEmpty(config.StartSymbol) || string.IsNullOrEmpty(config.EndSymbol))
            {
                throw new Exception("Заполните макетную строку!");
            }
            if (!config.LayoutString.Contains(config.StartSymbol) || !config.LayoutString.Contains(config.EndSymbol))
            {
                throw new Exception("Макетная строка не содержит нужные элементы!");
            }

            _config = config;
        }

        public T? GetObject<T>() where T : class, new()
        {
            if (listBox.SelectedIndex == -1 || _config == null)
            {
                return null;
            }

            string selectedString = listBox.SelectedItem.ToString()!;
            string layoutString = _config.LayoutString;
            T obj = new T();

            string[] layoutParts = Regex.Split(layoutString, _config.Pattern);
            for (int i = 0; i < layoutParts.Length - 1; i++)
            {
                int startPosition;
                string matchedText = _getSubstring(layoutParts[i], layoutParts[i + 1], selectedString, out startPosition);
                selectedString = selectedString.Remove(0, startPosition + matchedText.Length);

                string patternSegment = _getSubstring(layoutParts[i], layoutParts[i + 1], layoutString, out startPosition);
                layoutString = layoutString.Remove(0, startPosition + patternSegment.Length);

                patternSegment = patternSegment.Substring(1, patternSegment.Length - 2);
                PropertyInfo property = obj.GetType().GetProperty(patternSegment);
                property?.SetValue(obj, Convert.ChangeType(matchedText, property?.PropertyType));
            }

            return obj;
        }

        public void FillProperty<T>(T obj, int rowIndex, string propertyName)
        {
            if (obj == null)
            {
                throw new ArgumentNullException("Добавляемый объект не существует!");
            }
            if (_config == null)
            {
                throw new Exception("Конфигурация не задана!");
            }

            while (listBox.Items.Count <= rowIndex)
            {
                listBox.Items.Add(_config.LayoutString);
            }

            string processedString = listBox.Items[rowIndex].ToString()!;
            PropertyInfo propertyInfo = obj.GetType().GetProperty(propertyName);

            if (propertyInfo == null)
            {
                throw new ArgumentNullException($"У объекта отсутствует поле {propertyName}");
            }

            object propertyValue = propertyInfo.GetValue(obj);
            processedString = processedString.Replace($"{_config.StartSymbol}{propertyName}{_config.EndSymbol}", propertyValue.ToString());
            listBox.Items[rowIndex] = processedString;
        }

        private string _getSubstring(string startDelimiter, string endDelimiter, string baseString, out int startPosition)
        {
            startPosition = startDelimiter.Length;
            int endPosition = baseString.IndexOf(endDelimiter) - 1;
            endPosition = (endPosition >= startPosition) ? endPosition : (baseString.Length - 1);
            return baseString.Substring(startPosition, endPosition - startPosition + 1);
        }
    }
}
