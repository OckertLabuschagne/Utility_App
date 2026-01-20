using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Utilities.Dialogs
{
    public partial class XmlViewer : Form
    {
        public XmlViewer()
        {
            InitializeComponent();
        }

        public XDocument Document
        {
            get => xmlVisualizer1.Document;
            set => xmlVisualizer1.Document = value;
        }

        public string Path { get => xmlVisualizer1.Path; }
    }
}
