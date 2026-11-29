using System;
using System.Collections.Generic;
using System.IO;

namespace FlappyBird
{
    public class GameManager
    {
        public Bird Bird { get; set; }
        public List<Pipe> Pipes { get; set; }
        public GameState State { get; set; }
        public int Score { get; set; }
        public int HighScore { get; set; }
        public float Speed { get; set; }
        public int Level { get; set; }
        public int Width { get; set; }
        public int GroundY { get; set; }

        private Random rnd = new Random();
        private int pipeSpacing = 220;
        private string fileName = "highscore.txt";

        public GameManager(int width, int height)
        {
            Width = width;
            GroundY = height - 80;
            Bird = new Bird(80, GroundY / 2);
            Pipes = new List<Pipe>();
            HighScore = LoadHighScore();
            Reset();
        }

        public void Reset()
        {
            Bird.Reset();
            Pipes.Clear();

            for (int i = 0; i < 3; i++)
            {
                Pipes.Add(new Pipe(Width + 50 + i * pipeSpacing, GroundY, rnd));
            }

            Score = 0;
            Speed = 4;
            Level = 1;
            State = GameState.Ready;
        }

        public void Flap()
        {
            if (State == GameState.Ready)
            {
                State = GameState.Playing;
            }

            if (State == GameState.Playing)
            {
                Bird.Flap();
            }
        }

        public void Update()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            Bird.Update();

            for (int i = 0; i < Pipes.Count; i++)
            {
                Pipe pipe = Pipes[i];
                pipe.Move(Speed);

                // Engel geçildiyse skor artar
                if (pipe.Passed == false && pipe.X + pipe.Width < Bird.X)
                {
                    pipe.Passed = true;
                    Score++;

                    // Her 5 skorda seviye ve hız artar
                    if (Score % 5 == 0)
                    {
                        Level++;
                        Speed = Speed + 0.5f;
                    }
                }

                // Ekrandan çıkan engel en sağa taşınır
                if (pipe.IsOffScreen())
                {
                    pipe.Reposition(FindRightmostX() + pipeSpacing, rnd);
                }
            }

            if (CheckCollision())
            {
                EndGame();
            }
        }

        private float FindRightmostX()
        {
            float max = 0;
            for (int i = 0; i < Pipes.Count; i++)
            {
                if (Pipes[i].X > max)
                {
                    max = Pipes[i].X;
                }
            }
            return max;
        }

        private bool CheckCollision()
        {
            // Zemine çarpma
            if (Bird.Y + Bird.Size >= GroundY)
            {
                return true;
            }

            // Engele çarpma
            for (int i = 0; i < Pipes.Count; i++)
            {
                if (Pipes[i].CollidesWith(Bird.GetBounds()))
                {
                    return true;
                }
            }
            return false;
        }

        private void EndGame()
        {
            State = GameState.GameOver;

            if (Score > HighScore)
            {
                HighScore = Score;
                SaveHighScore();
            }
        }

        private int LoadHighScore()
        {
            try
            {
                if (File.Exists(fileName))
                {
                    string text = File.ReadAllText(fileName);
                    return int.Parse(text);
                }
            }
            catch (Exception)
            {
                // Dosya okunamazsa rekor 0 kabul edilir
            }
            return 0;
        }

        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(fileName, HighScore.ToString());
            }
            catch (Exception)
            {
                // Dosyaya yazılamazsa oyun devam eder
            }
        }
    }
}