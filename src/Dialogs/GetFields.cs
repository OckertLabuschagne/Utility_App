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
    public partial class GetFields : Form
    {
        bool checkAll = false,
            itemChecked = false;
        public GetFields()
        {
            InitializeComponent();
        }

        public static List<string> SelectFields(List<string> availableFields, string caption = "Select the fields of the object you want to query")
        {
            var fields = new List<string>();
            if (availableFields == null) { return fields; }
            var dialog = new GetFields();
            dialog.clbAvialableFields.Items.Clear();
            dialog.clbAvialableFields.Items.AddRange(availableFields.ToArray());
            dialog.label1.Text = caption;
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                fields.AddRange(dialog.clbAvialableFields.CheckedItems.Cast<string>());
            }
            return fields;
        }

        private void cbxCheckAll_CheckedChanged(object sender, EventArgs e)
        {

            if (!itemChecked)
            {
                checkAll = true;
                for (int i = 0; i < clbAvialableFields.Items.Count; i++)
                {
                    clbAvialableFields.SetItemChecked(i, cbxCheckAll.Checked);
                }
                checkAll = false;
            }
        }

        private void clbAvialableFields_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (!checkAll)
            {
                itemChecked = true;
                cbxCheckAll.CheckState = CheckState.Indeterminate;
                itemChecked = false;
            }
        }
    }
}
