
using BallGameLibrary;

namespace Salut
{
    public partial class MainForm : Form
    {
        private int maxBallsCount = 11;
        private Random random = new Random();       
        RandomBallDownSide ball; 
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {           
            var ballsInSalutCount = random.Next(1, maxBallsCount);

            for (int i = 0; i < ballsInSalutCount; i++)
            {
                var salutBall = new SalutBall(this, e.X, e.Y);                
                salutBall.Start();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {        
            CreateBall();
        }

        private void CreateBall()
        {
            ball = new RandomBallDownSide(this);
            ball.OnTop += Ball_OnTop;
            ball.Start();     
        }

        private void Ball_OnTop(object? sender, HitEventArgs e)
        {
            DeleteOneBall();

            var ballsInSalutCount = random.Next(1, maxBallsCount);

            for (int i = 0; i < ballsInSalutCount; i++)
            {
                var salutBall = new SalutBall(this, ball.GetCenterX(), ball.GetCenterY());
                salutBall.Start();
            }
            CreateBall();
        }

        private void DeleteOneBall()
        {       
            ball.Stop();
            ball.Clear();
        }
    }
}
