namespace BallGameLibrary
{
    public class SalutBall : MoveBall
    {
        private float g = 0.2f;       
        private Random random = new Random();

        private List<Brush> colors = new List<Brush>()
        {
           Brushes.Red,
           Brushes.Green,
           Brushes.Yellow,
           Brushes.Blue,
           Brushes.Pink,
           Brushes.Orange,
           Brushes.Purple,
           Brushes.Black
        };

        public SalutBall(Form form, float centerX, float centerY) : base(form)
        {
            radius = 15;
            this.centerX = centerX;
            this.centerY = centerY;

            var colorBrushNumber = random.Next(colors.Count);
            this.brush = colors[colorBrushNumber];         

            vy = -Math.Abs(vy);           
        }

        protected override void Go()
        {
            base.Go();
            vy += g;
        } 
    } 
}
