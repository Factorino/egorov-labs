using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Components.VisualComponents.Exceptions
{
    public class NullPatternException : Exception
    {
        public NullPatternException() { }

        public NullPatternException(string message) : base(message) { }
    }
}
