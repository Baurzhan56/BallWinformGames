using Ball.Common;
using System.Windows.Forms;

namespace Ball.Common
{
    public class RandomSizeAndPointBall:RandomPointBall
    {
        public RandomSizeAndPointBall(Form form) : base(form)
        {
            radius = random.Next(10, 40);
        }
    }
}
