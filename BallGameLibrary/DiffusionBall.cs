
using Timer = System.Windows.Forms.Timer;

namespace BallGameLibrary
{
    public class DiffusionBall : BilliardBall 
    {
        private int leftSide = 0;
        private int rightSide;
        private Timer diffusionTimer;    
        
        public DiffusionBall(Form form, int partsAmount, Brush brushBall) : base(form)
        {         
            int partWidth = form.ClientSize.Width / partsAmount;
            if (brushBall == Brushes.Green)
            {
                leftSide += partWidth;               
            }
            rightSide = leftSide + partWidth;        

            centerX = random.Next(leftSide + radius, rightSide - radius);
            centerY = random.Next(TopSide(), DownSide());

            brush = brushBall;        
        }

        public void DiffusionTimerStart()
        {
            diffusionTimer = new Timer();
            diffusionTimer.Interval = 20;
            diffusionTimer.Tick += DiffusionTimer_Tick;
            diffusionTimer.Start();         
        }

        private void DiffusionTimer_Tick(object? sender, EventArgs e)
        {
            Show();
        }

        public void DiffusionTimerStop()
        {
            diffusionTimer.Stop();
        }

        public Brush GetBrush()
        {
            return brush;
        }
    }
}
