using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins
{
    /// <summary>
    /// Класс для передачи данных в методы создания документов
    /// </summary>
    public class PluginsConventionSaveDocument
    {
        /// <summary>
        /// Путь к файлу
        /// </summary>
        public string FileName { get; set; } = string.Empty;
    }
}
