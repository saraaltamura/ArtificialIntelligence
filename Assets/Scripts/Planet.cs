using UnityEngine;

namespace LanternHollow
{
    /// <summary>
    /// A candidate planet: a 2D colored circle with a collider used for drop
    /// targeting. Exposes its color and world-space radius for the game loop.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class Planet : MonoBehaviour
    {
        [SerializeField]
        private Color color = Color.white;

        public Color Color => color;

        private SpriteRenderer spriteRenderer;
        private CircleCollider2D circleCollider;

        public void Setup(Color color, float radius)
        {
            this.color = color;
            spriteRenderer = GetComponent<SpriteRenderer>();
            circleCollider = GetComponent<CircleCollider2D>();

            spriteRenderer.sprite = SpriteFactory.CreateCircleSprite();
            spriteRenderer.color = color;
            spriteRenderer.sortingLayerName = "Default";
            spriteRenderer.sortingOrder = 0;

            circleCollider.radius = radius;
            circleCollider.isTrigger = true;
        }

        /// <summary>
        /// True if worldPoint lies within this planet's circle (incl. margin).
        /// </summary>
        public bool ContainsPoint(Vector2 worldPoint)
        {
            if (circleCollider == null)
            {
                circleCollider = GetComponent<CircleCollider2D>();
            }
            Vector2 local = transform.InverseTransformPoint(worldPoint);
            return local.magnitude <= circleCollider.radius + Tuning.InhabitantHalfSize;
        }
    }
}
