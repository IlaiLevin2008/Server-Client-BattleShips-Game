using System;
using System.Drawing;
using System.Windows.Forms;

namespace Battleship1
{
    public class Grid
    {
        Form1 f; // Reference to the main game form
        public Button[,] Buttons { get; set; } // 2D array of buttons representing the grid cells.
        public Ship ShipPositions { get; set; } // Object that tracks ship positions on the grid.
        public int Size { get; set; } // Size of the grid (number of rows and columns).
        public event Action<Point> ButtonClicked; // Event triggered when a grid button is clicked.

        /// <summary>
        /// Constructs the game grid and initializes it on the specified container.
        /// </summary>
        /// <param name="size">The width and height of the grid.</param>
        /// <param name="container">The WinForms control where buttons will be placed.</param>
        public Grid(int size, Control container)
        {
            Size = size;
            Buttons = new Button[Size, Size];
            ShipPositions = new Ship();
            InitializeGrid(container);
        }

        // Checks if all ships have been hit (game is lost).
        public bool Lose()
        {
            int count = 0;
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (Buttons[i, j].BackColor == Color.Red)
                    {
                        count++;
                    }
                }
            }
            return count==18;
        }

        public void ClearGrid()
        {
            for (int x = 0; x < Buttons.GetLength(0); x++)
            {
                for (int y = 0; y < Buttons.GetLength(1); y++)
                {
                    Buttons[x, y].BackColor = Color.LightBlue; // Or whatever your default color is
                    Buttons[x, y].Enabled = true;
                    Buttons[x, y].Text = ""; // Clear any text
                }
            }
        }

        // Creates the buttons and attaches them to the UI container.
        private void InitializeGrid(Control container)
        {
            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    var button = new Button
                    {
                        Size = new Size(30, 30),
                        Location = new Point(30 * col, 30 * row),
                        Tag = new Point(row, col),
                        BackColor = Color.LightBlue
                    }; // Set up the click event.
                    button.Click += (sender, e) =>
                    {
                        Point position = (Point)button.Tag;
                        ButtonClicked?.Invoke(position);
                    };
                    Buttons[row, col] = button;
                    container.Controls.Add(button);
                }
            }
        }

        // Places a ship at the specified position if not already placed there.
        public void PlaceShip(Point position)
        {
            if (!ShipPositions.ContainsPosition(position))
            {
                ShipPositions.AddPosition(position);
                Buttons[position.X, position.Y].BackColor = Color.Gray;
            }
        }

        // Checks if there is a ship at the given position.
        public bool HasShipAt(Point position)
        {
            return ShipPositions.ContainsPosition(position);
        }

        // Checks if adjacent horizontal cells contain ships.
        public bool CheckForShipsX(Point position)
        {
            int x = position.X;
            int y = position.Y;
            Point pos1 = new Point(x - 1, y);
            Point pos2 = new Point(x + 1, y);
            if (ShipPositions.ContainsPosition(pos1) || ShipPositions.ContainsPosition(pos2))
            {
                return true;
            }
            return false;
        }

        // Checks if adjacent vertical cells contain ships.
        public bool CheckForShipsY(Point position)
        {
            int x = position.X;
            int y = position.Y;
            Point pos1 = new Point(x, y - 1);
            Point pos2 = new Point(x, y + 1);
            if (ShipPositions.ContainsPosition(pos1) || ShipPositions.ContainsPosition(pos2))
            {
                return true;
            }
            return false;
        }

        // Disables invalid ship placement buttons around the specified cell.
        public void Disable(Point position)
        {
            int x = position.X;
            int y = position.Y;
            Point pos1 = new Point(x, y - 1);
            Point pos2 = new Point(x, y + 1);
            Point pos3 = new Point(x - 1, y);
            Point pos4 = new Point(x + 1, y);
            // Determine ship orientation based on neighboring ship presence
            if (ShipPositions.ContainsPosition(pos1) || ShipPositions.ContainsPosition(pos2))
            {
                for (int i = 0; i < Size; i++)
                {
                    for (int j = 0; j < Size; j++)
                    {
                        if ((i == pos3.X && j == pos3.Y) || (i == pos4.X && j == pos4.Y))
                            Buttons[i, j].Enabled = false;
                    }
                }
                if (x - 1 >= 0)
                    Buttons[x - 1, y].Enabled = false;
                if (x + 1 <= Size - 1)
                    Buttons[x + 1, y].Enabled = false;
                if (ShipPositions.ContainsPosition(pos1))
                    DisableX(pos1);
                else if (ShipPositions.ContainsPosition(pos2))
                    DisableX(pos2);
            }
            else if (ShipPositions.ContainsPosition(pos3) || ShipPositions.ContainsPosition(pos4))
            {
                for (int i = 0; i < Size; i++)
                {
                    for (int j = 0; j < Size; j++)
                    {
                        if ((i == pos1.X && j == pos1.Y) || (i == pos2.X && j == pos2.Y))
                            Buttons[i, j].Enabled = false;
                    }
                }
                if (y - 1 >= 0)
                    Buttons[x, y - 1].Enabled = false;
                if (y + 1 <= Size - 1)
                    Buttons[x, y + 1].Enabled = false;
                if (ShipPositions.ContainsPosition(pos3))
                    DisableY(pos3);
                else if (ShipPositions.ContainsPosition(pos4))
                    DisableY(pos4);
            }
        }

        // Disables cells above and below the given horizontal ship segment.
        public void DisableY(Point position)
        {
            int x = position.X;
            int y = position.Y;
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if ((i == x && j == y - 1) || (i == x && j == y + 1))
                        Buttons[i, j].Enabled = false;
                }
            }
        }

        // Disables cells to the left and right of the given vertical ship segment.
        public void DisableX(Point position)
        {
            int x = position.X;
            int y = position.Y;
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if ((i == x - 1 && j == y) || (i == x + 1 && j == y))
                        Buttons[i, j].Enabled = false;
                }
            }
        }

        // Enables or disables all buttons in the grid.
        public void IsEnabled(bool b)
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    Buttons[i, j].Enabled = b;
                }
            }
        }

        // Visually marks the specified grid cell as a hit.
        public void MarkHit(Point position)
        {
            Buttons[position.X, position.Y].BackColor = Color.Red; // Mark hit as red
        }

        // Visually marks the specified grid cell as a miss.
        public void MarkMiss(Point position)
        {
            Buttons[position.X, position.Y].BackColor = Color.Black; // Mark miss as black
        }

        // Disables cells beyond the start and end of a placed ship to prevent over-extension.
        public void DisableEnd(Point position, int length)
        {
            int x = position.X;
            int y = position.Y;
            if (!ShipPositions.ContainsPosition(position)) return;
            Point pos1 = new Point(x, y - 1);
            Point pos2 = new Point(x, y + 1);
            Point pos3 = new Point(x - 1, y);
            Point pos4 = new Point(x + 1, y);
            if (ShipPositions.ContainsPosition(pos1))
            {
                if (y + 1 < Buttons.GetLength(1))
                {
                    Buttons[x, y + 1].Enabled = false;
                }
                if (y - length >= 0)
                {
                    Buttons[x, y - length].Enabled = false;
                }
            }
            if (ShipPositions.ContainsPosition(pos2))
            {
                if (y - 1 >= 0)
                {
                    Buttons[x, y - 1].Enabled = false;
                }
                if (y + length < Buttons.GetLength(1))
                {
                    Buttons[x, y + length].Enabled = false;
                }
            }
            if (ShipPositions.ContainsPosition(pos3))
            {
                if (x + 1 < Buttons.GetLength(0))
                {
                    Buttons[x + 1, y].Enabled = false;
                }
                if (x - length >= 0)
                {
                    Buttons[x - length, y].Enabled = false;
                }
            }
            if (ShipPositions.ContainsPosition(pos4))
            {
                if (x - 1 >= 0)
                {
                    Buttons[x - 1, y].Enabled = false;
                }
                if (x + length < Buttons.GetLength(0))
                {
                    Buttons[x + length, y].Enabled = false;
                }
            }
        }
    }
}