using System.Drawing;
using System.Windows.Forms;
namespace Ball.Common
{
    public class AimBall : MoveBall
    {
        float coordinateX;
        float coordinateY;
        Brush brush;
        public int Point {  get; set; }
        public AimBall(Form form, int point) : base(form)
        {
            coordinateX = form.ClientSize.Width / 2;
            coordinateY = form.ClientSize.Height / 2;
            x = random.Next((int)coordinateX, form.ClientSize.Width);
            y = random.Next((int)coordinateY, form.ClientSize.Height - 100);
            
            vx = 0;
            vy = 0;
            switch (point)
            {
                case 0:
                    {
                        radius = 20;
                        Point = 25;
                        brush = new SolidBrush(Color.Black);
                    }
                    ; break;
                case 1:
                    {
                        radius = 15;
                        Point = 35;
                        brush = new SolidBrush(Color.Gray);
                    }
                    ; break;
                case 2:
                    {
                        radius = 12;
                        Point = 50;
                        brush = new SolidBrush(Color.Yellow);
                    }
                    ; break;
                case 3:
                    {
                        radius = 7;
                        Point = 75;
                        brush = new SolidBrush(Color.Gold);
                    }
                    ; break;
            }
            
        }

        public override void Show()
        {
            Draw(brush);
        }

        public int GetRadius()
        {
            return radius;
        }

        public float[] GetCoordinate()
        {
            var coordinate = new float[2];
            coordinate[0] = x;
            coordinate[1] = y;
            return coordinate;
        }
    }
}
