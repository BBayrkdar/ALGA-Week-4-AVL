using System;

namespace ALGA
{
    public class AVLTree
    {
        public Node root;

        public void insert(int number)
        {
            if (root == null) {
                root = new Node(number);
                return;
            }
            root = root.Insert(number);
        }

        public bool isBalanced()
        {
            return IsBalanced(root, out _);
        }

        private bool IsBalanced(Node n, out int height)
        {
            if (n == null) { height = 0; return true; }

            bool lb = IsBalanced(n.left, out int hl);
            if (!lb) { height = 0; return false; }
            bool rb = IsBalanced(n.right, out int hr);
            if (!rb) { height = 0; return false; }

            height = 1 + Math.Max(hl, hr);
            return Math.Abs(hl - hr) <= 1;
        }

        public void prettyprint()
        {
            if (root != null)
            {
                root.prettyprint("→", " ");
            }
        }
    }
}
