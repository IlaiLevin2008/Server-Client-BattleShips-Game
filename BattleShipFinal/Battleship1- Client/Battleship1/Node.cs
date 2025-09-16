using System.Drawing;
namespace Battleship1
{
    public class Node
    {
        public Point Position { get; set; } // Grid position of the node
        public Node Next { get; set; } // Reference to the next node (used for linked ships)
        public Node(Point position)
        {
            Position = position;
            Next = null;
        }
    }
}