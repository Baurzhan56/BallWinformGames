using System;
using System.Windows.Forms;

namespace Ball.Common
{
    public class MoveBall : RandomPointBall
    {

        public static event Action OnTimerTick;
        private Timer timer = new();
        int SplitDistance = 10;
        public bool TouchEdge = false;
        public bool lockedScoreTouch = true;
        public MoveBall(Form form) : base(form)
        {
            timer.Interval = 10;
            timer.Tick += Timer_Tick;
            timer.Tick += BallIsOut;
            timer.Tick += (s, e) => OnTimerTick?.Invoke();
        }

        private void BallIsOut(object? sender, EventArgs e)
        {
            if (!lockedScoreTouch)
            {
                if (x >= RightSide())
                {
                    TouchEdge = true;
                    lockedScoreTouch = true;
                }
                if (x <= LeftSide())
                {
                    TouchEdge = true;
                    lockedScoreTouch = true;
                }
                if (y >= DownSide())
                {
                    TouchEdge = true;
                    lockedScoreTouch = true;
                }
            }
        }

        public bool IsMovable()
        {
            return timer.Enabled;
        }
        private void Timer_Tick(object? sender, EventArgs e)
        {
            Move();
        }

        public void Start()
        {
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
        }

        public void Dispose()
        {
            timer.Dispose();
        }

        public bool CheckAndSplitBalls(bool IsSplit, float Px, float Py)
        {
            if (!IsSplit)
            {
                return false;
            }
            var check = CheckBallMouse(Px, Py);
            return check;
        }

        public bool CheckBallMouse(float Px, float Py)
        {
            float dx = Px - x;
            float dy = Py - y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);
            if (distance < radius && distance > SplitDistance)
            {
                return true;
            }
            return false;
        }

        public void SlowDown()
        {
            vx = vx / 2;
            vy = vy / 2;
            timer.Interval = 150;
        }

        public void SpeedUp()
        {
            vx = vx * 2;
            vy = vy * 2;
            timer.Interval = 15;
        }

    }
}
