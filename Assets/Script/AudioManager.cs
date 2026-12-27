using UnityEngine;

/// <summary>
/// Singleton audio manager untuk Camei (Memory-Game).
/// Otomatis hidup lintas scene (DontDestroyOnLoad) dan menggunakan
/// variasi anti-repetisi + sedikit pitch jitter biar suara tetap cute & segar.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private MemoryGameSFXLibrary library;

    private AudioSource sfxSource;
    private AudioSource uiSource;

    // Anti-repetisi: simpan index terakhir tiap kategori biar gak keluar klip yang sama berurutan
    private int lastAppearIdx = -1;
    private int lastFlipOpenIdx = -1;
    private int lastFlipCloseIdx = -1;
    private int lastMatchIdx = -1;
    private int lastMismatchIdx = -1;
    private int lastWinPopIdx = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoBootstrap()
    {
        if (Instance != null) return;

        GameObject go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        uiSource = gameObject.AddComponent<AudioSource>();
        uiSource.playOnAwake = false;
        uiSource.spatialBlend = 0f;

        if (library == null)
            library = Resources.Load<MemoryGameSFXLibrary>("MemoryGameSFXLibrary");
    }

    private AudioClip PickNoRepeat(AudioClip[] clips, ref int lastIndex)
    {
        if (clips == null || clips.Length == 0) return null;
        if (clips.Length == 1)
        {
            lastIndex = 0;
            return clips[0];
        }

        int idx;
        do
        {
            idx = Random.Range(0, clips.Length);
        } while (idx == lastIndex);

        lastIndex = idx;
        return clips[idx];
    }

    private void PlayOneShotWithPitch(AudioSource source, AudioClip clip, float volume, float pitchMin, float pitchMax)
    {
        if (clip == null || source == null || library == null) return;

        source.pitch = Random.Range(pitchMin, pitchMax);
        source.PlayOneShot(clip, Mathf.Clamp01(volume * library.masterSfxVolume));
    }

    public void PlayStartGame()
    {
        if (library == null || library.startPlay == null) return;
        uiSource.pitch = 1f;
        uiSource.PlayOneShot(library.startPlay, Mathf.Clamp01(library.masterSfxVolume));
    }

    public void PlayCardAppear()
    {
        if (library == null) return;
        AudioClip clip = PickNoRepeat(library.cardAppear, ref lastAppearIdx);
        PlayOneShotWithPitch(sfxSource, clip, library.cardAppearVolume, 0.96f, 1.07f);
    }

    public void PlayCardFlipOpen()
    {
        if (library == null) return;
        AudioClip clip = PickNoRepeat(library.cardFlipOpen, ref lastFlipOpenIdx);
        PlayOneShotWithPitch(sfxSource, clip, library.cardFlipOpenVolume, 0.97f, 1.05f);
    }

    public void PlayCardFlipClose()
    {
        if (library == null) return;
        AudioClip clip = PickNoRepeat(library.cardFlipClose, ref lastFlipCloseIdx);
        PlayOneShotWithPitch(sfxSource, clip, library.cardFlipCloseVolume, 0.95f, 1.03f);
    }

    public void PlayMatchFound()
    {
        if (library == null) return;
        AudioClip clip = PickNoRepeat(library.matchFound, ref lastMatchIdx);
        // Jaga nada kalimba tetap konsisten/in-tune (jitter super halus atau tepat 1.0)
        PlayOneShotWithPitch(uiSource, clip, library.matchVolume, 1.0f, 1.0f);
    }

    public void PlayMismatch()
    {
        if (library == null) return;
        AudioClip clip = PickNoRepeat(library.mismatchSoft, ref lastMismatchIdx);
        PlayOneShotWithPitch(uiSource, clip, library.mismatchVolume, 1.0f, 1.0f);
    }

    public void PlayWinDisappearPop()
    {
        if (library == null) return;
        AudioClip clip = PickNoRepeat(library.winDisappearPop, ref lastWinPopIdx);
        PlayOneShotWithPitch(sfxSource, clip, library.winPopVolume, 0.96f, 1.08f);
    }

    public void PlayWinFanfare()
    {
        if (library == null || library.winFanfare == null) return;
        uiSource.pitch = 1f;
        uiSource.PlayOneShot(library.winFanfare, Mathf.Clamp01(library.winFanfareVolume * library.masterSfxVolume));
    }
}
