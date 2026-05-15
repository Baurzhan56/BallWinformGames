using Ball.Common;
using Timer = System.Windows.Forms.Timer;

namespace FruitNinjiaWinFormsApp
{
    public partial class MainForm : Form
    {

        List<ShootBall> balls = new();
        List<SaluteBall> splittedBalls = new();
        List<SaluteBall> lastSecondBalls = new();
        List<BombaBall> bombaBalls = new();
        List<BananaBall> bananaBalls = new();
        List<BananaBall> nonActiveBalls = new();
        List<MouseTailBall> tailBalls = new();
        Timer cooldownTimer;
        Timer gameTimer;
        Timer scoreTimer;
        Timer flashTimer;
        Timer slowMotion;
        Timer fastMotion;
        private bool IsGameStopped = false;
        private bool IsSplit;
        private bool IsScoreChanged = false;
        private bool IsSlowed = false;
        private int Score = 10;
        Random random = new Random();
        Font original = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
        Font changed = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 100);

        public MainForm()
        {
            InitializeComponent();
            this.MouseMove += MainForm_MouseMove;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += CreateBall_Tick;
            gameTimer.Tick += ConditionGameOver;
            gameTimer.Start();
            cooldownTimer = new Timer();
            cooldownTimer.Interval = 500;
            cooldownTimer.Tick += CooldownTimer_Tick;
            scoreTimer = new Timer();
            scoreTimer.Interval = 50;
            scoreTimer.Tick += ScoreTimer_Tick;
            scoreTimer.Start();
            IsSplit = true;
            cooldownTimer.Stop();
            flashTimer = new Timer();
            flashTimer.Interval = 100;
            flashTimer.Tick += FlashTimer_Tick;
            slowMotion = new Timer();
            slowMotion.Interval = 2200;
            slowMotion.Tick += SlowMotion_Tick;
            fastMotion = new Timer();
            fastMotion.Interval = 100; 
            fastMotion.Tick += FastMotion_Tick;
            fastMotion.Start();
        }

        private void FastMotion_Tick(object? sender, EventArgs e)
        {

            if(tailBalls.Count > 0)
            {
                DeleteTail();
            }
        }

        private void CreateTail(float x, float y)
        {
            var point = new MouseTailBall(this, x,  y);
            tailBalls.Add(point);
        }

        private void DeleteTail()
        {
            tailBalls.RemoveAt(0);
        }
                                    

        private void ConditionGameOver(object? sender, EventArgs e)
        {
            if(Score <= 0)
            {
                var reason = "Вы проиграли все очки";
                EndGame(reason);
            }

        }

        private void ScoreTimer_Tick(object? sender, EventArgs e)
        {
            if(IsScoreChanged)
            {
                ChangeScore();
                currentScoreLabel.ForeColor = Color.FromArgb(random.Next(0, 240), random.Next(0, 240), random.Next(0, 240));
                currentScoreLabel.Font = changed;
                flashTimer.Start();
                IsScoreChanged = false;
            }
        }

        private void FlashTimer_Tick(object? sender, EventArgs e)
        {
            flashTimer.Stop();
            currentScoreLabel.ForeColor = Color.Black;
            currentScoreLabel.Font = original;
        }


        private void CooldownTimer_Tick(object? sender, EventArgs e)
        {
            IsSplit = true;
            cooldownTimer?.Stop();
        }

        private void CreateBall_Tick(object? sender, EventArgs e)
        {
            var possibility = random.Next(0, 11);
            if (possibility < 3)
            {
                var bomb = new BombaBall(this);
                bomb.Start();
                bombaBalls.Add(bomb);
            }
            else if(possibility >= 3 && possibility<10)
            {
                var ball = new ShootBall(this);
                ball.Show();
                ball.Start();
                balls.Add(ball);
            }
            else
            {
                var ball = new BananaBall(this);
                ball.Show();
                ball.Start();
                bananaBalls.Add(ball);
            }
            if(IsSlowed)
            {
                GetTimeSlow();
            }
        }

