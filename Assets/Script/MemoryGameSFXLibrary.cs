using UnityEngine;

[CreateAssetMenu(fileName = "MemoryGameSFXLibrary", menuName = "Camei/SFX Library")]
public class MemoryGameSFXLibrary : ScriptableObject
{
    [Header("Main Menu")]
    public AudioClip startPlay;

    [Header("Card Animations")]
    public AudioClip[] cardAppear;
    public AudioClip[] cardFlipOpen;
    public AudioClip[] cardFlipClose;

    [Header("Match & Mismatch")]
    public AudioClip[] matchFound;
    public AudioClip[] mismatchSoft;

    [Header("Win Sequence")]
    public AudioClip[] winDisappearPop;
    public AudioClip winFanfare;

    [Header("Volume Controls")]
    [Range(0f, 1f)] public float masterSfxVolume = 0.9f;
    [Range(0f, 1f)] public float cardAppearVolume = 0.65f;
    [Range(0f, 1f)] public float cardFlipOpenVolume = 0.78f;
    [Range(0f, 1f)] public float cardFlipCloseVolume = 0.60f;
    [Range(0f, 1f)] public float matchVolume = 0.90f;
    [Range(0f, 1f)] public float mismatchVolume = 0.72f;
    [Range(0f, 1f)] public float winPopVolume = 0.68f;
    [Range(0f, 1f)] public float winFanfareVolume = 0.95f;
}
