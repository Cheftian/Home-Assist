using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    // --- STRUKTUR DATA ---
    [System.Serializable]
    public class SoundData
    {
        public string id;             // ID Unik (misal: "bgm_main", "sfx_jump")
        public AudioClip clip;        // File Audionya
        [Range(0f, 1f)] public float volume = 1f; // Volume individual
        [Range(0.1f, 3f)] public float pitch = 1f; // Kecepatan/Nada (Default 1)
    }

    [Header("Audio Sources")]
    [Tooltip("Source khusus lagu (Looping)")]
    public AudioSource bgmSource; 
    
    [Tooltip("Source khusus efek (One Shot / Bisa numpuk)")]
    public AudioSource sfxSource; 

    [Header("Library")]
    public List<SoundData> bgmLibrary; // Masukkan semua lagu di sini
    public List<SoundData> sfxLibrary; // Masukkan semua efek suara di sini

    // Dictionary untuk pencarian cepat (Biar game gak berat nyari ID)
    private Dictionary<string, SoundData> _bgmDict;
    private Dictionary<string, SoundData> _sfxDict;

    void Awake()
    {
        // Singleton Pattern + DontDestroyOnLoad
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Audio Manager hidup terus antar scene
            InitializeDictionaries();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeDictionaries()
    {
        _bgmDict = new Dictionary<string, SoundData>();
        _sfxDict = new Dictionary<string, SoundData>();

        foreach (var s in bgmLibrary)
        {
            if (!_bgmDict.ContainsKey(s.id)) _bgmDict.Add(s.id, s);
        }

        foreach (var s in sfxLibrary)
        {
            if (!_sfxDict.ContainsKey(s.id)) _sfxDict.Add(s.id, s);
        }
    }

    // --- FUNGSI PUBLIC (Panggil dari Script Lain) ---

    // 1. Putar Musik (BGM)
    public void PlayBGM(string id)
    {
        if (_bgmDict.TryGetValue(id, out SoundData sound))
        {
            // Kalau lagunya sama, jangan di-restart (biar mulus)
            if (bgmSource.clip == sound.clip && bgmSource.isPlaying) return;

            bgmSource.clip = sound.clip;
            bgmSource.volume = sound.volume;
            bgmSource.pitch = sound.pitch;
            bgmSource.loop = true; // BGM selalu loop
            bgmSource.Play();
        }
        else
        {
            Debug.LogWarning($"AudioManager: BGM ID '{id}' tidak ditemukan!");
        }
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    // 2. Putar Efek Suara (SFX)
    public void PlaySFX(string id)
    {
        if (_sfxDict.TryGetValue(id, out SoundData sound))
        {
            // PlayOneShot membolehkan suara bertumpuk (misal: ledakan beruntun)
            sfxSource.pitch = sound.pitch; // Reset pitch ke default
            sfxSource.PlayOneShot(sound.clip, sound.volume);
        }
        else
        {
            Debug.LogWarning($"AudioManager: SFX ID '{id}' tidak ditemukan!");
        }
    }

    // 3. Putar SFX dengan Pitch Acak (Cocok buat suara ketikan / Blup-blup)
    // Biar gak terdengar robotik
    public void PlaySFXRandomPitch(string id, float minPitch = 0.8f, float maxPitch = 1.2f)
    {
        if (_sfxDict.TryGetValue(id, out SoundData sound))
        {
            sfxSource.pitch = Random.Range(minPitch, maxPitch);
            sfxSource.PlayOneShot(sound.clip, sound.volume);
        }
    }

    public void PlayRandomSFXFromList(string[] soundIDs, float minPitch = 0.9f, float maxPitch = 1.1f)
    {
        if (soundIDs == null || soundIDs.Length == 0) return;

        // 1. Pilih ID secara acak
        int randomIndex = Random.Range(0, soundIDs.Length);
        string selectedID = soundIDs[randomIndex];

        // 2. Mainkan dengan Pitch Acak (biar natural kayak ngomong)
        PlaySFXRandomPitch(selectedID, minPitch, maxPitch);
    }
}