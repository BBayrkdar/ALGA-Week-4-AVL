using System;

namespace ALGA
{
    public class Node
    {
        public int number;

        public Node left, right;

        public Node(int number)
        {
            this.number = number;
        }

        public Node rotateLeft()
        {
            if (right == null) return this;
            Node pivot = right;
            Node beta = pivot.left;
            pivot.left = this;
            this.right = beta;
            return pivot;
        }

        public Node rotateRight()
        {
            if (left == null) return this;
            Node pivot = left;
            Node beta = pivot.right;
            pivot.right = this;
            this.left = beta;
            return pivot;
        }

        public void prettyprint(String firstPrefix, String prefix)
        {
            Console.WriteLine(firstPrefix + number);

            if (right == null)
            {
                Console.WriteLine(prefix + "├── .");
            }
            else
            {
                right.prettyprint(prefix + "├── ", prefix + "|   ");
            }

            if (left == null)
            {
                Console.WriteLine(prefix + "└── .");
            }
            else
            {
                left.prettyprint(prefix + "└── ", prefix + "    ");
            }
        }

        public Node Insert(int value)
        {
            if (value < number)
            {
                if (left == null) left = new Node(value);
                else left = left.Insert(value);
            }
            else
            {
                if (right == null) right = new Node(value);
                else right = right.Insert(value);
            }

            return Rebalance();
        }

        private Node Rebalance()
        {
            int hl = Depth(left);
            int hr = Depth(right);
            int bf = hl - hr; // balance factor

            // Links te zwaar
            if (bf > 1)
            {
                // check LR of LL (bij gelijk ook LL)
                int hLL = Depth(left?.left);
                int hLR = Depth(left?.right);
                if (hLR > hLL) left = left.rotateLeft();
                return rotateRight();
            }

            // Rechts te zwaar
            if (bf < -1)
            {
                // check RL of RR (bij gelijk ook RR)
                int hRL = Depth(right?.left);
                int hRR = Depth(right?.right);
                if (hRL > hRR) right = right.rotateRight();
                return rotateLeft();
            }

            // Al in balans
            return this;
        }

        // Depth / Height of Tree
        private static int Depth(Node n)
        {
            if (n == null) return 0;
            int hl = Depth(n.left);
            int hr = Depth(n.right);
            return 1 + (hl > hr ? hl : hr);
        }

    }
}
