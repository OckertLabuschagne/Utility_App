using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models
{
    public class StringEventArgs
    {
        public StringEventArgs() { }

        public StringEventArgs(string value) 
        {
            Value = value;
        }

        public string Value { get; set; }
    }
}
