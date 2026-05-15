using Ball.Common;

namespace FruitNinjiaWinFormsApp
{
    public class BombaBall : ShootBall
    {
        public BombaBall(Form form) : base(form)
        {
        }

        public override void Show()
        {
            var brush = Brushes.Black;
            Draw(brush);
        }
    }
}
