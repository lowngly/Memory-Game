using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    [Header("Komponen UI Kartu")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite hiddenSprite; // Gambar saat kartu tertutup

    private Sprite revealedSprite; // Gambar ikon asli kartu ini
    private CardController controller;
    private bool isSelected = false;

    // Property read-only (Encapsulation) agar bisa dibaca CardController tanpa diubah sembarangan
    public bool IsSelected => isSelected;
    public Sprite RevealedSprite => revealedSprite;

    // Dipanggil oleh CardController saat kartu pertama kali dibuat
    public void SetupCard(Sprite icon, CardController cardController)
    {
        revealedSprite = icon;
        controller = cardController;
        iconImage.sprite = hiddenSprite;
        isSelected = false;
    }

    // Dipanggil saat tombol kartu diklik pemain
    public void OnCardClick()
    {
        if (controller != null)
        {
            controller.OnCardSelected(this);
        }
    }

    // Membuka kartu dengan animasi putar
    public void Show()
    {
        isSelected = true;
        StopAllCoroutines();
        StartCoroutine(FlipAnimation(revealedSprite));
    }

    // Menutup kembali kartu jika tidak cocok
    public void Hide()
    {
        isSelected = false;
        StopAllCoroutines();
        StartCoroutine(FlipAnimation(hiddenSprite));
    }

    // Animasi membalik kartu pada sumbu Y (0 -> 90 derajat ganti gambar -> kembali ke 0)
    private IEnumerator FlipAnimation(Sprite targetSprite)
    {
        float duration = 0.15f;
        float elapsed = 0f;

        // Putar kartu menyamping hingga 90 derajat
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float angle = Mathf.Lerp(0f, 90f, elapsed / duration);
            transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }

        // Ganti gambar di tengah putaran agar tidak terlihat terbalik/mirror
        iconImage.sprite = targetSprite;

        // Putar kembali ke posisi menghadap depan (0 derajat)
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float angle = Mathf.Lerp(90f, 0f, elapsed / duration);
            transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            yield return null;
        }

        transform.localRotation = Quaternion.identity;
    }
}