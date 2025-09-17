using System;
using System.Drawing;

namespace PacmanPRNG {
    public class Ghost {
        protected PRNG rng;
        public int X { get; set; }
        public int Y { get; set; }

        public Ghost(int x, int y, int seed) {
            X = x;
            Y = y;
            rng = new PRNG(seed);
        }

        public virtual void Move(int[,] mapa) {
            int r = rng.Next() % 4;
            int newX = X, newY = Y;

            if (r == 0) newY--; // arriba
            if (r == 1) newY++; // abajo
            if (r == 2) newX--; // izquierda
            if (r == 3) newX++; // derecha

            if (mapa[newY, newX] != 1) {
                X = newX;
                Y = newY;
            }
        }

        public virtual void Draw(Graphics g, int cellSize) {
            g.FillEllipse(Brushes.Red, X * cellSize, Y * cellSize, cellSize, cellSize);
        }
    }

    // Fantasma que persigue a Pacman
    public class ChaserGhost : Ghost {
        private Player pacman;
        public ChaserGhost(int x, int y, int seed, Player pacman) : base(x, y, seed) {
            this.pacman = pacman;
        }
        public override void Move(int[,] mapa) {
            int dx = pacman.X - X;
            int dy = pacman.Y - Y;
            int stepX = dx == 0 ? 0 : dx / Math.Abs(dx);
            int stepY = dy == 0 ? 0 : dy / Math.Abs(dy);
            int newX = X, newY = Y;
            if (Math.Abs(dx) > Math.Abs(dy)) newX += stepX;
            else newY += stepY;
            if (mapa[newY, newX] != 1) { X = newX; Y = newY; }
            else base.Move(mapa);
        }
    }

    // Fantasma que patrulla horizontalmente
    public class PatrolGhost : Ghost {
        private int dir = 1;
        public PatrolGhost(int x, int y, int seed) : base(x, y, seed) { }
        public override void Move(int[,] mapa) {
            int newX = X + dir;
            if (mapa[Y, newX] != 1) X = newX;
            else dir = -dir;
        }
    }

    // Fantasma que evade a Pacman
    public class EvadeGhost : Ghost {
        private Player pacman;
        public EvadeGhost(int x, int y, int seed, Player pacman) : base(x, y, seed) {
            this.pacman = pacman;
        }
        public override void Move(int[,] mapa) {
            int dx = X - pacman.X;
            int dy = Y - pacman.Y;
            int stepX = dx == 0 ? 0 : dx / Math.Abs(dx);
            int stepY = dy == 0 ? 0 : dy / Math.Abs(dy);
            int newX = X, newY = Y;
            if (Math.Abs(dx) > Math.Abs(dy)) newX += stepX;
            else newY += stepY;
            if (mapa[newY, newX] != 1) { X = newX; Y = newY; }
            else base.Move(mapa);
        }
    }
}
