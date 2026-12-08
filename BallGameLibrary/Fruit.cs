
namespace BallGameLibrary
{
    public class Fruit : MoveBall
    {
        private Random random = new Random();
        private float g = 0.2f;   
      
        private int minBallSize = 10;
        private int maxBallSize = 40;
        public Fruit(Form form) : base(form)
        {
            radius = random.Next(minBallSize, maxBallSize);
            centerX = random.Next(radius, form.ClientSize.Width - radius);
            centerY = form.ClientSize.Height - radius;        
            vx = (float)random.NextDouble();
            vy = -(float)(Math.Sqrt(g * form.ClientSize.Height * 1.5));
        }
        
        protected override void Go()
        {
            base.Go();

            vy += g;             
        }       
              
        public bool IsInsidePoint(int insidePointX, int insidePointY)
        {
            if (insidePointX > centerX - radius && insidePointX < centerX + radius && insidePointY> centerY - radius && insidePointY < centerY + radius)
            {
                return true;
            }
            return false;
        }

        public float GetCenterX()
        {
            return centerX;
        }

        public float GetCenterY()
        {
            return centerY;
        }
    }
}
