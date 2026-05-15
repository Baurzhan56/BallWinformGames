using Ball.Common;
using BallGameApp;

namespace DiffusionWinFormsApp
{
    public partial class MainForm : Form
    {
        System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        List<RandomPointSpeedBall> balls = new();
        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 10; i++)
            {

                var ball = new RandomPointSpeedBall(this, Color.Blue);
                ball.OnHitted += Ball_OnHitted;
                ball.MakeBlue();
                balls.Add(ball);
            }
            for (int i = 0; i < 10; i++)
            {
                var ball = new RandomPointSpeedBall(this, Color.Red);
                ball.OnHitted += Ball_OnHitted;
                ball.MakeRed();
                balls.Add(ball);
            }
            gameTimer.Interval = 16;
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {

            this.Invalidate();


            for (int i = 0; i < balls.Count; i++)
            {
                balls[i].Move();
            }


            for (int i = 0; i < balls.Count; i++)
            {
                for (int j = i + 1; j < balls.Count; j++)
                {
                    if (RandomPointSpeedBall.IsCollided(balls[i], balls[j]))
                    {
                        RandomPointSpeedBall.OnCollision(balls[i], balls[j]);
                    }
                }
            }

            if (RandomPointSpeedBall.IsEnd(this, balls))
            {
                gameTimer.Stop();
                foreach (var ball in balls)
                {
                    ball.Stop();
                }
                MessageBox.Show("Игра закончена.");
            }
        }


        private void Ball_OnHitted(object? sender, HitEventArgs e)
        {
            switch (e.side)
            {
                case Side.Left:
                    leftLabel.Text = (Convert.ToInt32(leftLabel.Text) + 1).ToString();
                    break;
                case Side.Right:
                    rightLabel.Text = (Convert.ToInt32(rightLabel.Text) + 1).ToString();
                    break;
            }
        }


        private void MainForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (gameTimer.Enabled)
            {
                gameTimer.Stop();
                foreach (var ball in balls)
                {
                    ball.Stop();
                }
            }
            else
            {
                foreach (var ball in balls)
                {
                    ball.SetRandomDirection();
                    ball.Start();
                }
                gameTimer.Start();
            }
        }

        private void TimerEnd_Tick(object sender, EventArgs e)
        {

        }
    }
}
