using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        GameManager game;
        System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        Button btnNewGame = new Button();
        Font bigFont = new Font("Arial", 24, FontStyle.Bold);
        Font normalFont = new Font("Arial", 12, FontStyle.Bold);

        public Form1()
        {
            InitializeComponent();

            this.Text = "YMH219 - Flappy Bird";
            this.ClientSize = new Size(400, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.DoubleBuffered = true;  // titremeyi önler
            this.KeyPreview = true;      // tuşları önce form yakalar

            game = new GameManager(400, 600);

            // Yeni Oyun butonu
            btnNewGame.Text = "Yeni Oyun";
            btnNewGame.Size = new Size(120, 40);
            btnNewGame.Location = new Point(140, 380);
            btnNewGame.Visible = false;
            btnNewGame.TabStop = false;
            btnNewGame.Click += btnNewGame_Click;
            this.Controls.Add(btnNewGame);

            // Oyun döngüsü
            gameTimer.Interval = 20;
            gameTimer.Tick += gameTimer_Tick;
            gameTimer.Start();

            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            game.Update();

            if (game.State == GameState.GameOver)
            {
                btnNewGame.Visible = true;
            }
            else
            {
                btnNewGame.Visible = false;
            }

            this.Invalidate(); // ekranı yeniden çizdirir
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                game.Flap();
            }
            else if (e.KeyCode == Keys.R)
            {
                NewGame();
            }
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            NewGame();
        }

        private void NewGame()
        {
            game.Reset();
            btnNewGame.Visible = false;
            this.Focus();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Gökyüzü
            g.Clear(Color.SkyBlue);

            // Engeller
            for (int i = 0; i < game.Pipes.Count; i++)
            {
                game.Pipes[i].Draw(g);
            }

            // Zemin
            g.FillRectangle(Brushes.SandyBrown, 0, game.GroundY, 400, 80);

            // Kuş
            game.Bird.Draw(g);

            // Skor ve bilgiler
            DrawCenterText(g, game.Score.ToString(), bigFont, Brushes.White, 30);
            string info = "Seviye: " + game.Level + "   Hız: " + game.Speed + "   Rekor: " + game.HighScore;
            g.DrawString(info, normalFont, Brushes.Black, 10, game.GroundY + 20);
            g.DrawString("SPACE: Zıpla   R: Yeniden Başlat", normalFont, Brushes.Black, 10, game.GroundY + 45);

            if (game.State == GameState.Ready)
            {
                DrawCenterText(g, "FLAPPY BIRD", bigFont, Brushes.Yellow, 150);
                DrawCenterText(g, "Başlamak için SPACE'e bas", normalFont, Brushes.White, 210);
            }
            else if (game.State == GameState.GameOver)
            {
                g.FillRectangle(Brushes.DimGray, 50, 170, 300, 260);
                DrawCenterText(g, "GAME OVER", bigFont, Brushes.Red, 190);
                DrawCenterText(g, "Skor: " + game.Score, normalFont, Brushes.White, 250);
                DrawCenterText(g, "Rekor: " + game.HighScore, normalFont, Brushes.White, 280);
            }
        }

        private void DrawCenterText(Graphics g, string text, Font font, Brush brush, float y)
        {
            SizeF size = g.MeasureString(text, font);
            float x = (400 - size.Width) / 2;
            g.DrawString(text, font, brush, x, y);
        }
    }
}