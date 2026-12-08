using BallGameLibrary;

namespace BallGames
{
    public partial class MainForm : Form
    {
        List<MoveBall> moveBalls;
        PointBall pointBall;
        Ball ball;
        private int countBalls = 0;
        private int countCreateBalls = 5;

        public MainForm()
        {
            InitializeComponent();            
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            pointBall = new PointBall(this, e.X, e.Y);
            pointBall.Show();
        }
       
        private void ShowMessageAboutCountBalls()
        {
            var caption = "Количество шариков на форме";
            MessageBoxButtons button = MessageBoxButtons.OK;
            DialogResult result;

            result = MessageBox.Show(countBalls.ToString(), caption, button);

            if (result == DialogResult.OK)
            {
                ClearMainFormFromBalls();                
            }
        }

        private void ClearMainFormFromBalls()
        {
            for (int i = 0; i < countCreateBalls; i++)
            {
                moveBalls[i].Clear();
            }
            moveBalls.Clear();
            countBalls = 0;
        }

        private void CountBallsOnForm(MoveBall moveBall)
        {
            if (moveBall.OnForm())
            {
                countBalls++;
            }
        }

        private void ClosePlayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PlayGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void CreateBallsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            moveBalls = new List<MoveBall>();
            for (int i = 0; i < countCreateBalls; i++)
            {
                var moveBall = new MoveBall(this);
                moveBalls.Add(moveBall);
                moveBall.Start();
            }
        }
      
        private void StopBallsMoveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < countCreateBalls; i++)
                {
                    moveBalls[i].Stop();
                    CountBallsOnForm(moveBalls[i]);
                    
                }
                ShowMessageAboutCountBalls();
            }
            catch(NullReferenceException)
            {
               MessageBox.Show("Вы не создали шарики!");
            }
            return;
        }
    }
}
