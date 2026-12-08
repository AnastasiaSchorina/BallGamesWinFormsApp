using BallGameLibrary;

namespace BallGamesCatch
{
    public partial class MainForm : Form
    {
        List<Ball> moveBalls;
        private int createBallsCount = 6;
        private int catchBallsNumber = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void CreateBalls_Click(object sender, EventArgs e)
        {
            moveBalls = new List<Ball>();
            for (int i = 0; i < createBallsCount; i++)
            {
                var moveBall = new MoveBall(this);
                moveBalls.Add(moveBall);
                moveBall.Start();
                
            }
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < createBallsCount; i++)
            {
                if (moveBalls[i].PointWithinCoordinatesBall(e.X, e.Y))
                {
                    catchBallsNumber++;
                    amountBallsLabel.Text = catchBallsNumber.ToString();
                    moveBalls[i].Stop();
                    moveBalls[i].Clear();
                }
            }
        }

        private void Restart_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }       

        private void RestartGameToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void CloseGameStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CreateBallsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            moveBalls = new List<Ball>();
            catchBallsNumber = 0;
            amountBallsLabel.Text = catchBallsNumber.ToString();
            for (int i = 0; i < createBallsCount; i++)
            {
                var moveBall = new MoveBall(this);
                moveBalls.Add(moveBall);
                moveBall.Start();
            }
        }
    }
}
