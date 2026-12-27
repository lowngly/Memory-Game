#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Otomatis membuat dan mengisi Assets/Resources/MemoryGameSFXLibrary.asset
/// dari WAV yang ada di Assets/Audio/SFX/ begitu Unity selesai compile.
/// Jadi kamu tinggal pencet Play tanpa drag-and-drop manual!
/// </summary>
[InitializeOnLoad]
public static class MemoryGameAudioSetup
{
    private const string ResourceFolder = "Assets/Resources";
    private const string AssetPath = "Assets/Resources/MemoryGameSFXLibrary.asset";
    private const string SfxRoot = "Assets/Audio/SFX";

    static MemoryGameAudioSetup()
    {
        EditorApplication.delayCall += EnsureLibraryPopulated;
    }

    [MenuItem("Tools/Camei/Rebuild SFX Library")]
    public static void EnsureLibraryPopulated()
    {
        if (!AssetDatabase.IsValidFolder(SfxRoot)) return;

        if (!AssetDatabase.IsValidFolder(ResourceFolder))
            AssetDatabase.CreateFolder("Assets", "Resources");

        MemoryGameSFXLibrary lib = AssetDatabase.LoadAssetAtPath<MemoryGameSFXLibrary>(AssetPath);
        if (lib == null)
        {
            lib = ScriptableObject.CreateInstance<MemoryGameSFXLibrary>();
            AssetDatabase.CreateAsset(lib, AssetPath);
        }

        lib.startPlay = LoadClip($"{SfxRoot}/UI_Start/ui_start_play.wav");
        lib.cardAppear = LoadClips($"{SfxRoot}/Card_Appear", "card_appear_");
        lib.cardFlipOpen = LoadClips($"{SfxRoot}/Card_Flip", "card_flip_open_");
        lib.cardFlipClose = LoadClips($"{SfxRoot}/Card_Flip", "card_flip_close_");
        lib.matchFound = LoadClips($"{SfxRoot}/Match", "match_found_");
        lib.mismatchSoft = LoadClips($"{SfxRoot}/Mismatch", "mismatch_soft_");
        lib.winDisappearPop = LoadClips($"{SfxRoot}/Win", "win_disappear_pop_");
        lib.winFanfare = LoadClip($"{SfxRoot}/Win/win_fanfare.wav");

        EditorUtility.SetDirty(lib);
        AssetDatabase.SaveAssets();
    }

    private static AudioClip LoadClip(string path)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    private static AudioClip[] LoadClips(string folder, string prefix)
    {
        if (!Directory.Exists(folder)) return new AudioClip[0];

        return Directory.GetFiles(folder, $"{prefix}*.wav")
            .OrderBy(p => p)
            .Select(p => p.Replace('\\', '/'))
            .Select(AssetDatabase.LoadAssetAtPath<AudioClip>)
            .Where(c => c != null)
            .ToArray();
    }
}
#endif
