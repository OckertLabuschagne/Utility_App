using GraphQL.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities.Models;

namespace Utilities.Dialogs
{
    public partial class SharedVariables : Form
    {
        public SharedVariables()
        {
            InitializeComponent();
        }

        ContainerForm _parent;
        bool _donotLoadVariables = false;
        protected override void OnLoad(EventArgs e)
        {
            if (_donotLoadVariables)
                return;
            if (MdiParent != null)
                _parent = MdiParent as ContainerForm;
            if(_parent != null)
                LoadVariables();
        }

        private void LoadVariables()
        {
            dgvParameters.Rows.Clear();
            if (_parent.Variables != null)
            {
                foreach (var variable in _parent.Variables)
                {
                    dgvParameters.Rows.Add(variable.Name, variable.Remember, variable.Value);
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            foreach(DataGridViewRow row in dgvParameters.Rows)
            {
                if(row.IsNewRow) { continue; }
                var variable = new SharedVariable(row);
                if(_parent.Variables.Any(v => v.Name == variable.Name))
                {
                    _parent.Variables.Remove(_parent.Variables.First(v => v.Name == variable.Name));
                }
                _parent.Variables.Add(variable);
            }

            Properties.Settings.Default.Variables = JsonSerializer.Serialize(_parent.Variables.Where(v => v.Remember).ToList());
            Properties.Settings.Default.Save();
            this.Close();
        }

        public static void AddVariable(ContainerForm parent, object value, string name = null)
        {
            var dialog = new SharedVariables()
            {
                _parent = parent
            };
            dialog.LoadVariables();
            dialog._donotLoadVariables = true;
            int row = dialog.dgvParameters.Rows.Add(name, false, value);
            dialog.dgvParameters.CurrentCell = dialog.dgvParameters[0, row];
            dialog.ShowDialog();
            dialog._donotLoadVariables = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
