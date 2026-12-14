﻿using UnityEngine;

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
        public const int TotalObjects = 5;
        public const int StartingLives = 3;

        public const float InhabitantHalfSize = 0.3f;

        // Central sorting slot where each inhabitant appears.
        public static readonly Vector2 SortingSlot = new Vector2(0f, -2.6f);

        // Per-planet world-space positions (irregular, asymmetrical scatter).
        // Adjusted so no planet overlaps the central sorting slot at (0, -2.6).
        public static readonly Vector2 Planet0Position = new Vector2(-6.3f, 1.6f);
        public static readonly Vector2 Planet1Position = new Vector2(-1.0f, 1.6f);
        public static readonly Vector2 Planet2Position = new Vector2(3f, 1.6f);
        public static readonly Vector2 Planet3Position = new Vector2(6.3f, -0.4f);
        public static readonly Vector2 Planet4Position = new Vector2(-3.4f, -0.6f);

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

        
        public const string InstructionText = "Drag each alien and object to its home planet!";
        public const int InstructionFontSize = 36;
        public static readonly Color InstructionColor = new Color(0f, 1f, 1f, 1f);

        public const string LivesLabelPrefix = "Lives: ";
// --- Timer ---
public const int TimeLimitSeconds = 60;

// End-game panel text.
public const string PlayAgainLabel = "Play again";
public const int EndPanelFontSize = 60;
public const int EndButtonFontSize = 32;

// UI Canvas reference resolution (Scale With Screen Size).
public const int CanvasReferenceWidth = 1920;
public const int CanvasReferenceHeight = 1080;

// --- Sprite names (loaded at runtime via Resources.Load<Sprite>) ---
/// <summary>Background sprite (full-camera world-space renderer).</summary>
public static readonly string[] BackgroundSpriteNames = new[] { "background_v2" };

/// <summary>Planet sprites indexed by planet index (0..4).
public static readonly string[] PlanetSpriteNames = new[]
{
    "planet_cyberpunk_v2",
    "planet_steampunk_v1",
    "planet_biolum_v2",
    "planet_candy_v1",
    "planet_crystal_v1"
};

// Inhabitant sprites indexed by inhabitant index (0..4).
public static readonly string[] InhabitantSpriteNames = new[]
{
    "inhabitant_cyberpunk_v2",
    "inhabitant_steampunk_v1",
    "inhabitant_biolum_v1",
    "inhabitant_candy_v1",
    "inhabitant_crystal_v1"
};

// Object sprites indexed by object index (0..4).
public static readonly string[] ObjectSpriteNames = new[]
{
    "object_cyberpunk_v1",
    "object_steampunk_v1",
    "object_biolum_v1",
    "object_candy_v2",
    "object_crystal_v1"
};

// UI heart sprite for the lives counter.
public const string HeartSpriteName = "icon_heart_v1";

// --- Visual size parameters (world units) ---
/// <summary>Overall scale factor for all planet SpriteRenderers and colliders.</summary>
public const float PlanetSize = 1.6f;

// Overall scale factor for inhabitant SpriteRenderers and colliders.
public const float InhabitantSize = 2.5f;

// Overall scale factor for object SpriteRenderers and colliders.
public const float ObjectSize = 2.0f;

// Overall scale factor for the central pulsing glow.
public const float GlowSize = 2.0f;

// Start panel constants
/// <summary>Narrative story text shown on the start panel.</summary>
public const string StartPanelNarrativeText = "There was an explosion in space! The inhabitants and their objects are scattered across the universe. Help me bring them back home!";
/// <summary>Font size for the start panel narrative text.</summary>
public const int StartPanelFontSize = 40;
/// <summary>Font size for the start panel Play button.</summary>
public const int StartButtonFontSize = 32;
/// <summary>Label for the start panel Play button.</summary>
public const string StartButtonLabel = "Play";
/// <summary>Text color for the start panel narrative (cyan).</summary>
public static readonly Color StartTextColor = new Color(0f, 1f, 1f, 1f);
// Start screen sprite name (loaded via Resources.Load<Sprite>).
public const string StartScreenSpriteName = "Sprites/StartScreen";

// Start panel UI anchors and positions (UI Canvas Reference 1920x1080).
        /// <summary>Story text anchor Min for start panel.</summary>
        public static readonly Vector2 StartStoryAnchorMin = new Vector2(0.53f, 0.50f);
        /// <summary>Story text anchor Max for start panel.</summary>
        public static readonly Vector2 StartStoryAnchorMax = new Vector2(0.93f, 0.88f);
        /// <summary>Play button anchored position for start panel.</summary>
        public static readonly Vector2 StartButtonAnchoredPosition = new Vector2(0.75f, 0.33f);

}
}
