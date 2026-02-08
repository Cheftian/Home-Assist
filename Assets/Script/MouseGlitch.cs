using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider2D))]
public class MouseGlitch : MonoBehaviour
{
    [Header("Dialogue IDs")]
    [Tooltip("Dialog Normal (Klik Pertama)")]
    public string normalDialogueID;

    [Tooltip("Dialog Saat Mouse Rusak (Kursor Hilang)")]
    public string glitchDialogueID;

    [Tooltip("Dialog Terakhir (Setelah Kursor Benar)")]
    public string finalDialogueID;

    private int _clickCount = 0;
    private BoxCollider2D _myCollider; // Referensi ke collider sendiri

    void Awake()
    {
        _myCollider = GetComponent<BoxCollider2D>();
    }

    void OnMouseDown()
    {
        if (GameManager.Instance.IsGamePaused || !GameManager.Instance.IsPlaying) return;
        // PENTING: Cek jika dialog sedang aktif (Biar gak tabrakan)
        if (NarrationManager.Instance != null && NarrationManager.Instance.IsNarrationActive) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

        Interact();
    }

    void Interact()
    {
        _clickCount++;

        if (_clickCount == 1)
        {
            // Klik 1: Normal
            DialogueManager.Instance.ShowDialogue(normalDialogueID);
        }
        else if (_clickCount == 2)
        {
            // Klik 2: KURSOR MATI (GLITCH)
            DialogueManager.Instance.ShowDialogue(glitchDialogueID);
            
            // Langsung matikan collider biar gak bisa diklik-klik lagi saat rusak
            _myCollider.enabled = false; 
            
            StartCoroutine(BreakCursorSequence());
        }
        else if (_clickCount == 3)
        {
            // Klik 3: Pesan Terakhir
            DialogueManager.Instance.ShowDialogue(finalDialogueID);
            
            // FINAL: Matikan collider SELAMANYA. Mouse jadi pajangan doang.
            _myCollider.enabled = false; 
        }
    }

    IEnumerator BreakCursorSequence()
    {
        // 1. Hilangkan Kursor
        Cursor.visible = false; 
        Cursor.lockState = CursorLockMode.Locked; // Kunci di tengah layar
        Debug.Log("MOUSE GLITCH: Cursor Hilang & Terkunci!");

        // 2. Tunggu sampai Player menutup dialog (Pakai Keyboard)
        // Kita kasih delay sedikit biar player gak sengaja nutup dialog instan
        yield return new WaitForSeconds(0.2f);

        // Tunggu selama dialog masih aktif...
        while (DialogueManager.Instance.IsDialogueActive)
        {
            yield return null; 
        }

        // 3. SEMBUHKAN KURSOR
        Cursor.visible = true; 
        Cursor.lockState = CursorLockMode.None; // Bebaskan geraknya
        
        // NYALAKAN LAGI Collider-nya biar bisa diklik untuk terakhir kali (Ending Mouse)
        _myCollider.enabled = true; 
        
        Debug.Log("MOUSE GLITCH: Cursor Sembuh!");
    }
}