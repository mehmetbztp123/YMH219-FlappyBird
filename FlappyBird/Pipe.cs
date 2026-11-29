using System;
using System.Drawing;

namespace FlappyBird
{
    public class Pipe
    {
        public float X { get; set; }
        public float GapY { get; set; }
        public int Width { get; set; }
        public int GapSize { get; set; }
        public bool Passed { get; set; }

        private int groundY;

        public Pipe(float x, int groundY, Random rnd)
        {
            this.groundY = groundY;
            Width = 60;
            GapSize = 150;
            Reposition(x, rnd);
        }

        public void Move(float speed)
        {
            X = X - speed;
        }

        public bool IsOffScreen()
        {
            return X + Width < 0;
        }

        public void Reposition(float newX, Random rnd)
        {
            X = newX;
            GapY = rnd.Next(60, groundY - GapSize - 60);
            Passed = false;
        }

        public RectangleF GetTopRect()
        {
            return new RectangleF(X, 0, Width, GapY);
        }

        public RectangleF GetBottomRect()
        {
            float bottomY = GapY + GapSize;
            return new RectangleF(X, bottomY, Width, groundY - bottomY);
        }

        public bool CollidesWith(RectangleF birdRect)
        {
            if (birdRect.IntersectsWith(GetTopRect()))
            {
                return true;
            }
            if (birdRect.IntersectsWith(GetBottomRect()))
            {
                return true;
            }
            return false;
        }

        public void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Green, GetTopRect());
            g.FillRectangle(Brushes.Green, GetBottomRect());
        }
    }
}