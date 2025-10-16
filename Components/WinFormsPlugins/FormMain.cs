using Plugins;
using System.Reflection;

namespace WinFormsPlugins
{
    /// <summary>
    /// Главная форма
    /// </summary>
    public partial class FormMain : Form
    {
        /// <summary>
        /// Плагины
        /// </summary>
        private readonly Dictionary<string, IPluginsConvention> _plugins;

        /// <summary>
        /// Выбранный плагин
        /// </summary>
        private string _selectedPlugin;

        /// <summary>
        /// Конструктор
        /// </summary>
        public FormMain()
        {
            InitializeComponent();

            _plugins = LoadPlugins();
            _selectedPlugin = string.Empty;
        }

        /// <summary>
        /// Загрузка плагинов
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, IPluginsConvention> LoadPlugins()
        {
            var plugins = new Dictionary<string, IPluginsConvention>();
            string pluginsDir = Directory.GetParent(Directory.GetCurrentDirectory())!
                                      .Parent!.Parent!.FullName + "\\plugins";
            string[] dllFiles = Directory.GetFiles(pluginsDir, "*.dll", SearchOption.AllDirectories);

            foreach (string dllFile in dllFiles)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(dllFile);
                    Type[] types = assembly.GetTypes();

                    foreach (var type in types)
                    {
                        if (typeof(IPluginsConvention).IsAssignableFrom(type) && !type.IsInterface)
                        {
                            var plugin = (IPluginsConvention)Activator.CreateInstance(type)!;
                            plugins.Add(plugin.PluginName, plugin);
                            CreateToolStripMenuItem(plugin.PluginName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Unable to load one or more of the requested types
                    Console.WriteLine($"Ошибка при загрузке сборки {dllFile}: {ex.Message}");
                }
            }

            return plugins;
        }

        /// <summary>
        /// Создать ToolStripMenuItem для плагина
        /// </summary>
        /// <param name="pluginName"></param>
        private void CreateToolStripMenuItem(string pluginName)
        {
            var menuItem = new ToolStripMenuItem(pluginName);
            menuItem.Click += (object? sender, EventArgs e) =>
            {
                _selectedPlugin = pluginName;
                IPluginsConvention plugin = _plugins![pluginName];
                UserControl userControl = plugin.GetControl;
                if (userControl != null)
                {
                    panelControl.Controls.Clear();
                    plugin.ReloadData();
                    userControl.Dock = DockStyle.Fill;
                    panelControl.Controls.Add(userControl);
                }
            };
            ControlsStripMenuItem.DropDownItems.Add(menuItem);
        }

        /// <summary>
        /// Обработка нажатия кнопок
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedPlugin) || !_plugins.ContainsKey(_selectedPlugin))
            {
                return;
            }
            if (!e.Control)
            {
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.I:
                    ShowThesaurus();
                    break;
                case Keys.A:
                    AddNewElement();
                    break;
                case Keys.U:
                    UpdateElement();
                    break;
                case Keys.D:
                    DeleteElement();
                    break;
                case Keys.S:
                    CreateSimpleDoc();
                    break;
                case Keys.T:
                    CreateTableDoc();
                    break;
                case Keys.C:
                    CreateChartDoc();
                    break;
            }
        }

        /// <summary>
        /// Отобразить форму для работы со справочником
        /// </summary>
        private void ShowThesaurus()
        {
            _plugins[_selectedPlugin].GetThesaurus()?.Show();
        }

        /// <summary>
        /// Создать элемент
        /// </summary>
        private void AddNewElement()
        {
            var form = _plugins[_selectedPlugin].GetForm(null);
            if (form != null && form.ShowDialog() == DialogResult.OK)
            {
                _plugins[_selectedPlugin].ReloadData();
            }
        }

        /// <summary>
        /// Редактировать элемент
        /// </summary>
        private void UpdateElement()
        {
            var element = _plugins[_selectedPlugin].GetElement;
            if (element == null)
            {
                MessageBox.Show("Нет выбранного элемента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var form = _plugins[_selectedPlugin].GetForm(element);
            if (form != null && form.ShowDialog() == DialogResult.OK)
            {
                _plugins[_selectedPlugin].ReloadData();
            }
        }

        /// <summary>
        /// Удалить элемент
        /// </summary>
        private void DeleteElement()
        {
            var element = _plugins[_selectedPlugin].GetElement;
            if (element == null)
            {
                MessageBox.Show("Нет выбранного элемента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_plugins[_selectedPlugin].DeleteElement(element))
            {
                _plugins[_selectedPlugin].ReloadData();
            }
        }

        /// <summary>
        /// Создать простой документ
        /// </summary>
        private void CreateSimpleDoc()
        {
            using (var dialog = new SaveFileDialog { Filter = "pdf|*.pdf" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = dialog.FileName.ToString();
                    if (_plugins[_selectedPlugin].CreateSimpleDocument(new PluginsConventionSaveDocument() { FileName = fileName }))
                    {
                        MessageBox.Show("Документ сохранен", "Создание документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при создании документа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Создать документ с настраиваемой таблицей
        /// </summary>
        private void CreateTableDoc()
        {
            using (var dialog = new SaveFileDialog { Filter = "xlsx|*.xlsx" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = dialog.FileName.ToString();
                    if (_plugins[_selectedPlugin].CreateTableDocument(new PluginsConventionSaveDocument() { FileName = fileName }))
                    {
                        MessageBox.Show("Документ сохранен", "Создание документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при создании документа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Создать документ с диаграммой
        /// </summary>
        private void CreateChartDoc()
        {
            using (var dialog = new SaveFileDialog { Filter = "docx|*.docx" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = dialog.FileName.ToString();
                    if (_plugins[_selectedPlugin].CreateChartDocument(new PluginsConventionSaveDocument() { FileName = fileName }))
                    {
                        MessageBox.Show("Документ сохранен", "Создание документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при создании документа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Отобразить форму для работы со справочником
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ThesaurusToolStripMenuItem_Click(object sender, EventArgs e) => ShowThesaurus();

        /// <summary>
        /// Создать элемент
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AddElementToolStripMenuItem_Click(object sender, EventArgs e) => AddNewElement();

        /// <summary>
        /// Редактировать элемент
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdElementToolStripMenuItem_Click(object sender, EventArgs e) => UpdateElement();

        /// <summary>
        /// Удалить элемент
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DelElementToolStripMenuItem_Click(object sender, EventArgs e) => DeleteElement();

        /// <summary>
        /// Создать простой документ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SimpleDocToolStripMenuItem_Click(object sender, EventArgs e) => CreateSimpleDoc();

        /// <summary>
        /// Создать документ с настраиваемой таблицей
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TableDocToolStripMenuItem_Click(object sender, EventArgs e) => CreateTableDoc();

        /// <summary>
        /// Создать документ с диаграммой
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ChartDocToolStripMenuItem_Click(object sender, EventArgs e) => CreateChartDoc();
    }
}
