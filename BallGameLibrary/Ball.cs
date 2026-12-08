using Timer = System.Windows.Forms.Timer;

namespace BallGameLibrary
{
    public class Ball
    {
        protected Form form;

        private Timer timer;  
        protected Brush brush = Brushes.Teal; 

        protected float vx = 1;
        protected float vy = 1;

        protected float centerX =10; 
        protected float centerY =10;
        protected int radius = 35;

        public Ball(Form form)
        {
            this.form = form;
            timer = new Timer();
            timer.Interval = 30;
            timer.Tick += Timer_Tick;
        }


        public bool IsMoveable()
        {
            return timer.Enabled;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            Move();
        }

        public void Start()
        {
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
        }

        public bool OnForm()
        {
            return (RightSide() >= centerX && LeftSide() <= centerX) && (DownSide() >= centerY && TopSide() <= centerY);         
        }

        public bool PointWithinCoordinatesBall(int mouseDownX, int mouseDownY)
        {          
            var dx = mouseDownX - centerX;
            var dy = mouseDownY - centerY;

            return dx * dx + dy * dy <= radius * radius;
        }

        public void Move()
        {
            Clear();
            Go();
            Show();
        }

        public int LeftSide() 
        {
            return radius;
        }

        public int RightSide() 
        {
            return form.ClientSize.Width-radius;
        }

        public int TopSide()
        {
            return radius;
        }

        public int DownSide()
        {
            return form.ClientSize.Height - radius;
        }

        public void Show()  
        {          
            Draw(brush);           
        }

        protected virtual void Go()
        {
            centerX += vx;
            centerY += vy;
           
        }

        public void Clear()
        {   
            var brush = new SolidBrush(form.BackColor);
            Draw(brush);            
        }

        public void Draw(Brush brush)
        {
            var graphics = form.CreateGraphics();
            var rectangle = new RectangleF(centerX - radius, centerY - radius, 2 * radius, 2 * radius);
            graphics.FillEllipse(brush, rectangle);
        }

        public bool OnLeftPart()
        {
            return centerX < form.ClientSize.Width / 2;  
        }

        public void Delete()
        {
            Stop();
            Clear();
        }
    }
}
