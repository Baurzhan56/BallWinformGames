using Ball.Common;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace AngryBirdsWinFormsApp
{
    public partial class MainForm : Form
    {
        System.Windows.Forms.Timer ballTracking;
        private int _steps = 100;
        private int _initialX = 100;
        private int _initialY;
        List<BirdBall> bird = new();
        bool IsDragging = false;
        List<FlyingDirectionBall> directionBalls = new();
        List<AimBall> chickens = new();
        List<SaluteBall> cores = new();
        System.Windows.Forms.Timer ExplosionLasting;
        System.Windows.Forms.Timer Trajectory;
        int score = 0;
        private static Random random = new Random();
        public event EventHandler<int> ScoreChanged;
        
        public MainForm()
        {
            InitializeComponent();
            this.Paint += GameForm_Paint;
            this.DoubleBuffered = true;
            _initialY = ClientSize.Height - 100;
            this.ScoreChanged += Main_ScoreChanged;
        }

        private void Main_ScoreChanged(object? sender, int e)
        {
            AddScore(e);
            ScoreLabel.Text = score.ToString();
        }
        private void AddScore(int point)
        {
            score += point;
        }

        private void GameForm_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle skyRect = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height - 100);
            using (LinearGradientBrush skyBrush = new LinearGradientBrush(skyRect, Color.SkyBlue, Color.DeepSkyBlue, LinearGradientMode.Vertical))
            {
                g.FillRectangle(skyBrush, skyRect);
            }

            Rectangle lawnRect = new Rectangle(0, this.ClientSize.Height - 100, this.ClientSize.Width, this.Height);
            using (SolidBrush lawnBrush = new SolidBrush(Color.ForestGreen))
            {
                g.FillRectangle(lawnBrush, lawnRect);
            }
            using (Pen borderPen = new Pen(Color.Black, 1))
            {
                g.DrawLine(borderPen, 0, this.ClientSize.Height - 100, this.ClientSize.Width, this.ClientSize.Height - 100);
            }
            using (Pen grassPen = new Pen(Color.LimeGreen, 1))
            {
                Random rand = new Random();
                for (int i = 0; i < this.ClientSize.Width; i += 10)
                {
                    int height = rand.Next(5, 15);
                    g.DrawLine(grassPen, i, ClientSize.Height - 100, i - 3, this.ClientSize.Height - 100 - height);
                }
            }
            using (Pen woodPen = new Pen(Color.SaddleBrown, 8))
            {
                g.DrawLine(woodPen, _initialX, _initialY, _initialX, _initialY - 80);
            }
            using (Pen woodPen = new Pen(Color.SaddleBrown, 6))
            {
                g.DrawLine(woodPen, _initialX, _initialY - 80, _initialX - 25, _initialY - 100);
                g.DrawLine(woodPen, _initialX, _initialY - 80, _initialX + 25, _initialY - 100);
            }
            using (Pen rubberPen = new Pen(Color.DarkRed, 3))
            {
                g.DrawLine(rubberPen, _initialX - 25, _initialY - 100, _initialX + 25, _initialY - 100);
            }
            using (SolidBrush pocketBrush = new SolidBrush(Color.Brown))
            {
                g.FillEllipse(pocketBrush, _initialX - 6, _initialY - 103, 12, 8);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Trajectory = new System.Windows.Forms.Timer();
            Trajectory.Interval = 10;
            Trajectory.Tick += Trajectory_Tick;
            ballTracking = new System.Windows.Forms.Timer();
            ballTracking.Interval = 10;
            ballTracking.Tick += BallTracking_Tick;
            ballTracking.Tick += CheckCollision_Tick;
            System.Windows.Forms.Timer grassTimer = new System.Windows.Forms.Timer();
            grassTimer.Interval = 200;
            grassTimer.Tick += (s, e) =>
            {
                this.Invalidate();
            };
            grassTimer.Start();
            ExplosionLasting = new System.Windows.Forms.Timer();
            ExplosionLasting.Interval = 700;
            ExplosionLasting.Tick += ExplosionStop_Tick;
            RespawnAll();
            for (int i = 0; i < _steps; i++)
            {
                var ball = new FlyingDirectionBall(this);
                directionBalls.Add(ball);
            }
        }

        private void Trajectory_Tick(object? sender, EventArgs e)
        {
            foreach (var ball in directionBalls)
            {
                ball.Show();
            }
        }

        private void CheckCollision_Tick(object? sender, EventArgs e)
        {
            if(bird.Count == 0)
            {
                return;
            }
            foreach(var ball in  bird)
            {
                foreach(var ball2 in chickens)
                {
                    var ballCoordinate = ball2.GetCoordinate();
                    var ballX = ballCoordinate[0];
                    var ballY = ballCoordinate[1];
                    if (ball.CheckCollision(ball2))
                    {
                        if (ball2.IsMovable())
                        {
                            ScoreChanged?.Invoke(this, ball2.Point);
                        }
                        ball2.Stop();
                        ExplosionLasting.Start();
                        for (int i = 0; i < 5; i++)
                        {
                            var salute = new SaluteBall(this, (int)ballX, (int)ballY, 1);
                            cores.Add(salute);
                            salute.Start();
                        }
                    }

                }
            }
            DeleteHittedChickens();
        }

        private void DeleteHittedChickens()
        {
            for (int i = 0; i < chickens.Count; i++)
            {
                if(!chickens[i].IsMovable())
                {
                    chickens.RemoveAt(i);
                }
            }
        }

        private void ExplosionStop_Tick(object? sender, EventArgs e)
        {
            ExplosionLasting.Stop();
            foreach(var ball in cores)
            {
                ball.Stop();
            }
            cores.Clear();

        }

        private void BallTracking_Tick(object? sender, EventArgs e)
        {
            foreach(var ball in bird)
            {
                if(!ball.OnForm())
                {
                    RespawnAll();
                    break;
                }
                if(!ball.IsMovable())
                {
                    ballTracking.Stop();
                    RespawnAll();
                    break;
                }
            }
        }

        private void RespawnAll()
        {
            RespawnBird();
            RespawnTargets();
        }

        private void RespawnBird()
        {
            if (bird.Count > 0)
            {
                bird.Clear();
            }
            var ball = new BirdBall(this);
            bird.Add(ball);
            ball.Start();
            ballTracking.Start();
        }

        private void RespawnTargets()
        {
            if(chickens.Count > 0)
            {
                foreach( var chicken in chickens)
                {
                    chicken.Stop();
                }
                chickens.Clear();
            }
            for (int i = 0; i < 4; i++)
            {
                var target = new AimBall(this, random.Next(0, 4));
                target.Start();
                chickens.Add(target);
            }
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            foreach (var ball in bird)
            {
                if (ball.IsClicked(e.X, e.Y))
                {
                    IsDragging = true;
                }
                Invalidate();
            }
        }

        private void MainForm_MouseUp(object sender, MouseEventArgs e)
        {
            IsDragging = false;
            foreach (var ball in bird)
            {
                ball.Launch(e.X, e.Y);
            }
            Trajectory.Enabled = false;
            foreach (var ballTrajectory in directionBalls)
            {
                ballTrajectory.InitDefaults();
            }
            Invalidate();
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            foreach (var ball in bird)
            {
                if (IsDragging)
                {
                    ball.Moving(e.X, e.Y);
                    var speedLaunch = ball.CalculateTension(e.X, e.Y);
                    DrawDirection(e.X, e.Y, speedLaunch.vx, speedLaunch.vy);
                    Trajectory.Enabled = true;
                }
                Invalidate();
            }
        }

        private void DrawDirection(float x, float y, float vx, float vy)
        {
            for(int step = 0; step < _steps; step++)
            {
                directionBalls[step].SimulateTrajectory(x, y, step, vx, vy);
                if (y >= _initialY) break;
            }
        }

    }
}
