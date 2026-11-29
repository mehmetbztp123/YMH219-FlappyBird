using System.Drawing;

namespace FlappyBird
{
    public class Bird
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Size { get; set; }
        public float Velocity { get; set; }
        public float Gravity { get; set; }
        public float JumpForce { get; set; }

        private float startY;

        public Bird(float x, float y)
        {
            X = x;
            startY = y;
            Size = 30;
            Gravity = 0.5f;
            JumpForce = -8f;
            Reset();
        }

        public void Reset()
        {
            Y = startY;
            Velocity = 0;
        }

        public void Flap()
        {
            Velocity = JumpForce;
        }

        public void Update()
        {
            // Yer çekimi: hız her adımda biraz artar
            Velocity = Velocity + Gravity;
            if (Velocity > 10)
            {
                Velocity = 10;
            }

            Y = Y + Velocity;

            // Ekranın üstünden çıkmasın
            if (Y < 0)
            {
                Y = 0;
                Velocity = 0;
            }
        }

        public RectangleF GetBounds()
        {
            return new RectangleF(X, Y, Size, Size);
        }

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Gold, X, Y, Size, Size);
            g.FillEllipse(Brushes.Black, X + 20, Y + 8, 5, 5); // göz
        }
    }
}