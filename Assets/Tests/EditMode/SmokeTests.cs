using LanternHollow;
using NUnit.Framework;

namespace LanternHollow.Tests
{
    // The smoke test only proves that the test assembly builds and runs,
    // and that it can see the game's numbers.
    public class SmokeTests
    {
        [Test]
        public void Tuning_Has_Sane_Gravity()
        {
            Assert.That(Tuning.Gravity, Is.InRange(8f, 30f));
        }
    }
}
