using UnityEngine;

namespace LanternHollow
{
    /// <summary>
    /// Generates placeholder 2D sprites at runtime from code (no art assets).
    /// Returns white sprites; tint them via SpriteRenderer.color.
    /// </summary>
    public static class SpriteFactory
    {
        private const int Size = 64;

        public static Sprite CreateCircleSprite()
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.hideFlags = HideFlags.DontSave;
            var pixels = new Color[Size * Size];
            float radius = Size * 0.5f - 1f;
            Vector2 center = new Vector2(Size * 0.5f, Size * 0.5f);

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    Vector2 p = new Vector2(x, y) - center;
                    float alpha = (p.magnitude <= radius) ? 1f : 0f;
                    pixels[y * Size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f));
        }

        public static Sprite CreateSquareSprite()
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.hideFlags = HideFlags.DontSave;
            var pixels = new Color[Size * Size];

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    // Full white square (opaque).
                    pixels[y * Size + x] = Color.white;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f));
        }
    }
}
