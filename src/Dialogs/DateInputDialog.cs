using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Utilities.Dialogs
{
    public partial class DateInputDialog : Form
    {
        public DateInputDialog()
        {
            InitializeComponent();
        }

        public DateTime Date { get => monthCalendar1.SelectionEnd; set => monthCalendar1.SelectionStart = value; }

        public static (DialogResult, DateTime) GetDate()
        {
            DateInputDialog dialog = new DateInputDialog();
            return (dialog.ShowDialog(), dialog.Date);
        }
    }
}
