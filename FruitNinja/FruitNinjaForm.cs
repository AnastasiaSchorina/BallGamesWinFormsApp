using BallGameLibrary;
using Timer = System.Windows.Forms.Timer;

namespace FruitNinja
{
    public partial class FruitNinjaForm : Form
    {
        private Random random = new Random();
        private int maxBallsCount = 7;
        List<Fruit> fruits = new List<Fruit>();
        private Timer timer = new Timer();
        private int notDeletedBalls;

        public FruitNinjaForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CreateBalls();
            CreateTimer();
        }

        private void CreateTimer()
        {
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            CreateBalls();

            for (int i = fruits.Count - 1; i >= 0; i--)
            {
                if (!fruits[i].OnForm())
                {
                    notDeletedBalls++;
                    fruits[i].Delete();
                    fruits.RemoveAt(i);
                    if (notDeletedBalls == 3)
                    {
                        timer.Stop();
                        DeleteBallsLabel();
                        if (IsRepeat())
                        {
                            Application.Restart();
                        }
                        Application.Exit();
                    }
                }
            }
        }

        private void DeleteBallsLabel()
        {
            for (int i = fruits.Count - 1; i >= 0; i--)
            {
                fruits[i].Delete();          
            }
        }

        private bool IsRepeat()
        {
            DialogResult dialogResult = MessageBox.Show("Игра окончена. Сыграем еще?", "Сообщение",
                         MessageBoxButtons.YesNo,
                         MessageBoxIcon.Information);

            if (dialogResult == DialogResult.Yes)
            {
                return true;
            }
            return false;
        }

        private void CreateBalls()
        {
            var ballsCount = random.Next(1, maxBallsCount+1);

            for (int i = 0; i < ballsCount; i++)
            {
                fruits.Add(new Fruit(this));
                fruits[i].Start();
            }
        }

        private void FruitNinjaForm_MouseMove(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < fruits.Count; i++)
            {
                if (fruits[i].IsInsidePoint(e.X, e.Y))
                {
                    fruits[i].Delete();                
                    fruits.RemoveAt(i);
                    deleteBallsLabel.Text = Convert.ToString(Convert.ToInt32(deleteBallsLabel.Text) + 1);
                }
            }
        }
    }
}
