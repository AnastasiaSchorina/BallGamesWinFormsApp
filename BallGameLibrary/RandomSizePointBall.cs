namespace BallGameLibrary
{
    public class RandomSizePointBall : RandomPointBall
    {
        private int minBallSize = 20;
        private int maxBallSize = 20;
        public RandomSizePointBall(Form form) : base(form)
        {
            radius = random.Next(minBallSize, maxBallSize);
        }
    }
}
