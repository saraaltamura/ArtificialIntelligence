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

        public const float PlanetRadius = 0.6f;
        public const float InhabitantHalfSize = 0.3f;

        // Central sorting slot where each inhabitant appears.
        public static readonly Vector2 SortingSlot = new Vector2(0f, -2.6f);

        // Planets are arranged in a horizontal row at this height.
        public const float PlanetRowY = 2.6f;
        public const float PlanetSpacing = 1f;

        // Main camera framing (Y points up, objects at Z = 0).
        public const float CameraPositionZ = -10f;
        public const float OrthographicSize = 5f;

        // Win / lose messages.
        public const string WinMessage = "You Win!";
        public const string LoseMessage = "Game Over!";

        public const string LivesLabelPrefix = "Lives: ";
    }
}
