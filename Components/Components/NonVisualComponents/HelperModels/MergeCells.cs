using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Components.NonVisualComponents.HelperModels
{
    public class MergeCells
    {
        public string Header;

        public int[] Indexes;

        public MergeCells(string header, int[] indexes)
        {
            Header = header;
            Indexes = indexes;
        }
    }
}
