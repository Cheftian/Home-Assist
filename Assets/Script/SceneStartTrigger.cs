using UnityEngine;
using System.Collections;

public class SceneStartTrigger : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("ID Narasi Prologue")]
    public string narrationID = "prologue_main"; 

    [Tooltip("Jeda waktu menunggu kamera naik ke atas (sesuaikan dengan speed kamera)")]
    public float cameraLiftDelay = 2.0f; // Biasanya 1.5 - 2 detik cukup

    // Flag supaya prologue cuma muncul sekali seumur hidup (per sesi main)
    private bool _hasTriggered = false;

    // HAPUS fungsi Start() bawaan Unity
    // GANTI dengan fungsi public ini:
    public void BeginPrologue()
    {
        // Hanya jalankan jika belum pernah ditrigger
        if (!_hasTriggered)
        {
            StartCoroutine(WaitCameraAndPlay());
        }
    }

    IEnumerator WaitCameraAndPlay()
    {
        // 1. Tunggu Kamera Naik (Lift Effect)
        yield return new WaitForSeconds(cameraLiftDelay);

        // 2. Mainkan BGM Gameplay (kalau belum nyala di GameManager)
        if (AudioManager.Instance != null) 
            AudioManager.Instance.PlayBGM("bgm_gameplay");

        // 3. Panggil Narasi
        if (NarrationManager.Instance != null)
        {
            NarrationManager.Instance.StartNarration(narrationID);
            _hasTriggered = true; // Kunci biar gak muncul lagi kalau balik ke menu
        }
        else
        {
            Debug.LogWarning("NarrationManager belum siap!");
        }
    }
}