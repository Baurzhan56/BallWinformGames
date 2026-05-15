using Ball.Common;
using System.Windows.Forms;

namespace BallGameApp
{
    public class RandomMoveBall : MoveBall
    {
        public RandomMoveBall(Form form) : base(form)
        {
            vx = random.Next(-5, 5);
            vy = random.Next(-5, 5);
        }
    }
}
