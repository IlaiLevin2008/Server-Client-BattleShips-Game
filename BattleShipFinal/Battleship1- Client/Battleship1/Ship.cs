using System.Drawing;

namespace Battleship1
{
    public class Ship
    {
        public Node list;
        public void AddPosition(Point position)
        {
            if (list == null)
            {
                list = new Node(position);
            }
            else
            {
                Node current = list;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = new Node(position);
            }
        }
        public bool ContainsPosition(Point position)
        {
            Node current = list;
            while (current != null)
            {
                if (current.Position == position)
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }
    }
}