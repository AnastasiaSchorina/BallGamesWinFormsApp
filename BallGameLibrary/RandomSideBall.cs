
namespace BallGameLibrary
{
    public class RandomSideBall : RandomSizePointBall
    {
        private int minValueInterval = -5;
        private int maxnValueInterval = 20;

        protected static Random random = new Random();
        public RandomSideBall(Form form) : base(form)
        {
            vx = random.Next(minValueInterval, maxnValueInterval);
            vy = random.Next(minValueInterval, maxnValueInterval);
        }
    }
}
