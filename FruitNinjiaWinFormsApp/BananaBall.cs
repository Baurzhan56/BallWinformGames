using Ball.Common;

namespace FruitNinjiaWinFormsApp
{
    public class BananaBall: ShootBall
    {
        private Brush brush = new SolidBrush(Color.Yellow);
        private Brush cuttedBrush = new SolidBrush(Color.Red);
        public bool IsCuttedYellow = false;
        public BananaBall(Form form) : base(form)
        {

        }
        public override void Show()
        {
            if (IsCuttedYellow)
            {
                Draw(cuttedBrush);
            }
            else
            {
                Draw(brush);
            }
        }

    }
}
