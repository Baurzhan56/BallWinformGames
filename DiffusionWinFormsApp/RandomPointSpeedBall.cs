using Ball.Common;
using System.Security.Cryptography.Xml;

namespace DiffusionWinFormsApp
{
        public class RandomPointSpeedBall : MoveBall
        {
            Brush brush;
            int xHalf;
            public Color color {  get; set; }


            public event EventHandler<HitEventArgs> OnHitted;
            public event EventHandler<RandomPointSpeedBall> Collision;

        public static void OnCollision(RandomPointSpeedBall ball1, RandomPointSpeedBall ball2)
        {
            float dx = ball2.x - ball1.x;
            float dy = ball2.y - ball1.y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);
            float overlap = (ball1.radius + ball2.radius) - distance;

            if (distance > 0)
            {
                float nx = dx / distance;
                float ny = dy / distance;

                ball1.x -= (int)(nx * overlap / 2);
                ball1.y -= (int)(ny * overlap / 2);
                ball2.x += (int)(nx * overlap / 2);
                ball2.y += (int)(ny * overlap / 2);
            }

            var speed1x = ball1.vx;
            var speed1y = ball1.vy;
            ball1.vx = ball2.vx;
            ball1.vy = ball2.vy;
            ball2.vx = speed1x;
            ball2.vy = speed1y;
        }
        public static bool IsCollided(RandomPointSpeedBall ball1, RandomPointSpeedBall ball2)
            {
                float dx = ball2.x - ball1.x;
                float dy = ball2.y - ball1.y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                float minDistance = ball1.radius + ball2.radius;
                return distance < minDistance;
            }

        public void SetRandomDirection()
        {
            Random rand = new Random();

            vx = rand.Next(-8, 9);
            vy = rand.Next(-8, 9);

            if (vx == 0 && vy == 0)
            {
                vx = rand.Next(3, 8);
                vy = rand.Next(3, 8);
            }
        }
        public RandomPointSpeedBall(Form form, Color color) : base(form)
            {
                this.color = color;
                if (color == Color.Red)
                {
                    MakeRed();
                }
                else
                {
                    MakeBlue();
                }
               
            }

        public static bool IsEnd(Form form, List<RandomPointSpeedBall> balls)
        {
            var countBlue = 0;
            var countRed = 0;
            foreach (var ball in balls)
            {
                if (ball.x > 0 && ball.x < form.ClientSize.Width / 2)
                {
                    if (ball.color == Color.Red)
                    {
                        countRed++;
                    }
                    if (ball.color == Color.Blue)
                    {
                        countBlue++;
                    }
                }
            }
            return (countBlue == 5 && countRed == 5);
        }

        protected override void Go()
            {
                base.Go();
                if (x <= LeftSide())
                {
                    x += radius;
                    vx = -vx;
                    OnHitted?.Invoke(this, new HitEventArgs(Side.Left));
                }

                if (x >= RightSide())
                {
                    x -= radius;
                    vx = -vx;
                OnHitted?.Invoke(this, new HitEventArgs(Side.Right));
            }

            if (y >= DownSide())
                {
                    y -= radius;
                    vy = -vy;
                OnHitted?.Invoke(this, new HitEventArgs(Side.Bottom));
                }

                if (y <= TopSide())
                {
                    y += radius;
                    vy = -vy;
                    OnHitted?.Invoke(this, new HitEventArgs(Side.Top));
                }
            }
            public void MakeRed()
            {
                brush = new SolidBrush(Color.Red);
            }

            public void MakeBlue()
            {
                brush = new SolidBrush(Color.Blue);
            }
            public override void Show()
            {
                Draw(brush);
            }
        }
}