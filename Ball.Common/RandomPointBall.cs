using System.Windows.Forms;

namespace Ball.Common
{
    public class RandomPointBall : Ball
    {
        public RandomPointBall(Form form) : base(form)
        {
            x = random.Next(LeftSide(), RightSide());
            y = random.Next(TopSide(), DownSide());
        }
    }
}
