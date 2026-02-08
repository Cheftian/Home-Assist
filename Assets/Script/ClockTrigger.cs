using UnityEngine;
using System.Collections;

public class ClockTrigger : MonoBehaviour
{
    [Header("Visual Jam")]
    public GameObject clockBase;   // Jam Mati
    public GameObject clockRinging; // Jam Nyala (Animasi/Sprite beda)

    [Header("Narasi")]
    public string firstInteractID; // Narasi: "Jamnya rusak..."
    public string ringingID;       // Narasi: "KRINGGG!!!"

    [Header("Connections")]
    public CatEventManager catManager; // Sambungkan ke Script Kucing

    private bool _hasInteractedOnce = false;
    private bool _isRinging = false;

    void OnMouseDown()
    {
        if (GameManager.Instance.IsGamePaused || !GameManager.Instance.IsPlaying) return;
        // Cegah spam klik saat sedang berdering
        if (_isRinging || (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)) return;

        Interact();
    }

    void Interact()
    {
        if (!_hasInteractedOnce)
        {
            // INTERAKSI PERTAMA: Cuma Narasi, tidak ada perubahan
            if (DialogueManager.Instance != null)
                DialogueManager.Instance.ShowDialogue(firstInteractID);
            
            _hasInteractedOnce = true;
        }
        else
        {
            // INTERAKSI KEDUA dst: Jam Nyala -> Trigger Kucing
            StartCoroutine(RingSequence());
        }
    }

    IEnumerator RingSequence()
    {
        _isRinging = true;

        // 1. Visual Jam Nyala
        if (clockBase != null) clockBase.SetActive(false);
        if (clockRinging != null) clockRinging.SetActive(true);

        // 2. Narasi Jam Nyala
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowDialogue(ringingID);

        // 3. TRIGGER KUCING: "Bangun woi!"
        // Kita panggil fungsi di script kucing
        if (catManager != null)
        {
            catManager.TriggerClockShock();
        }

        // 4. Tunggu sebentar (misal 3 detik berdering)
        yield return new WaitForSeconds(3.0f);

        // 5. Visual Jam Mati Otomatis
        if (clockRinging != null) clockRinging.SetActive(false);
        if (clockBase != null) clockBase.SetActive(true);

        _isRinging = false;
    }
}