using UnityEngine;

namespace LanternHollow
{
    /// <summary>
    /// The active inhabitant: a 2D colored square the player drags around.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class Inhabitant : MonoBehaviour
    {
        [SerializeField]
        private Color color = Color.white;

        public Color Color => color;

        private SpriteRenderer spriteRenderer;
        private BoxCollider2D boxCollider;

        public void Setup(Color color)
        {
            this.color = color;
            spriteRenderer = GetComponent<SpriteRenderer>();
            boxCollider = GetComponent<BoxCollider2D>();

            spriteRenderer.sprite = SpriteFactory.CreateSquareSprite();
            spriteRenderer.color = color;
            spriteRenderer.sortingLayerName = "Default";
            spriteRenderer.sortingOrder = 1;

            boxCollider.isTrigger = true;
            boxCollider.size = new Vector2(Tuning.InhabitantHalfSize * 2f, Tuning.InhabitantHalfSize * 2f);
        }

        public void MoveTo(Vector3 position)
        {
            transform.position = position;
        }

        public Vector3 GetPosition()
        {
            return transform.position;
        }

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }

        /// <summary>
        /// True if the given screen-space ray (from camera) hits this square.
        /// </summary>
        public bool IsHitBy(Camera camera, Vector2 screenPoint)
        {
            if (boxCollider == null)
            {
                boxCollider = GetComponent<BoxCollider2D>();
            }
            Vector2 worldPoint = camera.ScreenToWorldPoint(screenPoint);
            Vector2 local = transform.InverseTransformPoint(worldPoint);
            return local.magnitude <= Tuning.InhabitantHalfSize;
        }
    }
}
