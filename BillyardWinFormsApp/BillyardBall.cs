using Ball.Common;

namespace BillyardWinFormsApp
{
    public partial class BillyardBall : MoveBall
    {
        public event EventHandler<HitEventArgs> OnHited;
        public BillyardBall(Form form) : base(form)
        {
        }

        protected override void Go()
        {
            base.Go();
            if (x <= LeftSide())
            {
                vx = -vx;
                OnHited.Invoke(this, new HitEventArgs(Side.Left));
            }

            if (x >= RightSide())
            {
                vx = -vx;

                OnHited.Invoke(this, new HitEventArgs(Side.Right));
            }

            if (y <= TopSide())
            {
                vy = -vy;

                OnHited.Invoke(this, new HitEventArgs(Side.Top));
            }

            if (y >= DownSide())
            {
                vy = -vy;

                OnHited.Invoke(this, new HitEventArgs(Side.Bottom));
            }
        }
    }
}
