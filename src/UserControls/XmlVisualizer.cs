using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

using Utilities.Extensions;

using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace Utilities.UserControls
{
    public partial class XmlVisualizer : UserControl
    {
        public XmlVisualizer()
        {
            InitializeComponent();
        }
        XDocument _document;

        public XDocument Document
        {
            get => _document; 
            set
            {
                _document = value;
                PopulateUi();
            }
        }

        public string Path { get; protected set; }

        public bool IncludeAttributesInTree { get; set; } = false;

        public XElement SelectedNode {  get; protected set; }

        public bool CheckBoxes { get => tvNodes.CheckBoxes; set => tvNodes.CheckBoxes = value; }

        public List<string> CheckedPaths
        {
            get
            {
                List<string> values = new List<string>();
                foreach (TreeNode node in tvNodes.Nodes)
                {
                    if (node.Checked)
                    {
                        values.Add(node.FullPath);
                    }
                    var childPaths = GetCheckedChildren(node);
                    if (childPaths.Any())
                    {
                        values.AddRange(childPaths);
                    }
                }
                return values;
            }
        }

        public dynamic GetSelectedXmlNode(string path)
        {
            tvNodes.SelectedNode = tvNodes.FindNodeByPath(path);
            if (tvNodes.SelectedNode == null)
            {
                MessageBox.Show("No element exist for the given path.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            tvNodes.SelectedNode.EnsureVisible();
            return tvNodes.SelectedNode.Tag;
        }

        private List<string> GetCheckedChildren(TreeNode parentNode)
        {
            List<string> values = new List<string>();
            foreach (TreeNode node in parentNode.Nodes)
            {
                if (node.Checked)
                {
                    values.Add(node.FullPath);
                }
                var childPaths = GetCheckedChildren(node);
                if (childPaths.Any())
                {
                    values.AddRange(childPaths);
                }
            }
            return values;

        }

        private void PopulateUi()
        {
            if (_document != null)
            {
                BuildTree();
            }
        }

        private void BuildTree()
        {
            tvNodes.Nodes.Clear();
            var docNode = _document.Root;
            var newNode = tvNodes.Nodes.Add(docNode.Name.LocalName);
            if (IncludeAttributesInTree)
            {
                foreach (var attribute in docNode.Attributes())
                {
                    var attributeNode = newNode.Nodes.Add(attribute.Name.LocalName);
                    attributeNode.Tag = attribute;
                }
            }
            newNode.Tag = docNode;
            foreach (var node in docNode.Elements())
            {
                BuildTree(newNode, node);
            }
            if (tvNodes.Nodes.Count > 0)
                tvNodes.Nodes[0].Expand();
        }

        private void BuildTree(TreeNode parent, XElement node)
        {
            string nodeText;
            switch (node.Name.LocalName.ToLower())
            {
                case "add":
                case "section":
                case "state":
                case "action":
                case "configuration":
                case "actionsegment":
                case "report":
                    nodeText = $"{node.Name} {node.FirstAttribute.Name}=\"{node.FirstAttribute.Value}\"";
                    break;
                default:
                    nodeText = node.Name.LocalName;
                    break;
            }
            var newNode = parent.Nodes.Add(nodeText);
            newNode.Tag = node;

            if (IncludeAttributesInTree)
            {
                foreach (var attribute in node.Attributes())
                {
                    var attributeNode = newNode.Nodes.Add(attribute.Name.LocalName);
                    attributeNode.Tag = attribute;
                }
            }

            foreach (var node2 in node.Elements())
            {
                BuildTree(newNode, node2);
            }
        }

        private void tvNodes_AfterSelect(object sender, TreeViewEventArgs e)
        {
            fctxtbCode.Text = e.Node.Tag.ToString();
            Path = e.Node.FullPath;
            SelectedNode = e.Node.Tag as XElement;
        }
    }
}
