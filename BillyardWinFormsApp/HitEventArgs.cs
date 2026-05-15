namespace BillyardWinFormsApp
{
    public partial class BillyardBall
    {
        public class HitEventArgs
        {
            public Side Side;

            public HitEventArgs(Side side)
            {
                Side = side;
            }
        }
    }
}
