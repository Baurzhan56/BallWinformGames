using System.Net.NetworkInformation;
using Ball.Common;
namespace FruitNinjiaWinFormsApp
{
    public class MouseTailBall: Ball.Common.Ball
    {
        Brush brush = new SolidBrush(Color.Black);
        public MouseTailBall(Form form, float x, float y) : base(form)
        {
            this.x = x;
            this.y = y;
            radius = 5;
        }

        public override void Show()
        { 
            Draw(brush);
        }
    }
}
