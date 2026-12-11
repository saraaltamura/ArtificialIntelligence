using UnityEngine;

/// <summary>
/// PulseGlow modulates a SpriteRenderer's color alpha (and optionally scale)
/// to create a soft pulsing effect. Intended for a glow behind the central
/// element — the main inhabitant stays opaque and unscaled.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class PulseGlow : MonoBehaviour
{
    [Header("Pulse Settings")]
    [Tooltip("Speed of the pulse in Hz (cycles per second).")]
    public float pulseSpeed = 1.5f;

    [Tooltip("Minimum alpha value (0 = invisible, 1 = fully opaque).")]
    [Range(0f, 1f)] public float minAlpha = 0.3f;

    [Tooltip("Maximum alpha value (1 = fully opaque).")]
    [Range(0f, 1f)] public float maxAlpha = 0.7f;

    [Tooltip("Scale factor added on top of the base scale (e.g. 0.2 = 20% pulsation).")]
    [Range(0f, 0.5f)] public float scaleAmp = 0.2f;

    private SpriteRenderer sr;
    private Vector3 baseScale;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
    }

    private void Update()
    {
        // Pulse alpha using PingPong for a smooth sine-like wave
        float t = Mathf.PingPong(Time.time * pulseSpeed, 1f);
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, 0.5f + 0.5f * t);
        Color c = sr.color;
        c.a = alpha;
        sr.color = c;

        // Optional scale pulsation (kept small; the main inhabitant must stay unscaled)
        float scaleFactor = 1f + scaleAmp * Mathf.PingPong(Time.time * pulseSpeed, 1f);
        transform.localScale = baseScale * scaleFactor;
    }
}