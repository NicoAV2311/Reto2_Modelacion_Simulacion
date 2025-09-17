using System.Drawing;

namespace PacmanPRNG {
    public class Player {
        public int X { get; set; }
        public int Y { get; set; }

        public Player(int x, int y) {
            X = x;
            Y = y;
        }

        public void Move(int dx, int dy, int[,] mapa) {
            int newX = X + dx;
            int newY = Y + dy;

            if (mapa[newY, newX] != 1) { // 1 = pared
                X = newX;
                Y = newY;
            }
        }

        public void Draw(Graphics g, int cellSize) {
            g.FillEllipse(Brushes.Yellow, X * cellSize, Y * cellSize, cellSize, cellSize);
        }
    }
}
