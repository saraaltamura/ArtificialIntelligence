using NUnit.Framework;
using LanternHollow;

namespace LanternHollow.Tests.EditMode
{
    public class CountdownTimerTests
    {
        private const float TimeLimitSeconds = 60f;

        [Test]
        public void Tick_ForTimeLimitSeconds_IsExpiredTrue()
        {
            // Arrange
            var timer = new CountdownTimer(TimeLimitSeconds);

            // Act
            timer.Tick(TimeLimitSeconds);

            // Assert
            Assert.IsTrue(timer.IsExpired);
        }
    }
}