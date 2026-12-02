using UnityEngine;

public class RetroLogoFloat : MonoBehaviour
{
    [Header("Pengaturan Gerak Naik-Turun")]
    [SerializeField] private float floatAmplitude = 12f; // Jarak naik-turun maksimal
    [SerializeField] private float floatSpeed = 3f;      // Kecepatan ayunan naik-turun

    [Header("Efek Tangga Piksel (Retro)")]
    [SerializeField] private bool snapToPixelGrid = true; // Centang biar geraknya patah-patah khas retro
    [SerializeField] private float pixelStep = 4f;        // Besar langkah piksel (samakan dengan skala piksel logo, misal 4)

    private RectTransform rectTransform;
    private Vector2 startPos;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        // Hitung gelombang naik-turun berdasarkan waktu
        float rawOffsetY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;

        // Kunci posisi Y ke kelipatan pixelStep biar kerasa aura pixel art retronya
        float finalOffsetY = snapToPixelGrid
            ? Mathf.Round(rawOffsetY / pixelStep) * pixelStep
            : rawOffsetY;

        rectTransform.anchoredPosition = new Vector2(startPos.x, startPos.y + finalOffsetY);
    }
}