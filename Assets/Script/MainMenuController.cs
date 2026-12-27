using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Referensi UI Main Menu")]
    [SerializeField] private GameObject logoObject;         // Objek LogoImage
    [SerializeField] private Graphic pressPromptGraphic;    // Objek PressPromptText

    [Header("Animasi Blink Halus (Smooth)")]
    [SerializeField] private float blinkSpeed = 3.5f;
    [SerializeField] private float minBlinkAlpha = 0.15f;

    [Header("Transisi Fade Out & Pindah Scene")]
    [SerializeField] private string gameplaySceneName = "SampleScene";
    [SerializeField] private float fadeOutDuration = 0.65f;
    [SerializeField] private float inputDelay = 0.35f;

    private CanvasGroup logoCanvasGroup;
    private CanvasGroup promptCanvasGroup;
    private bool isStarting = false;
    private float blinkTimer = 0f;

    private void Awake()
    {
        if (logoObject != null)
        {
            logoCanvasGroup = logoObject.GetComponent<CanvasGroup>();
            if (logoCanvasGroup == null)
                logoCanvasGroup = logoObject.AddComponent<CanvasGroup>();
        }

        if (pressPromptGraphic != null)
        {
            promptCanvasGroup = pressPromptGraphic.GetComponent<CanvasGroup>();
            if (promptCanvasGroup == null)
                promptCanvasGroup = pressPromptGraphic.gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Update()
    {
        if (isStarting) return;

        HandleSmoothBlink();

        if (inputDelay > 0f)
        {
            inputDelay -= Time.deltaTime;
            return;
        }

        bool clickedMouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool pressedKey = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        bool tappedScreen = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;

        if (clickedMouse || pressedKey || tappedScreen)
        {
            StartCoroutine(FadeOutAndStartRoutine());
        }
    }

    private void HandleSmoothBlink()
    {
        if (promptCanvasGroup == null) return;

        blinkTimer += Time.deltaTime * blinkSpeed;
        float wave = (Mathf.Sin(blinkTimer) + 1f) * 0.5f;
        promptCanvasGroup.alpha = Mathf.Lerp(minBlinkAlpha, 1f, wave);
    }

    private IEnumerator FadeOutAndStartRoutine()
    {
        isStarting = true;
        AudioManager.Instance?.PlayStartGame();

        float startLogoAlpha = logoCanvasGroup != null ? logoCanvasGroup.alpha : 1f;
        float startPromptAlpha = promptCanvasGroup != null ? promptCanvasGroup.alpha : 1f;
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / fadeOutDuration);

            // Logo dan teks Press Anywhere memudar hilang secara bersamaan
            if (logoCanvasGroup != null)
                logoCanvasGroup.alpha = Mathf.Lerp(startLogoAlpha, 0f, t);

            if (promptCanvasGroup != null)
                promptCanvasGroup.alpha = Mathf.Lerp(startPromptAlpha, 0f, t);

            yield return null;
        }

        if (logoCanvasGroup != null) logoCanvasGroup.alpha = 0f;
        if (promptCanvasGroup != null) promptCanvasGroup.alpha = 0f;

        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene(gameplaySceneName);
    }
}