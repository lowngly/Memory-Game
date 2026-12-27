using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    [Header("Referensi UI Kartu")]
    // Encapsulation: pake [SerializeField] private biar datanya aman gak diubah script luar, tapi tetep bisa diisi lewat Inspector
    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite hiddenSprite;

    [Header("Animasi Muncul & Hilang")]
    [SerializeField] private float appearDuration = 0.25f;    // Lama animasi tiap kartu muncul
    [SerializeField] private float disappearDuration = 0.3f;  // Lama animasi tiap kartu hilang pas menang

    [Header("Animasi Putar Kartu (Flip)")]
    [SerializeField] private float flipDuration = 0.25f;      // Total waktu kartu muter

    [Header("Efek Kartu Cocok (Matched)")]
    [SerializeField] private float matchedAlpha = 0.45f;      // Tingkat pudarnya (0 = ilang total, 1 = terang normal)
    [SerializeField] private float fadeDuration = 0.3f;       // Lama animasi memudar pas cocok

    private Sprite iconSprite;
    private CardController controller;
    private CanvasGroup canvasGroup;
    private Button cardButton;
    private Coroutine flipCoroutine;

    private bool isSelected = false;
    private bool isFlipping = false;

    // Property read-only biar CardController bisa ngecek data kartu tanpa ngubah langsung
    public bool IsMatched { get; private set; }
    public Sprite IconSprite => iconSprite;
    public float FlipDuration => flipDuration;
    public float AppearDuration => appearDuration;
    public float DisappearDuration => disappearDuration;

    private void Awake()
    {
        // Ambil komponen CanvasGroup buat ngatur transparansi kartu + ikon sekaligus
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        cardButton = GetComponent<Button>();
    }

    // Dipanggil pas kartu pertama kali dimunculin buat ngisi gambar asli sama nyambungin ke controller
    public void Setup(Sprite sprite, CardController cardController)
    {
        iconSprite = sprite;
        controller = cardController;
        IsMatched = false;
        isSelected = false;
        isFlipping = false;

        canvasGroup.alpha = 1f;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        if (cardButton != null)
            cardButton.enabled = true;

        ApplyCardFace(false);
    }

    // Jalanin animasi kartu muncul dengan jeda antrean (delay)
    public void PlayAppearAnimation(float delay)
    {
        // Langsung umpetin di awal biar gak kedip kelihatan sebelum gilirannya muncul
        transform.localScale = Vector3.zero;
        canvasGroup.alpha = 0f;

        StartCoroutine(AppearRoutine(delay));
    }

    private IEnumerator AppearRoutine(float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        AudioManager.Instance?.PlayCardAppear();

        // Tahap 1: Membesar dari 0 ke 1.12 (efek membal dikit) sambil muncul terang
        float growTime = appearDuration * 0.7f;
        float elapsed = 0f;

        while (elapsed < growTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / growTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * 1.12f, t);
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        // Tahap 2: Balik mulus dari 1.12 ke ukuran normal (1)
        float settleTime = appearDuration * 0.3f;
        elapsed = 0f;

        while (elapsed < settleTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / settleTime;
            transform.localScale = Vector3.Lerp(Vector3.one * 1.12f, Vector3.one, t);
            yield return null;
        }

        transform.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
    }

    // Jalanin animasi kartu maju dikit terus mengecil hilang pas menang
    public void PlayDisappearAnimation(float delay)
    {
        StartCoroutine(DisappearRoutine(delay));
    }

    private IEnumerator DisappearRoutine(float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        AudioManager.Instance?.PlayWinDisappearPop();

        float startAlpha = canvasGroup.alpha;

        // Tahap 1: Maju / membesar dikit (1 -> 1.12) sebelum ilang
        float popTime = disappearDuration * 0.3f;
        float elapsed = 0f;

        while (elapsed < popTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popTime;
            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.12f, t);
            yield return null;
        }

        // Tahap 2: Mengecil ke 0 sambil memudar sampai ilang total
        float shrinkTime = disappearDuration * 0.7f;
        elapsed = 0f;

        while (elapsed < shrinkTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / shrinkTime;
            transform.localScale = Vector3.Lerp(Vector3.one * 1.12f, Vector3.zero, t);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }

        transform.localScale = Vector3.zero;
        canvasGroup.alpha = 0f;
    }

    // Method ini dihubungkan ke event OnClick() pada komponen Button
    public void OnCardClick()
    {
        // Abaikan klik kalo kartu lagi muter, udah kebuka, udah cocok, atau controller-nya kosong
        if (isFlipping || isSelected || IsMatched || controller == null) return;

        controller.SelectCard(this);
    }

    // Buka kartu pake animasi muter
    public void Show()
    {
        isSelected = true;
        StartFlip(true);
    }

    // Tutup kartu balik ke punggung kartu pake animasi muter
    public void Hide()
    {
        isSelected = false;
        StartFlip(false);
    }

    private void StartFlip(bool showFront)
    {
        if (flipCoroutine != null)
            StopCoroutine(flipCoroutine);

        flipCoroutine = StartCoroutine(FlipRoutine(showFront));
    }

    // Coroutine muter kartu 0 -> 90 derajat, ganti gambar pas di tengah, lalu balik 90 -> 0 derajat
    private IEnumerator FlipRoutine(bool showFront)
    {
        isFlipping = true;
        if (showFront)
            AudioManager.Instance?.PlayCardFlipOpen();
        else
            AudioManager.Instance?.PlayCardFlipClose();
        float halfDuration = flipDuration * 0.5f;
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float angle = Mathf.Lerp(0f, 90f, elapsed / halfDuration);
            transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }

        ApplyCardFace(showFront);

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float angle = Mathf.Lerp(90f, 0f, elapsed / halfDuration);
            transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }

        transform.localRotation = Quaternion.identity;
        isFlipping = false;
        flipCoroutine = null;
    }

    // Ngatur gambar mana yang ditampilin (depan = ikon asli, belakang = punggung kartu)
    private void ApplyCardFace(bool showFront)
    {
        if (iconImage == null) return;

        if (showFront)
        {
            iconImage.enabled = true;
            iconImage.sprite = iconSprite;
        }
        else
        {
            if (hiddenSprite != null)
            {
                iconImage.enabled = true;
                iconImage.sprite = hiddenSprite;
            }
            else
            {
                iconImage.enabled = false;
            }
        }
    }

    // Dipanggil pas pasangan kartu ketemu biar memudar halus dan gak bisa diklik lagi
    public void SetMatched()
    {
        IsMatched = true;
        isSelected = false;

        // Matiin komponen Button biar gak bisa diklik, tapi warnanya gak berubah abu-abu kusam bawaan Unity
        if (cardButton != null)
            cardButton.enabled = false;

        StartCoroutine(FadeMatchedRoutine());
    }

    // Coroutine buat nurunin alpha kartu pelan-pelan biar transisinya mulus
    private IEnumerator FadeMatchedRoutine()
    {
        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, matchedAlpha, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = matchedAlpha;
    }
}