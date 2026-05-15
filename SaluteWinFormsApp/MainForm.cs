using Ball.Common;
using Timer = System.Windows.Forms.Timer;

namespace SaluteWinFormsApp
{
    public partial class MainForm : Form
    {
        Timer CreateBallTimer;
        List<ShootBall> balls = new();

        public MainForm()
        {

            InitializeComponent();
            DoubleBuffered = true;
            CreateBallTimer = new Timer();
            CreateBallTimer.Interval = 3000;
            CreateBallTimer.Tick += CreateBallTimer_Tick;
            CreateBallTimer.Start();
        }

        private void CreateBallTimer_Tick(object? sender, EventArgs e)
        {
            for (int i = 0; i < 5; i++)
            {
                var ball = new ShootBall(this);
                balls.Add(ball);
                ball.Start();

                Timer ballTimer = new Timer();
                ballTimer.Interval = 20;
                ballTimer.Tag = ball;
                ballTimer.Tick += BallsTimer_Tick;
                ballTimer.Start();
            }
        }


        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            var random = new Random();
            var count = random.Next(5, 11);
            for (int i = 0; i < count; i++)
            {
                var salut = new SaluteBall(this, e.X, e.Y);
                salut.Start();
            }
        }

        private void BallsTimer_Tick(object sender, EventArgs e)
        {
            Timer timer = (Timer)sender!;
            ShootBall ball = (ShootBall)timer.Tag!;

            if (ball.GetTheHighestPoint())
            {
                var XandY = ball.GetCoordinate();
                for (int i = 0; i < 3; i++)
                {
                    var salut2 = new SaluteBall(this, Convert.ToInt32(XandY[0]), Convert.ToInt32(XandY[1]));
                    salut2.Start();
                }
                timer.Stop();
                timer.Dispose();

                balls.Remove(ball);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
