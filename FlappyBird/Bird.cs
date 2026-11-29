using System.Drawing;

namespace FlappyBird
{
    public class Bird
    {
        private readonly float startX;
        private readonly float startY;

        public float X { get; private set; }
        public float Y { get; private set; }
        public int Size { get; } = 30;
        public float Velocity { get; private set; }
        public float Gravity { get; set; } = 0.5f;
        public float JumpForce { get; set; } = -8f;
        public float MaxFallSpeed { get; set; } = 10f;

        public Bird(float x, float y)
        {
            startX = x;
            startY = y;
            Reset();
        }

        // Çarpışma kutusu (kenarlardan biraz küçültülmüş, daha adil oynanış için)
        public RectangleF Bounds => new RectangleF(X + 3, Y + 3, Size - 6, Size - 6);

        public void Reset()
        {
            X = startX;
            Y = startY;
            Velocity = 0;
        }

        public void Flap()
        {
            Velocity = JumpForce;
        }

        // Her timer tick'inde yer çekimi uygulanır
        public void Update()
        {
            Velocity += Gravity;
            if (Velocity > MaxFallSpeed) Velocity = MaxFallSpeed;
            Y += Velocity;

            if (Y < 0) // Ekranın üstünden çıkmasın
            {
                Y = 0;
                Velocity = 0;
            }
        }

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Gold, X, Y, Size, Size);                 // gövde
            g.DrawEllipse(Pens.DarkOrange, X, Y, Size, Size);
            g.FillEllipse(Brushes.White, X + 17, Y + 6, 9, 9);             // göz
            g.FillEllipse(Brushes.Black, X + 21, Y + 9, 4, 4);             // göz bebeği
            g.FillPolygon(Brushes.OrangeRed, new[]                          // gaga
            {
                new PointF(X + Size - 2, Y + 14),
                new PointF(X + Size + 8, Y + 18),
                new PointF(X + Size - 2, Y + 22)
            });
        }
    }
}