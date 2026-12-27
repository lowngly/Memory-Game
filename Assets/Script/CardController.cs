using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardController : MonoBehaviour
{
    [Header("Referensi Objek & Aset")]
    [SerializeField] private Card cardPrefab;
    [SerializeField] private Transform gridContainer;
    [SerializeField] private Sprite[] cardSprites; // Daftar gambar unik (otomatis digandain jadi pasangan)

    [Header("Pengaturan Gameplay")]
    [SerializeField] private float flipBackDelay = 0.6f; // Jeda sebelum kartu ketutup lagi kalo salah tebak

    [Header("Jeda Animasi Kartu")]
    [SerializeField] private float spawnStaggerDelay = 0.05f; // Jeda antrean tiap kartu pas baru muncul
    [SerializeField] private float winStaggerDelay = 0.04f;   // Jeda antrean tiap kartu pas ilang menang

    private List<Sprite> spritePairs = new List<Sprite>();
    private List<Card> spawnedCards = new List<Card>();
    private Card firstSelected;
    private Card secondSelected;
    private bool isChecking = false;
    private int matchedPairs = 0;

    private void Start()
    {
        PrepareSprites();
        SpawnCards();
    }

    // Gandain tiap gambar jadi 2 biar punya pasangan, terus acak urutannya
    private void PrepareSprites()
    {
        spritePairs.Clear();

        for (int i = 0; i < cardSprites.Length; i++)
        {
            spritePairs.Add(cardSprites[i]);
            spritePairs.Add(cardSprites[i]);
        }

        // Acak posisi gambar pake algoritma Fisher-Yates biar susunannya selalu beda tiap mulai
        for (int i = spritePairs.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Sprite temp = spritePairs[i];
            spritePairs[i] = spritePairs[randomIndex];
            spritePairs[randomIndex] = temp;
        }
    }

    // Munculin semua kartu satu per satu dengan jeda antrean
    private void SpawnCards()
    {
        spawnedCards.Clear();

        for (int i = 0; i < spritePairs.Count; i++)
        {
            Card newCard = Instantiate(cardPrefab, gridContainer);
            newCard.Setup(spritePairs[i], this);
            newCard.PlayAppearAnimation(i * spawnStaggerDelay);
            spawnedCards.Add(newCard);
        }

        // Kunci klik sebentar sampai kartu terakhir selesai muncul biar gak bisa dicuri klik
        if (spawnedCards.Count > 0)
        {
            float totalSpawnTime = (spawnedCards.Count - 1) * spawnStaggerDelay + spawnedCards[0].AppearDuration;
            StartCoroutine(UnlockBoardAfterIntro(totalSpawnTime));
        }
    }

    private IEnumerator UnlockBoardAfterIntro(float waitTime)
    {
        isChecking = true;
        yield return new WaitForSeconds(waitTime);
        isChecking = false;
    }

    // Nerima laporan klik dari kartu yang dipencet pemain
    public void SelectCard(Card card)
    {
        // Cegah pemain ngeklik kartu pas animasi intro jalan atau pas lagi ngecek 2 kartu
        if (isChecking) return;

        if (firstSelected == null)
        {
            firstSelected = card;
            firstSelected.Show();
        }
        else if (secondSelected == null && card != firstSelected)
        {
            secondSelected = card;
            secondSelected.Show();
            StartCoroutine(CheckMatchRoutine());
        }
    }

    // Ngecek apakah 2 kartu yang kebuka gambarnya sama atau beda
    private IEnumerator CheckMatchRoutine()
    {
        isChecking = true;

        // Tunggu sampai animasi muter kartu kedua selesai dulu
        yield return new WaitForSeconds(secondSelected.FlipDuration + 0.05f);

        if (firstSelected.IconSprite == secondSelected.IconSprite)
        {
            AudioManager.Instance?.PlayMatchFound();
            firstSelected.SetMatched();
            secondSelected.SetMatched();
            matchedPairs++;

            // Kalo semua pasangan udah ketemu, jalanin animasi semua kartu ilang
            if (matchedPairs >= cardSprites.Length)
            {
                firstSelected = null;
                secondSelected = null;
                StartCoroutine(WinDisappearRoutine());
                yield break;
            }
        }
        else
        {
            AudioManager.Instance?.PlayMismatch();

            // Kalo salah, tunggu bentar biar pemain bisa ngafalin posisinya sebelum muter nutup lagi
            yield return new WaitForSeconds(flipBackDelay);

            firstSelected.Hide();
            secondSelected.Hide();
        }

        // Reset pilihan buat giliran nebak berikutnya
        firstSelected = null;
        secondSelected = null;
        isChecking = false;
    }

    // Bikin semua kartu maju dikit terus mengecil ilang satu-satu pas menang
    private IEnumerator WinDisappearRoutine()
    {
        // Kasih jeda dikit biar efek memudar kartu terakhir kelihatan dulu
        yield return new WaitForSeconds(0.35f);

        AudioManager.Instance?.PlayWinFanfare();

        for (int i = 0; i < spawnedCards.Count; i++)
        {
            spawnedCards[i].PlayDisappearAnimation(i * winStaggerDelay);
        }

        // Tunggu sampai kartu terakhir bener-bener ilang
        if (spawnedCards.Count > 0)
        {
            float totalDisappearTime = (spawnedCards.Count - 1) * winStaggerDelay + spawnedCards[0].DisappearDuration;
            yield return new WaitForSeconds(totalDisappearTime);
        }

        Debug.Log("Menang! Semua kartu udah bersih dari layar!");
        // Nanti kalo mau munculin Panel Menang / Tombol Restart atau balik ke scene lain, taruh di baris ini
    }
}