namespace task04
{
    public class Fighter : ISpaceship
    {
        public int Speed { get; } = 100;
        public int FirePower { get; } = 30;

        public int Position { get; private set; } = 0;
        public int Angle { get; private set; } = 0;
        public int ShotsFired { get; private set; } = 0;

        public void MoveForward()
        {
            Position += Speed;
        }

        public void Rotate(int angle)
        {
            Angle = (Angle + angle) % 360;
            if (Angle < 0) Angle += 360;
        }

        public void Fire()
        {
            ShotsFired++;
        }
    }
}