using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models
{
    public class ConfigButton
    {
        public int Index {  get; set; }
        public string Tooltip {  get; set; }
        public string FilePath   { get; set; }
        public List<ConfigSnippet> Snippets { get; set; }
    }
}
