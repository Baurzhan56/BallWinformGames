namespace BillyardWinFormsApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 10; i++)
            {
                var ball = new BillyardBall(this);
                ball.OnHited += Ball_OnHited;
                ball.Start();
            }
        }

        private void Ball_OnHited(object? sender, BillyardBall.HitEventArgs e)
        {
            switch(e.Side)
            {
                case BillyardBall.Side.Left:
                    LeftLabel.Text = (Convert.ToInt32(LeftLabel.Text) + 1).ToString();
                    break;
                case BillyardBall.Side.Right:
                    RightLabel.Text = (Convert.ToInt32(RightLabel.Text) + 1).ToString();
                    break;
                case BillyardBall.Side.Top:
                    TopLabel.Text = (Convert.ToInt32(TopLabel.Text) + 1).ToString();
                    break;
                case BillyardBall.Side.Bottom:
                    BottomLabel.Text = (Convert.ToInt32(BottomLabel.Text) + 1).ToString();
                    break;

            }
        }
    }
}
