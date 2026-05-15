using System;
using System.Drawing;
using System.Windows.Forms;


namespace Ball.Common
{
    public class Ball
    {
        Brush myBrush = new SolidBrush(Color.FromArgb(240, 240, 240));
        private Form form;
        protected float vx = 5;
        protected float vy = -5;
        protected float x = 150;
        protected float y = 150;
        protected int radius = 15;
        protected static Random random = new Random();
        public Ball(Form form)
        {
            this.form = form;
        }
        public virtual void Show()
        {
            var brush = Brushes.Aqua;
            Draw(brush);
        }

        public int LeftSide() 
        {
            return radius;
        }
        public int RightSide()
        {
            return form.ClientSize.Width - radius;
        }
        public int TopSide()
        {
            return radius;
        }
        public int DownSide()
        {
            return form.ClientSize.Height - radius;
        }
        public virtual bool OnForm()
        {
            return x >= LeftSide() && y >= TopSide() && x <= RightSide() && y <= DownSide();
            
        }
        protected virtual void Go()
        {
            x += vx;
            y += vy;
        }

        public virtual void Clear()
        {
            Draw(myBrush);
        }

        public  void Move()
        {
            Clear();
            Go();
            Show();
        }

        public bool Contains(int pointX, int pointY)
        {
            var radius = this.radius / 2;
            var centerX = x + radius;
            var centerY = y + radius;
            return (centerX - pointX) * (centerX - pointX) + (centerY - pointY) * (centerY - pointY) <= radius * radius;
        }

        public void Draw(Brush brush)
        {
            var graphics = form.CreateGraphics();
            var rectangle = new RectangleF(x - radius, y - radius, 2 * radius, 2 * radius);
            graphics.FillEllipse(brush, rectangle);
        }

    }
}
