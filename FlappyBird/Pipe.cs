using System;
using System.Drawing;

namespace FlappyBird
{
    public class Pipe
    {
        private readonly int groundY;

        public float X { get; private set; }
        public float GapY { get; private set; }      // Boşluğun üst kenarı
        public int Width { get; } = 60;
        public int GapSize { get; } = 150;
        public bool Passed { get; set; }             // Skor bir kez sayılsın diye

        public Pipe(float x, int groundY, Random rnd)
        {
            this.groundY = groundY;
            Reposition(x, rnd);
        }

        public RectangleF TopRect => new RectangleF(X, 0, Width, GapY);
        public RectangleF BottomRect => new RectangleF(X, GapY + GapSize, Width, groundY - (GapY + GapSize));
        public bool IsOffScreen => X + Width < 0;

        public void Update(float speed)
        {
            X -= speed; // Sağdan sola hareket
        }

        // Ekran dışına çıkan engeli sağa yeniden konumlandırır
        public void Reposition(float newX, Random rnd)
        {
            X = newX;
            GapY = rnd.Next(60, groundY - GapSize - 60);
            Passed = false;
        }

        public bool CollidesWith(RectangleF rect)
        {
            return rect.IntersectsWith(TopRect) || rect.IntersectsWith(BottomRect);
        }

        public void Draw(Graphics g)
        {
            DrawPart(g, TopRect, true);
            DrawPart(g, BottomRect, false);
        }

        private static void DrawPart(Graphics g, RectangleF r, bool isTop)
        {
            g.FillRectangle(Brushes.ForestGreen, r);
            g.DrawRectangle(Pens.DarkGreen, r.X, r.Y, r.Width, r.Height);

            float capY = isTop ? r.Bottom - 20 : r.Y;   // Borunun ağız kısmı
            g.FillRectangle(Brushes.LimeGreen, r.X - 4, capY, r.Width + 8, 20);
            g.DrawRectangle(Pens.DarkGreen, r.X - 4, capY, r.Width + 8, 20);
        }
    }
}