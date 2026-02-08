using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class MonitorGlitch : MonoBehaviour
{
    [Header("Special Dialogues")]
    [Tooltip("Dialog Normal (Klik 1 & 2)")]
    public string normalDialogueID;

    [Tooltip("Dialog Peringatan 1 (Klik ke-3)")]
    public string glitchStage1ID;

    [Tooltip("Dialog Peringatan 2 (Klik ke-4)")]
    public string glitchStage2ID;

    [Tooltip("Dialog Terakhir sebelum Crash (Klik ke-5)")]
    public string finalCrashID;

    private int _clickCount = 0;

    void OnMouseDown()
    {
        if (GameManager.Instance.IsGamePaused || !GameManager.Instance.IsPlaying) return;
        // Cegah interaksi kalau dialog sedang tampil
        if (NarrationManager.Instance != null && NarrationManager.Instance.IsNarrationActive) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

        _clickCount++; // Tambah hitungan klik
        TriggerBehavior();
    }

    void TriggerBehavior()
    {
        // Logika Percabangan Berdasarkan Jumlah Klik
        if (_clickCount < 3)
        {
            // Klik 1 & 2: Normal
            DialogueManager.Instance.ShowDialogue(normalDialogueID);
        }
        else if (_clickCount == 3)
        {
            // Klik 3: Peringatan Pertama
            DialogueManager.Instance.ShowDialogue(glitchStage1ID);
        }
        else if (_clickCount == 4)
        {
            // Klik 4: Peringatan Kedua (Makin Parah)
            DialogueManager.Instance.ShowDialogue(glitchStage2ID);
        }
        else if (_clickCount >= 5)
        {
            // Klik 5: Crash & Keluar Game
            DialogueManager.Instance.ShowDialogue(finalCrashID);
            
            // Jalankan Coroutine untuk menunggu dialog ditutup, baru keluar game
            StartCoroutine(WaitAndQuitGame());
        }
    }

    // Coroutine Khusus: Nunggu Player selesai baca, baru tutup aplikasi
    IEnumerator WaitAndQuitGame()
    {
        // 1. Tunggu sebentar biar dialog sempat muncul statusnya
        yield return new WaitForSeconds(0.5f);

        // 2. Tunggu sampai Player menutup dialog (Klik layar)
        // Kita cek terus status IsDialogueActive setiap frame
        while (DialogueManager.Instance.IsDialogueActive)
        {
            yield return null; // Tunggu frame berikutnya
        }

        // 3. Setelah dialog tertutup... KELUAR!
        Debug.Log("SYSTEM CRASH! QUITTING APPLICATION...");

        string currentScene = SceneManager.GetActiveScene().name;

        // 2. Muat ulang scene tersebut (Restart)
        SceneManager.LoadScene(currentScene);
    }
}