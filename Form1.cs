using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PacmanPRNG {
    public partial class Form1 : Form {
        private int[,] mapa;
        private bool[,] pepitas;
        private Player pacman;
        private List<Ghost> ghosts;
        private Timer gameTimer;
        private int cellSize = 16; // Tamaño más pequeño para 64x64
        private int dx = 0, dy = 0;
        private int score = 0;

        public Form1() {
            // InitializeComponent(); // No se usa diseñador, así que se comenta
            this.DoubleBuffered = true;

            // Mapa tipo Pac-Man clásico (28x31)
            int[,] mapaBase = new int[20, 28] {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,0,1,1,1,1,0,1,1,1,1,0,1,1,0,1,1,1,1,0,1,1,1,1,0,1,0,1},
                {1,0,1,1,1,1,0,1,1,1,1,0,1,1,0,1,1,1,1,0,1,1,1,1,0,1,0,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,0,1,1,1,0,1,1,0,1,1,1,1,1,1,1,1,1,0,1,1,0,1,1,1,0,1,1},
                {1,0,0,0,0,0,0,1,0,0,0,0,1,1,0,0,0,0,0,1,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,0,1,1,1,1,1,0,1,1,0,1,1,1,1,1,0,1,1,1,1,1,1,1},
                {0,0,0,0,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1,0,0,0,0,0,0},
                {1,1,1,1,1,0,1,0,1,1,1,0,1,1,0,1,1,1,0,1,0,1,1,1,1,1,1,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,0,1,1,1,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,1,1,1,1,0,1},
                {1,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,0,1,0,1,1,1,1,1,1,1,1,1,0,1,0,1,1,1,1,1,1,1},
                {0,0,0,0,0,1,0,0,0,1,0,0,0,0,0,0,0,1,0,0,0,1,0,0,0,0,0,0},
                {1,1,1,1,0,1,1,1,0,1,1,1,1,1,1,1,1,1,0,1,1,1,0,1,1,1,1,1},
                {1,0,0,1,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,1,0,0,0,1},
                {1,0,1,1,1,1,1,1,1,1,1,0,1,1,0,1,1,1,1,1,1,1,1,1,1,1,0,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            };

            int rows = mapaBase.GetLength(0);
            int cols = mapaBase.GetLength(1);
            cellSize = 24; // Ajuste visual para ventana grande
            mapa = new int[rows, cols];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    mapa[y, x] = mapaBase[y, x];

            // Inicializar pepitas en todas las casillas libres
            pepitas = new bool[rows, cols];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    pepitas[y, x] = (mapa[y, x] == 0);

            this.Width = cols * cellSize + 16;
            this.Height = rows * cellSize + 39;
            // InitializeComponent(); // No se usa diseñador, así que se comenta
            this.DoubleBuffered = true;


            // Mapa tipo Pac-Man clásico (28x31)
            int[,] mapaBase = new int[20, 28] {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,0,1,1,1,1,0,1,1,1,1,0,1,1,0,1,1,1,1,0,1,1,1,1,0,1,0,1},
                {1,0,1,1,1,1,0,1,1,1,1,0,1,1,0,1,1,1,1,0,1,1,1,1,0,1,0,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,0,1,1,1,0,1,1,0,1,1,1,1,1,1,1,1,1,0,1,1,0,1,1,1,0,1,1},
                {1,0,0,0,0,0,0,1,0,0,0,0,1,1,0,0,0,0,0,1,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,0,1,1,1,1,1,0,1,1,0,1,1,1,1,1,0,1,1,1,1,1,1,1},
                {0,0,0,0,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1,0,0,0,0,0,0},
                {1,1,1,1,1,0,1,0,1,1,1,0,1,1,0,1,1,1,0,1,0,1,1,1,1,1,1,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,0,1,1,1,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,1,1,1,1,0,1},
                {1,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,0,1,0,1,1,1,1,1,1,1,1,1,0,1,0,1,1,1,1,1,1,1},
                {0,0,0,0,0,1,0,0,0,1,0,0,0,0,0,0,0,1,0,0,0,1,0,0,0,0,0,0},
                {1,1,1,1,0,1,1,1,0,1,1,1,1,1,1,1,1,1,0,1,1,1,0,1,1,1,1,1},
                {1,0,0,1,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,1,0,0,0,1},
                {1,0,1,1,1,1,1,1,1,1,1,0,1,1,0,1,1,1,1,1,1,1,1,1,1,1,0,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            };

            int rows = mapaBase.GetLength(0);
            int cols = mapaBase.GetLength(1);
            cellSize = 24; // Ajuste visual para ventana grande
            mapa = new int[rows, cols];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    mapa[y, x] = mapaBase[y, x];

            this.Width = cols * cellSize + 16;
            this.Height = rows * cellSize + 39;

            this.Width = cols * cellSize + 16;
            this.Height = rows * cellSize + 39;

            pacman = new Player(1, 1);

            ghosts = new List<Ghost>();
            ghosts.Add(new Ghost(26, 18, 13)); // Fantasma aleatorio (esquina inferior derecha)
            ghosts.Add(new ChaserGhost(26, 1, 21, pacman)); // Fantasma perseguidor (esquina superior derecha)
            ghosts.Add(new PatrolGhost(1, 18, 33)); // Fantasma patrulla (esquina inferior izquierda)
            ghosts.Add(new EvadeGhost(14, 10, 55, pacman)); // Fantasma evasor (centro)

            gameTimer = new Timer();
            gameTimer.Interval = 100; // Más rápido para tablero grande
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            this.KeyDown += Form1_KeyDown;
        }

    private void Form1_KeyDown(object? sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Up) { dx = 0; dy = -1; }
            if (e.KeyCode == Keys.Down) { dx = 0; dy = 1; }
            if (e.KeyCode == Keys.Left) { dx = -1; dy = 0; }
            if (e.KeyCode == Keys.Right) { dx = 1; dy = 0; }
        }

    private void GameLoop(object? sender, EventArgs e) {
            pacman.Move(dx, dy, mapa);
            // Comer pepita
            if (pepitas[pacman.Y, pacman.X]) {
                pepitas[pacman.Y, pacman.X] = false;
                score += 10;
            }

            foreach (var ghost in ghosts)
                ghost.Move(mapa);

            foreach (var ghost in ghosts)
            {
                if (pacman.X == ghost.X && pacman.Y == ghost.Y)
                {
                    gameTimer.Stop();
                    MessageBox.Show($"¡Pac-Man atrapado!\nPuntaje: {score}");
                    break;
                }
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e) {
            Graphics g = e.Graphics;

            for (int y = 0; y < mapa.GetLength(0); y++) {
                for (int x = 0; x < mapa.GetLength(1); x++) {
                    if (mapa[y, x] == 1)
                        g.FillRectangle(Brushes.Blue, x * cellSize, y * cellSize, cellSize, cellSize);
                    else {
                        g.FillRectangle(Brushes.Black, x * cellSize, y * cellSize, cellSize, cellSize);
                        // Dibujar pepita
                        if (pepitas[y, x])
                            g.FillEllipse(Brushes.White, x * cellSize + cellSize / 3, y * cellSize + cellSize / 3, cellSize / 3, cellSize / 3);
                    }
                }
            }

            pacman.Draw(g, cellSize);
            foreach (var ghost in ghosts)
                ghost.Draw(g, cellSize);
        }
    }
}
