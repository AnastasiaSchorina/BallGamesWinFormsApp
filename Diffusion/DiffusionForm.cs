using BallGameLibrary;
using Timer = System.Windows.Forms.Timer;

namespace Diffusion
{
    public partial class MainForm : Form
    {
        private List<DiffusionBall> diffusionBalls;
        private int partsAmount = 2;
        private int diffusionBallsAmount = 8;
        private Timer timer;


        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            diffusionBalls = new List<DiffusionBall>();

            for (int i = 0; i < partsAmount; i++)
            {
                for (int j = 0; j < diffusionBallsAmount; j++)
                {
                    switch (i)
                    {
                        case 0:
                            var diffusionBall = new DiffusionBall(this, partsAmount, Brushes.Green);
                            diffusionBall.OnHited += DiffusionBall_OnHitedGreen;
                            diffusionBalls.Add(diffusionBall);
                            diffusionBall.DiffusionTimerStart();
                            break;
                        case 1:
                            diffusionBall = new DiffusionBall(this, partsAmount, Brushes.Red);
                            diffusionBall.OnHited += DiffusionBall_OnHitedRed;
                            diffusionBalls.Add(diffusionBall);
                            diffusionBall.DiffusionTimerStart();
                            break;
                    }
                }
            }
            CreateTimer();
        }

        private void CreateTimer()
        {
            timer = new Timer();
            timer.Interval = 20;
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            var redBallsOnePartNumber = 0;
            var greenBallsOnePartNumber = 0;         
            var greenBallsTwoPartNumber = 0;

            for (int i = 0; i < diffusionBalls.Count; i++)
            {
                if (diffusionBalls[i].OnLeftPart())
                {
                    if (diffusionBalls[i].GetBrush() == Brushes.Green)
                    {
                        greenBallsOnePartNumber++;
                    }
                    if (diffusionBalls[i].GetBrush() == Brushes.Red)
                    {
                        redBallsOnePartNumber++;
                    }
                }
                if (!diffusionBalls[i].OnLeftPart())
                {
                    if (diffusionBalls[i].GetBrush() == Brushes.Green)
                    {
                        greenBallsTwoPartNumber++;
                    }                  
                }            
            }
            if (greenBallsOnePartNumber == redBallsOnePartNumber && greenBallsOnePartNumber == greenBallsTwoPartNumber)
            {
                for (int j = 0; j < diffusionBalls.Count; j++)
                {
                    diffusionBalls[j].Stop();
                }
                timer.Stop();
                MessageBox.Show("ѕроизошло полное перемешивание газов");               
            }
        }

        private void DiffusionBall_OnHitedRed(object? sender, HitEventArgs e)
        {
            switch (e.Side)
            {
                case Side.Left: leftRedLabel.Text = (Convert.ToInt32(leftRedLabel.Text) + 1).ToString(); break;
                case Side.Right: rightRedLabel.Text = (Convert.ToInt32(rightRedLabel.Text) + 1).ToString(); break;
                case Side.Top: topRedLabel.Text = (Convert.ToInt32(topRedLabel.Text) + 1).ToString(); break;
                case Side.Down: downRedLabel.Text = (Convert.ToInt32(downRedLabel.Text) + 1).ToString(); break;
            }
        }

        private void DiffusionBall_OnHitedGreen(object? sender, HitEventArgs e)
        {
            switch (e.Side)
            {
                case Side.Left: leftGreenLabel.Text = (Convert.ToInt32(leftGreenLabel.Text) + 1).ToString(); break;
                case Side.Right: rightGreenLabel.Text = (Convert.ToInt32(rightGreenLabel.Text) + 1).ToString(); break;
                case Side.Top: topGreenLabel.Text = (Convert.ToInt32(topGreenLabel.Text) + 1).ToString(); break;
                case Side.Down: downGreenLabel.Text = (Convert.ToInt32(downGreenLabel.Text) + 1).ToString(); break;
            }
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < diffusionBalls.Count; i++)
            {
                if (!diffusionBalls[i].IsMoveable())
                {
                    diffusionBalls[i].DiffusionTimerStop();                    
                    diffusionBalls[i].Start();
                    continue;
                }           
                    diffusionBalls[i].Stop();                
            }
            timer.Start();
        }

    }
}
