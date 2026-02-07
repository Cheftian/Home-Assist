using System.Collections.Generic;
using UnityEngine;
using TMPro; 
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] private GameObject dialoguePanel; 
    [SerializeField] private TextMeshProUGUI dialogueText; 

    [System.Serializable]
    public struct DialogueEntry {
        public string id;
        [TextArea(3, 5)] public string text;
    }
    public List<DialogueEntry> dialogueList;

    private Dictionary<string, string> _dialogueDictionary;
    public bool IsDialogueActive { get; private set; }
    
    private float _lastOpenTime; 
    
    // VARIABEL BARU: Untuk menyimpan antrean dialog berikutnya
    private string _queuedNextDialogueID; 

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        _dialogueDictionary = new Dictionary<string, string>();
        foreach (var entry in dialogueList)
        {
            if (!_dialogueDictionary.ContainsKey(entry.id))
                _dialogueDictionary.Add(entry.id, entry.text);
        }

        HideDialogue(); 
    }

    void Update()
    {
        if (IsDialogueActive)
        {
            // Cooldown agar tidak langsung tertutup saat diklik
            if (Time.time - _lastOpenTime < 0.2f) return;

            if (Input.anyKeyDown || Input.GetMouseButtonDown(0)) 
            {
                TryAdvanceDialogue(); // <--- Ganti HideDialogue() jadi fungsi baru ini
            }
        }
    }

    // UPDATE FUNGSI INI: Tambahkan parameter opsional 'nextId'
    public void ShowDialogue(string id, string nextId = "")
    {
        if (NarrationManager.Instance != null && NarrationManager.Instance.IsNarrationActive) return;
        if (_dialogueDictionary.ContainsKey(id))
        {
            // Kita buat array sementara berisi ID suara yang mau diacak
                string[] girlVoices = { "girl1", "girl2", "girl3", "girl4" };
                
                // Panggil AudioManager
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayRandomSFXFromList(girlVoices);
                }
            dialogueText.text = _dialogueDictionary[id];
            dialoguePanel.SetActive(true);
            IsDialogueActive = true;
            
            _lastOpenTime = Time.time; 
            
            // Simpan ID berikutnya (bisa string kosong kalau tidak ada lanjutannya)
            _queuedNextDialogueID = nextId; 
        }
        else
        {
            Debug.LogWarning($"Dialog ID '{id}' tidak ditemukan!");
        }
    }

    // FUNGSI BARU: Logika Cerdas untuk Lanjut atau Tutup
    public void TryAdvanceDialogue()
    {
        // Cek apakah ada dialog antrean?
        if (!string.IsNullOrEmpty(_queuedNextDialogueID))
        {
            // Jika ada, tampilkan dialog kedua
            // Kita panggil ShowDialogue lagi, tapi nextId-nya dikosongkan (biar gak looping)
            ShowDialogue(_queuedNextDialogueID, ""); 
        }
        else
        {
            // Jika tidak ada antrean, baru tutup panelnya
            HideDialogue();
        }
    }

    public void HideDialogue()
    {
        if(dialoguePanel != null) dialoguePanel.SetActive(false);
        IsDialogueActive = false;
        _queuedNextDialogueID = ""; // Pastikan antrean bersih saat ditutup paksa
    }
}