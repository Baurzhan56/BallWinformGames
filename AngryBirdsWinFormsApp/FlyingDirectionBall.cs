using Ball.Common;
using System.Windows.Forms;

namespace AngryBirdsWinFormsApp
{
    public class FlyingDirectionBall:Ball.Common.Ball
    {
        float fixedPointX = 100;
        float fixedPointY;
        float g = 0.07f;
        public FlyingDirectionBall(Form form) : base(form) 
        {
            radius = 5;
            x = fixedPointX;
            y = fixedPointY = form.ClientSize.Height - 200;
        }

        public void SimulateTrajectory(float X, float Y, int step, float birdVx, float birdVy)
        {
            for(int i = 0; i < step; i++)
            {
                if (step == 0)
                {
                    x = X; y = Y;
                }
                else
                {
                    birdVy += g;
                    x += birdVx*0.1f;
                    y += birdVy * 0.1f;
                }
                this.x = x;
                this.y = y;
            }
        }

        public void InitDefaults()
        {
            x = fixedPointX;
            y = fixedPointY;
        }

        public override void Show()
        {
            Brush brush = new SolidBrush(Color.White);
            Draw(brush);
        }
    }
}
