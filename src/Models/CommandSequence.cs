using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models
{
    public class CommandSequence
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public SortedList<int, Command> Commands { get; set; }
        public Dictionary<string, Dictionary<string, string>> Parameters { get; set; }
    }
}
