using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Utilities.Models
{
    public class SharedVariable
    {
        public SharedVariable() { }
        public SharedVariable(DataGridViewRow row) 
        {
            Name = row.Cells[0].Value as string;
            Value = row.Cells[2].Value;
            Remember = (bool)row.Cells[1].Value;
        }
        public string Name { get; set; }   
        public object Value { get; set; }
        public bool Remember { get; set; }
    }
}
