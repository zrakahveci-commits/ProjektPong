using System.Reflection.Metadata;

namespace GrossesProjektPong.Models
{
    public class GameEngine
    {
        public Ball Ball { get; set; } = new Ball();

        public Paddle PaddleLeft { get; set; } = new Paddle();
        public Paddle PaddleRight { get; set; } = new Paddle();
        public int ScoreLeft { get; set; }
        public int ScoreRight { get; set; }
        public bool IsGameOver { get; set;  }
        public string? Winner { get; set; } = "";
        public GameSettings? Settings { get; set; } 

        
        public void Reset()
        {
            ScoreLeft = 0;
            ScoreRight = 0;
            IsGameOver = false;
            Winner = null;
            PaddleLeft.PositionX = 20;
            PaddleLeft.PositionY = (GameSettings.FieldHeight - PaddleLeft.Height) / 2;
            PaddleRight.PositionX= GameSettings.FieldWidth - PaddleRight.Width - 20;
            PaddleRight.PositionY = (GameSettings.FieldHeight - PaddleRight.Height) / 2;

        }

        public void ResetBall()
        {

            Ball.PositionX = (GameSettings.FieldWidth - Ball.Width) / 2;
            Ball.PositionY = (GameSettings.FieldHeight - Ball.Height) / 2;
            Ball.SpeedX = Settings.BallStartSpeed;
            Ball.SpeedY = 2;
            if (Random.Shared.Next(2) == 0)
            {
                Ball.SpeedX = -Ball.SpeedX; //nachlinks
            }
        }

        public void CalculateNextStep()
        {
            Ball.PositionX += Ball.SpeedX;
            Ball.PositionY += Ball.SpeedY;

            PaddleLeft.PositionY += PaddleLeft.SpeedY;
            PaddleLeft.PositionY = Math.Clamp(PaddleLeft.PositionY, 0, GameSettings.FieldHeight - PaddleLeft.Height);

            PaddleRight.PositionY += PaddleRight.SpeedY;
            PaddleRight.PositionY = Math.Clamp(PaddleRight.PositionY, 0, GameSettings.FieldHeight - PaddleRight.Height);

        }

        public void CheckHit()
        {

            if (Ball.PositionY <= 0 || Ball.PositionY + Ball.Height >= GameSettings.FieldHeight)
            {
                Ball.SpeedY = -Ball.SpeedY;
            }
            // Kollision mit dem linken Schläger (PaddleLeft)
            if (Ball.PositionX < PaddleLeft.PositionX + PaddleLeft.Width &&
                Ball.PositionX + Ball.Width > PaddleLeft.PositionX &&
                Ball.PositionY < PaddleLeft.PositionY + PaddleLeft.Height &&
                Ball.PositionY + Ball.Height > PaddleLeft.PositionY)
            {
                // Ball prallt nach rechts ab (X-Richtung umkehren)
                Ball.SpeedX = Math.Abs(Ball.SpeedX);
            }

            // Kollision mit dem rechten Schläger (PaddleRight)
            if (Ball.PositionX < PaddleRight.PositionX + PaddleRight.Width &&
                Ball.PositionX + Ball.Width > PaddleRight.PositionX &&
                Ball.PositionY < PaddleRight.PositionY + PaddleRight.Height &&
                Ball.PositionY + Ball.Height > PaddleRight.PositionY)
            {
                // Ball prallt nach links ab (X-Richtung negativ machen)
                Ball.SpeedX = -Math.Abs(Ball.SpeedX);
            }

        }

         public void Score()
        {
            if (Ball.PositionX + Ball.Width < 0)
            {
                ScoreRight++;
                ResetBall();
            }

            if (Ball.PositionX > GameSettings.FieldWidth)
            {
                ScoreLeft++;
                ResetBall();
            }
            if (ScoreLeft >= Settings.MaxScore)
            {
                IsGameOver = true;
                Winner = "Links";
            }



        }
            


    }
}
