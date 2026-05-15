using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ball.Common
{
    public class SaluteBall : MoveBall
    {
        private float g = 0.2f;
        Brush brush = new SolidBrush(Color.FromArgb(240,240,240));
        public Timer timerDelay;

        public SaluteBall(Form form, int x, int y) : base(form)
        {
            radius = 15;
            this.x = x;
            this.y = y;
            vy = (-Math.Abs(random.Next(6, 10)));
            vx = random.Next(-5, 5);
            brush = ChangeColor();
            lockedScoreTouch = true;
            timerDelay = new Timer();
            timerDelay.Interval = 600;
            timerDelay.Tick += TimerDelay_Tick;
            timerDelay.Start();
        }

        public void TimerDelay_Tick(object? sender, EventArgs e)
        {
            timerDelay.Stop();
            lockedScoreTouch = false;
        }

        public SaluteBall(Form form, int x, int y, int lessSize) : base(form)
        {
            if(lessSize == 2)
            {
                brush = ChangeColor();
            }
            else
            {
                brush = new SolidBrush(Color.White);
            }
            radius = 2;
            this.x = x;
            this.y = y;
            vy = (-Math.Abs(random.Next(3, 10)));
            vx = random.Next(-8, 8);
        }

        protected override void Go()
        {
            base.Go();
            vy += g;
        }

        private static Brush ChangeColor()
        {
            var red = random.Next(10, 240);
            var green = random.Next(60, 240);
            var blue = random.Next(20, 240);
            return new SolidBrush(Color.FromArgb(red, green, blue));
        }

        public override void Show()
        {
            Draw(brush);
        }

        public float[] GetCoordinate()
        {
            var coordinate = new float[2];
            coordinate[0] = x;
            coordinate[1] = y;
            return coordinate;

        }
    }
}
