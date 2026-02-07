using UnityEngine;
using System.Collections;

public class SceneStartTrigger : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("ID Narasi yang ingin dijalankan saat scene mulai")]
    public string narrationID = "prologue"; 

    [Tooltip("Berapa detik jeda sebelum narasi muncul? (Biar gak kaget)")]
    public float startDelay = 1.0f;

    // Supaya trigger ini cuma jalan sekali
    private bool _hasTriggered = false;

    IEnumerator Start()
    {
        // Tunggu sebentar (biar scene loading/fade-in selesai dulu)
        yield return new WaitForSeconds(startDelay);
        AudioManager.Instance.PlayBGM("bgm");

        if (!_hasTriggered)
        {
            // Panggil Narasi Prologue
            if (NarrationManager.Instance != null)
            {
                NarrationManager.Instance.StartNarration(narrationID);
                _hasTriggered = true;
            }
            else
            {
                Debug.LogWarning("NarrationManager belum siap/tidak ditemukan!");
            }
        }
    }
}