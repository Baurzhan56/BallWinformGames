using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ball.Common
{
    public class ShootBall : MoveBall
    {
        private float g = 0.2f;
        private int SplitDistance = 20;
        public Timer timerDelay;
        public ShootBall(Form form) : base(form)
        {
            radius = 25;
            vy = -10;
            vx = random.Next(-3, 3);
            x = random.Next(100, form.ClientSize.Width-100);
            y = form.ClientSize.Height;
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

        protected override void Go()
        {
            base.Go();
            vy += g;
        }

        public bool GetTheHighestPoint()
        {
            if (vy >= 0)
            {
                Stop();
                return true;
            }
            return false;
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
