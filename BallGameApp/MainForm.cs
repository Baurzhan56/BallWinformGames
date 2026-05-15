using Ball.Common;

namespace BallGameApp
{
    public partial class MainForm : Form
    {
        List<RandomMoveBall> moveBalls = new List<RandomMoveBall>();
        PointBall pointBall;
        int quantityBalls = 10;

        public MainForm()
        {
            InitializeComponent();
        }

        private void StopBalls_Click(object sender, EventArgs e)
        {
            var countBalls = 0;
            for (int i = 0; i < quantityBalls; i++)
            {
                moveBalls[i].Stop();
            }
            foreach (RandomMoveBall moveBall in moveBalls)
            {
                if (moveBall.OnForm())
                {
                    countBalls++;
                }
            }
            MessageBox.Show(countBalls + " шариков поймано.");
            StopBalls.Enabled = false;
        }


        private void CreateBalls_Click(object sender, EventArgs e)
        {
            StopBalls.Enabled = true;
            if (moveBalls.Count > 0)
            {
                foreach (var ball in moveBalls)
                {
                    ball.Stop();
                    ball.Clear();
                    ball.Dispose();
                }
                moveBalls.Clear();
            }

            for (int i = 0; i < quantityBalls; i++)
            {
                var moveBall = new RandomMoveBall(this);
                moveBalls.Add(moveBall);
                moveBall.Start();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            StopBalls.Enabled = false;
        }
    }
}
