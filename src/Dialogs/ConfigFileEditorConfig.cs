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
    public partial class ConfigFileEditorConfig : Form
    {
        public ConfigFileEditorConfig()
        {
            InitializeComponent();
        }

        public string RepositoryPath
        {
            get => uicRepositoryPath.Value; 
            set => uicRepositoryPath.Value = value;
        }
        public string SVNBaseUri
        {
            get => uicSVNURI.Value;
            set => uicSVNURI.Value = value;
        }
        public string SVNComment
        {
            get => uicSVNComment.Value;
            set => uicSVNComment.Value = value;
        }
        public string SVNUserName
        {
            get => uicSVNUserName.Value;
            set => uicSVNUserName.Value = value;
        }
        public string SvnPassword
        {
            get => uicSVNPassword.Value;
            set => uicSVNPassword.Value = value;
        }
    }
}
