using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Models
{
    public class ConfigSnippet
    {
        public int Button { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Code { get; set; }
        public SnippetAction Action { get; set; }
    }

    public enum SnippetAction
    {
        AddChild,
        InsertAfter,
        Replace,
        Delete,
    }
}
