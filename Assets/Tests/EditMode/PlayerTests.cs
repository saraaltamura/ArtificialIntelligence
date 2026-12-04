using UnityEngine;
using NUnit.Framework;
using LanternHollow;

namespace LanternHollow.Tests
{
    public class PlayerTests
    {
        [Test]
        public void Jump_Peaks_Around_0_96_Units()
        {
            // Fails directly if JumpSpeed is wrong.
            Assert.That(Tuning.JumpSpeed, Is.EqualTo(5.88f));

            const float dt = 1f / 60f;
            const int frames = 90;
            var player = new Player(Vector2.zero); // feet on the floor at y = 0

            bool jumpPressed = true; // jump on frame 0 (on ground)
            float peak = player.Position.y;

            for (int i = 0; i < frames; i++)
            {
                player.Update(dt, 0f, jumpPressed);
                jumpPressed = false; // single jump press

                if (player.Position.y > peak)
                    peak = player.Position.y;
            }

            float expectedPeak = Tuning.JumpSpeed * Tuning.JumpSpeed / (2f * Tuning.Gravity);
            Assert.That(peak, Is.EqualTo(expectedPeak).Within(0.1f));
        }
    }
}