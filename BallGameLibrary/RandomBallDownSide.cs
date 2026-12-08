
namespace BallGameLibrary
{
    public class RandomBallDownSide : Ball
    {
        private float g = 0.05f;
        private float maxHeight;
        private Random random = new Random();

        public event EventHandler<HitEventArgs> OnTop;
        public RandomBallDownSide(Form form) : base(form)
        {
            radius = 15;
            centerX = random.Next(radius, form.ClientSize.Width- radius);
            centerY = form.ClientSize.Height-radius;
            maxHeight = random.Next(50, form.ClientSize.Height / 2);
        }

        protected override void Go()
        {
            base.Go();
            vx=0;
            vy += -g;
            if (centerY <= maxHeight)
            {             
                OnTop.Invoke(this, new HitEventArgs(Side.Top));
            }
        }

        public float GetCenterY()
        {
            return centerY;
        }

        public float GetCenterX()
        {
            return centerX;
        }
    }
}
