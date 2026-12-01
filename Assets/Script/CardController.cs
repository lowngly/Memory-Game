using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardController : MonoBehaviour
{
    [Header("Referensi Objek")]
    [SerializeField] private Card cardPrefab;
    [SerializeField] private Transform gridContainer;

    [Header("Daftar Ikon Pasangan")]
    [SerializeField] private Sprite[] iconSprites;

    private List<Sprite> spritePairs = new List<Sprite>();
    private Card firstSelected;
    private Card secondSelected;
    private int matchedPairs = 0;
    private bool isChecking = false; // Mencegah pemain klik kartu ke-3 saat sedang mengecek

    private void Start()
    {
        PreparePairs();
        CreateCards();
    }

    // 1. Menggandakan setiap ikon menjadi 2 lalu mengacak urutannya
    private void PreparePairs()
    {
        spritePairs.Clear();

        for (int i = 0; i < iconSprites.Length; i++)
        {
            spritePairs.Add(iconSprites[i]);
            spritePairs.Add(iconSprites[i]);
        }

        // Algoritma Fisher-Yates Shuffle untuk mengacak posisi kartu
        for (int i = spritePairs.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Sprite temp = spritePairs[i];
            spritePairs[i] = spritePairs[randomIndex];
            spritePairs[randomIndex] = temp;
        }
    }

    // 2. Memunculkan (Instantiate) kartu ke dalam GridContainer
    private void CreateCards()
    {
        for (int i = 0; i < spritePairs.Count; i++)
        {
            Card newCard = Instantiate(cardPrefab, gridContainer);
            newCard.SetupCard(spritePairs[i], this);
        }
    }

    // 3. Logika saat pemain memilih kartu
    public void OnCardSelected(Card card)
    {
        // Abaikan klik jika sedang mengecek pasangan atau kartu sudah terbuka
        if (isChecking || card.IsSelected) return;

        if (firstSelected == null)
        {
            firstSelected = card;
            firstSelected.Show();
        }
        else if (secondSelected == null)
        {
            secondSelected = card;
            secondSelected.Show();
            StartCoroutine(CheckMatch());
        }
    }

    // 4. Mengecek apakah 2 kartu yang terbuka memiliki ikon yang sama
    private IEnumerator CheckMatch()
    {
        isChecking = true;

        // Beri jeda 0.7 detik agar pemain sempat melihat gambar kartu kedua
        yield return new WaitForSeconds(0.7f);

        if (firstSelected.RevealedSprite == secondSelected.RevealedSprite)
        {
            // Cocok! Biarkan tetap terbuka
            matchedPairs++;

            // Cek apakah semua pasangan sudah ditemukan
            if (matchedPairs >= spritePairs.Count / 2)
            {
                StartCoroutine(WinCelebration());
            }
        }
        else
        {
            // Tidak cocok! Tutup kembali kedua kartu
            firstSelected.Hide();
            secondSelected.Hide();
        }

        firstSelected = null;
        secondSelected = null;
        isChecking = false;
    }

    // 5. Animasi perayaan saat semua kartu berhasil dicocokkan
    private IEnumerator WinCelebration()
    {
        Debug.Log("Selamat! Semua pasangan kartu berhasil ditemukan!");

        float duration = 0.25f;
        float elapsed = 0f;
        Vector3 originalScale = gridContainer.localScale;
        Vector3 targetScale = originalScale * 1.1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            gridContainer.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / duration);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            gridContainer.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / duration);
            yield return null;
        }
    }
}