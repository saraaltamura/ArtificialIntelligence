namespace LanternHollow
{
    public class CountdownTimer
    {
        private float _elapsed;
        private readonly float _timeLimit;
        private bool _isRunning;

        public CountdownTimer(float timeLimit)
        {
            _timeLimit = timeLimit;
            _elapsed = 0f;
            _isRunning = true;
        }

        public void Reset()
        {
            _elapsed = 0f;
            _isRunning = true;
        }

        public void Tick(float dt)
        {
            if (!_isRunning) return;
            _elapsed += dt;
        }

        public bool IsExpired => _elapsed >= _timeLimit;

        public float Remaining => System.Math.Max(_timeLimit - _elapsed, 0f);
    }
}