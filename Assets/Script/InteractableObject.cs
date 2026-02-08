using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class InteractableObject : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [Tooltip("ID Dialog Utama")]
    public string dialogueID;

    [Tooltip("OPSIONAL: Isi jika ingin ada dialog kedua setelah yang pertama selesai")]
    public string secondDialogueID; 

    [Header("Visual Toggle Settings (Opsional)")]
    [Tooltip("Biarkan kosong jika objek ini TIDAK berubah wujud")]
    public GameObject stateObjectA; 
    [Tooltip("Biarkan kosong jika objek ini TIDAK berubah wujud")]
    public GameObject stateObjectB; 
    
    [Tooltip("Centang jika ingin mulai dari State A aktif")]
    public bool startWithStateA = true;

    private int _interactionCount = 0;
    private bool _isStateAActive;

    void Start()
    {
        // Cek apakah visualnya diisi?
        if (stateObjectA != null && stateObjectB != null)
        {
            _isStateAActive = startWithStateA;
            UpdateVisuals();
        }
    }

    void OnMouseDown()
    {
        if (GameManager.Instance.IsGamePaused || !GameManager.Instance.IsPlaying) return;
        if (NarrationManager.Instance != null && NarrationManager.Instance.IsNarrationActive) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;
        Interact();
    }

    void Interact()
    {
        _interactionCount++; 

        // Cek apakah ini objek yang bisa berubah wujud?
        bool isToggleObject = (stateObjectA != null && stateObjectB != null);

        // 1. Logika Ganti Wujud (Hanya jalan kalau visualnya ada)
        if (isToggleObject)
        {
            _isStateAActive = !_isStateAActive; 
            UpdateVisuals();
        }

        // 2. Logika Dialog (DIPERBARUI)
        // Kondisi Muncul:
        // A. Jika ini objek STATIS (bukan toggle) -> SELALU MUNCUL (True)
        // B. Jika ini objek TOGGLE -> Hanya muncul di klik GANJIL
        if (!isToggleObject || _interactionCount % 2 != 0)
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.ShowDialogue(dialogueID, secondDialogueID);
            }
        }
    }

    void UpdateVisuals()
    {
        if (stateObjectA != null) stateObjectA.SetActive(_isStateAActive);
        if (stateObjectB != null) stateObjectB.SetActive(!_isStateAActive);
    }

    
}