        private void ChangeScore()
        {
            currentScoreLabel.Text = Score.ToString();
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (IsGameStopped) return;
            for (int i = 0; i < balls.Count; i++)
            {
                if (balls[i].CheckAndSplitBalls(IsSplit, e.X, e.Y))
                {
                    SplitShootBall(balls[i], i);
                    IsScoreChanged = true;
                    Score += 5;
                }
            }
            for (int i = 0; i < splittedBalls.Count; i++)
            {
                if (splittedBalls[i].CheckAndSplitBalls(IsSplit, e.X, e.Y))
                {
                    SplitSaluteBall(splittedBalls[i], i);
                    IsSplit = false;
                    IsScoreChanged = true;
                    Score += 10; 
                    cooldownTimer.Start();
                    break;
                }
            }
            for (int i = 0; i < bombaBalls.Count; i++)
            {
                if (bombaBalls[i].CheckBallMouse(e.X, e.Y))
                {
                    if (!IsGameStopped)
                    {
                        var reason = "Вы взорвались!";
                        EndGame(reason);
                    }
                }
            }
            for (int i = 0; i < bananaBalls.Count; i++)
            {
                if (bananaBalls[i].CheckBallMouse(e.X, e.Y))
                {
                    IsSlowed = true;
                    bananaBalls[i].IsCuttedYellow = true;
                    GetTimeSlow();
                    nonActiveBalls.Add(bananaBalls[i]);
                    bananaBalls.Remove(bananaBalls[i]);
                }
            }
            CreateTail(e.X, e.Y);
        }

        private void EndGame(string reason)
        {
            IsGameStopped = true;
            StopAllBalls();
            MessageBox.Show("Игра окончена " + reason);
        }

        private void SlowMotion_Tick(object? sender, EventArgs e)
        {
            BackToNormal();
        }

        private void SplitShootBall(ShootBall ball, int index)
        {
            ball.Stop();
            ball.Dispose();
            var coordinate = ball.GetCoordinate();
            for (int i = 0; i < 2; i++)
            {
                var splitBall = new SaluteBall(this, (int)coordinate[0], (int)coordinate[1]);
                splitBall.Start();
                splittedBalls.Add(splitBall);
            }
            this.Invalidate();
            balls.RemoveAt(index);
        }

        private void SplitSaluteBall(SaluteBall ball, int index)
        {
            ball.Stop();
            ball.Dispose();
            var coordinate = ball.GetCoordinate();
            for (int i = 0; i < 2; i++)
            {
                var splitBall = new SaluteBall(this, (int)coordinate[0], (int)coordinate[1], 2);
                splitBall.Start();
                lastSecondBalls.Add(splitBall);
            }
            this.Invalidate();
            splittedBalls.RemoveAt(index);
        }

        private void StopAllBalls()
        {
            gameTimer.Stop();
            foreach (var ball in balls) ball.Stop();
            foreach (var ball in splittedBalls) ball.Stop();
            foreach (var ball in lastSecondBalls) ball.Stop();
            foreach (var ball in bombaBalls) ball.Stop();
        }

        private void GetTimeSlow()
        {
            slowMotion.Start();
            foreach (var ball in balls)
            {
                ball.lockedScoreTouch = true;
                ball.SlowDown();
            }
            foreach (var ball in splittedBalls)
            {
                ball.lockedScoreTouch = true;
                ball.SlowDown();
            }
            foreach (var ball in lastSecondBalls) ball.SlowDown();
            foreach (var ball in bombaBalls) ball.SlowDown();
            foreach (var ball in bananaBalls) ball.SlowDown();
        }

        private void BackToNormal()
        {
            foreach (var ball in balls)
            {
                if (ball.OnForm())
                {
                    ball.timerDelay.Start();
                }
                ball.SpeedUp();
            }
            foreach (var ball in splittedBalls)
            {
                if (ball.OnForm())
                {
                    ball.timerDelay.Start();
                }
                ball.SpeedUp();
            }
            foreach (var ball in lastSecondBalls) ball.SpeedUp();
            foreach (var ball in bombaBalls) ball.SpeedUp();
            foreach (var ball in bananaBalls) ball.SpeedUp();
            foreach (var ball in nonActiveBalls) ball.SpeedUp();
            slowMotion.Stop();
            IsSlowed = false;
        }
    }
}
