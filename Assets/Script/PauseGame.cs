using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class PauseGame : MonoBehaviour
{
void OnMouseDown()
    {
        if (GameManager.Instance.IsGamePaused || !GameManager.Instance.IsPlaying) return;
        // PENTING: Cek jika dialog sedang aktif (Biar gak tabrakan)
        if (NarrationManager.Instance != null && NarrationManager.Instance.IsNarrationActive) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

        // 2. Panggil GameManager untuk Pause
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
            
            // Debugging
            Debug.Log("Game Dipause! Memunculkan Menu...");
        }
        else
        {
            Debug.LogWarning("GameManager belum dipasang di scene!");
        }
    }
}
