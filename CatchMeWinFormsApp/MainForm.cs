using BallGameApp;

namespace CatchMeWinFormsApp
{
    public partial class MainForm : Form
    {
        private List<RandomMoveBall> moveBalls;

        private int countBalls = 0;
        public MainForm()
        {
            InitializeComponent();
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            CreateButton.Enabled = false;
            ClearButton.Enabled = true;

            moveBalls = new List<RandomMoveBall>();
            for (int i = 0; i < 5; i++)
            {
                var moveBall = new RandomMoveBall(this);
                moveBalls.Add(moveBall);
                moveBall.Start();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ClearButton.Enabled = false;
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (moveBalls != null)
            {

                foreach (var ball in moveBalls)
                {
                    if (ball.IsMovable() && ball.Contains(e.X, e.Y))
                    {
                        ball.Stop();
                        countBalls++;
                    }
                    countBallLabel.Text = countBalls.ToString();
                }
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearButton.Enabled = false;
            if (moveBalls != null)
            {
                foreach (var ball in moveBalls)
                {
                    ball.Stop();
                }
                moveBalls.Clear();
            }

            countBalls = 0;
            countBallLabel.Text = "0";

            this.Invalidate();
            CreateButton.Enabled = true;
        }
    }
}
