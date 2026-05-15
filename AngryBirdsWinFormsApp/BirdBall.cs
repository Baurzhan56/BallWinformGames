using Ball.Common;
using System.Drawing;

namespace AngryBirdsWinFormsApp
{
    public class BirdBall : MoveBall
    {
        float g = 0.2f;
        Form form;
        float fixedPointX = 100;
        float fixedPointY;
        bool IsReleased = false;

        public BirdBall(Form form) : base(form)
        {
            y = fixedPointY = form.ClientSize.Height - 200 ;
            x = fixedPointX;
            vx = 0;
            vy = 0;
            this.form = form;
        }

        public override void Show()
        {
            Brush brush = new SolidBrush(Color.Black);
            Draw(brush);
        }
        public bool CheckCollision(AimBall ball)
        {
            var ballCoordinate = ball.GetCoordinate();
            var ballX = ballCoordinate[0];
            var ballY = ballCoordinate[1];
            var ballRadius = ball.GetRadius();
            double distance = Math.Sqrt(Math.Pow(ballX - x, 2) + Math.Pow(ballY - y, 2));
            return distance <= (radius + ballRadius);
        }

        public override void Clear()
        {
            Brush skybrush = new SolidBrush(Color.DeepSkyBlue);
            Draw(skybrush);
        }
        protected override void Go()
        {
            if (!IsReleased) return;
            x += vx;
            y += vy;
            vy += g;
            if (y >= form.ClientSize.Height - 100-radius)
            {
                y = form.ClientSize.Height - 100 - radius - 10;
                vy = -vy / 3 * 2;
                if (vx > 0)
                {
                    vx -= g;
                }
                if (vx <= 0)
                {
                    Stop();
                    IsReleased = false;
                }
            }
        }

        public bool IsClicked(float X, float Y)
        {
            if (X <= (x + radius) && Y <= (y + radius))
            {
                return true;
            }
            return false;
        }

        public void Launch(float X, float Y)
        {
            var force = CalculateTension(X,Y);
            vx = force.vx;
            vy = force.vy;

            IsReleased = true;
            Start();
        }

        public (float vx, float vy) CalculateTension(float X, float Y)
        {
            var distance = Math.Abs(fixedPointX - X);
            vx = (X <= fixedPointX ? distance : -distance) * 0.1f;


            var distanceY = Math.Abs(fixedPointY - Y);
            vy = (Y <= fixedPointX ? distanceY : -distanceY) * 0.1f;
            return (vx, vy);
        }

        public void Moving(float X, float Y)
        {
            x = Math.Max(0, Math.Min(200, X));
            y = Math.Max(form.ClientSize.Height - 300, Math.Min(form.ClientSize.Height - 105 , Y));
        }
        
        public override bool OnForm()
        {
            return x >= LeftSide()-200 && y >= TopSide() && x <= RightSide() && y <= DownSide();

        }
    }

}
