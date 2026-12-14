using System.Collections.Generic;
using System.Reflection;
using LanternHollow;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

namespace LanternHollow.Tests
{
    /// <summary>
    /// EditMode tests for the game restart / "Play again" flow.
    /// Verifies that invoking OnPlayAgain() resets lives to 3 and the current
    /// inhabitant index to 0, without requiring a Play session.
    /// </summary>
    public class GameRestartTests
    {
        private AstroStationGame _game;
        private FieldInfo _livesField;
        private FieldInfo _currentIndexField;
        private FieldInfo _sortingConfigField;
        private MethodInfo _onPlayAgainMethod;

        [SetUp]
        public void SetUp()
        {
            // Create a GameObject with Camera + AstroStationGame.
            // Awake runs automatically on AddComponent: it sets lives = 3,
            // currentIndex = 0, gameOver = false, then returns early because
            // sortingConfig is null (so BuildUI / SpawnPlanets do not run yet).
            GameObject go = new GameObject("TestCamera");
            Camera cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            _game = go.AddComponent<AstroStationGame>();

            // Cache reflection handles for private members.
            _livesField = typeof(AstroStationGame).GetField("lives",
                BindingFlags.NonPublic | BindingFlags.Instance);
            _currentIndexField = typeof(AstroStationGame).GetField("currentIndex",
                BindingFlags.NonPublic | BindingFlags.Instance);
            _sortingConfigField = typeof(AstroStationGame).GetField("sortingConfig",
                BindingFlags.NonPublic | BindingFlags.Instance);
            _onPlayAgainMethod = typeof(AstroStationGame).GetMethod("ResetGameState",
                BindingFlags.NonPublic | BindingFlags.Instance);

            // Create a valid SortingConfig with one pair so that
            // SpawnInhabitant (called by OnPlayAgain) won't throw.
            SortingConfig config = ScriptableObject.CreateInstance<SortingConfig>();
            var pairsField = typeof(SortingConfig).GetField("pairs",
                BindingFlags.NonPublic | BindingFlags.Instance);
            var pairs = new List<SortingConfig.ThemePair>
            {
                new SortingConfig.ThemePair
                {
                    themeName = "Test",
                    planetColor = Color.white,
                    inhabitantColor = Color.white
                }
            };
            pairsField?.SetValue(config, pairs);
            _sortingConfigField?.SetValue(_game, config);

            // Call BuildUI via reflection so winPanel / losePanel / livesText
            // are initialized before OnPlayAgain is invoked.
            var buildUiMethod = typeof(AstroStationGame).GetMethod("BuildUI",
                BindingFlags.NonPublic | BindingFlags.Instance);
            buildUiMethod?.Invoke(_game, null);

            // Create the countdown timer directly, so OnPlayAgain() can call timer.Reset()
            // without building the timer UI (InitializeTimer needs fonts and UI not present in tests).
            var timerField = typeof(AstroStationGame).GetField("timer",
                BindingFlags.NonPublic | BindingFlags.Instance);
            timerField?.SetValue(_game, new CountdownTimer(Tuning.TimeLimitSeconds));
        }

        [TearDown]
        public void TearDown()
        {
            if (_game != null)
            {
                Object.DestroyImmediate(_game.gameObject);
            }
        }

        [Test]
        public void PlayAgain_ResetsLivesToThreeAndCurrentIndexToZero()
        {
            // Arrange: Simulate post-gameplay state (lives spent, index advanced).
            _livesField?.SetValue(_game, 1);
            _currentIndexField?.SetValue(_game, 2);

            // Act: Invoke the private restart handler.
            _onPlayAgainMethod?.Invoke(_game, null);

            // Assert: Lives reset to Tuning.StartingLives (3) and index resets to 0.
            int lives = (int)_livesField!.GetValue(_game)!;
            int currentIndex = (int)_currentIndexField!.GetValue(_game)!;

            Assert.AreEqual(3, lives, "Play again should reset lives to 3.");
            Assert.AreEqual(0, currentIndex, "Play again should reset current inhabitant index to 0.");
        }
    }
}