using System;
using System.Windows.Forms;

namespace Utilities.Extensions
{
    public static class TreeviewHelpers
    {
        public static TreeNode FindNodeByPath(this TreeView treeView, string path)
        {
            string[] parts = path.Split('\\');
            TreeNode currentNode = null;

            foreach (string part in parts)
            {
                if (currentNode == null)
                {
                    currentNode = FindNode(treeView.Nodes, part);
                }
                else
                {
                    currentNode = FindNode(currentNode.Nodes, part);
                }

                if (currentNode == null)
                {
                    return null;
                }
            }

            return currentNode;
        }

        private static TreeNode FindNode(TreeNodeCollection nodes, string text)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Text == text)
                {
                    return node;
                }
            }

            return null;
        }
    }
}