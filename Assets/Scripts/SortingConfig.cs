using System.Collections.Generic;
using UnityEngine;

namespace LanternHollow
{
    /// <summary>
    /// Single-source data list pairing each planet aesthetic theme with its
    /// matching inhabitant color. Sprite visuals can be swapped here later
    /// without touching core logic.
    /// </summary>
    [CreateAssetMenu(menuName = "Astro Station/Sorting Config")]
    public class SortingConfig : ScriptableObject
    {
        [Tooltip("All inhabitant-to-planet pairings. Order defines the sort sequence.")]
        [SerializeField]
        private List<ThemePair> pairs = new List<ThemePair>();

        public IReadOnlyList<ThemePair> Pairs => pairs;

        [System.Serializable]
        public class ThemePair
        {
            [Tooltip("Human-readable theme name.")]
            public string themeName;

            [Tooltip("Planet circle color.")]
            public Color planetColor = Color.white;

            [Tooltip("Inhabitant square color that matches the target planet.")]
            public Color inhabitantColor = Color.white;
        }
    }
}
