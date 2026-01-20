using System.Collections.Generic;
using System.Windows.Forms;
using Utilities.Models;

namespace Utilities.Dialogs
{
    public partial class VariablePasteDialog : Form
    {
        public VariablePasteDialog()
        {
            InitializeComponent();
        }

        public void SetVariables(List<SharedVariable> variables)
        {
            lvVariables.Items.Clear();
            foreach(var variable in variables)
            {
                var item = lvVariables.Items.Add(variable.Name);
                item.SubItems.Add(variable.Value.ToString());
                item.Tag = variable;
            }
        }

        public SharedVariable SelectedItem => lvVariables.SelectedItems[0].Tag as SharedVariable;

        public static SharedVariable GetVariable(List<SharedVariable> variables)
        {
            var dialog = new VariablePasteDialog();
            dialog.SetVariables(variables);
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                return dialog.SelectedItem;
            }
            return null;
        }
    }
}
