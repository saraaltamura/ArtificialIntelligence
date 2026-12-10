using UnityEngine;

namespace LanternHollow
{
    /// <summary>
    /// Single source of all game numbers for the Astro Station sorting loop.
    /// Unity units and seconds; Y points up.
    /// </summary>
    public static class Tuning
    {
        public const int TotalPlanets = 5;
        public const int TotalInhabitants = 5;
        public const int StartingLives = 3;

        public const float InhabitantHalfSize = 0.3f;

        // Central sorting slot where each inhabitant appears.
        public static readonly Vector2 SortingSlot = new Vector2(0f, -2.6f);

        // Per-planet world-space positions (irregular, asymmetrical scatter).
        // Adjusted so no planet overlaps the central sorting slot at (0, -2.6).
        public static readonly Vector2 Planet0Position = new Vector2(-6.2f, 3.4f);
        public static readonly Vector2 Planet1Position = new Vector2(-0.8f, 4.2f);
        public static readonly Vector2 Planet2Position = new Vector2(3.4f, 2.6f);
        public static readonly Vector2 Planet3Position = new Vector2(5.8f, -0.6f);
        public static readonly Vector2 Planet4Position = new Vector2(-3.6f, -1.8f);

        // Per-planet circle radii (all larger than the previous 0.6f).
        public const float Planet0Radius = 1.1f;
        public const float Planet1Radius = 0.95f;
        public const float Planet2Radius = 1.2f;
        public const float Planet3Radius = 1.05f;
        public const float Planet4Radius = 0.9f;

        // Convenience arrays indexed by planet index (0..TotalPlanets-1).
        public static readonly Vector2[] PlanetPositions =
        {
            Planet0Position, Planet1Position, Planet2Position, Planet3Position, Planet4Position
        };

        public static readonly float[] PlanetRadii =
        {
            Planet0Radius, Planet1Radius, Planet2Radius, Planet3Radius, Planet4Radius
        };

        // Main camera framing (Y points up, objects at Z = 0).
        public const float CameraPositionZ = -10f;
        public const float OrthographicSize = 5f;

        // Win / lose messages.
        public const string WinMessage = "You Win!";
        public const string LoseMessage = "You Lost";

        public const string LivesLabelPrefix = "Lives: ";

        // End-game panel text.
        public const string PlayAgainLabel = "Play again";
        public const int EndPanelFontSize = 60;
        public const int EndButtonFontSize = 32;

        // UI Canvas reference resolution (Scale With Screen Size).
        public const int CanvasReferenceWidth = 1920;
        public const int CanvasReferenceHeight = 1080;
    }
}
