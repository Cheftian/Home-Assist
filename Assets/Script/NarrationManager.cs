using UnityEngine;
using TMPro; // Wajib untuk TextMeshPro
using System.Collections.Generic;

public class NarrationManager : MonoBehaviour
{
    public static NarrationManager Instance;

    // --- STRUKTUR DATA ---
    public enum SpeakerType
    {
        Girl, // Karakter Cewe (Visual Muncul)
        AI    // Pemain (Visual Hilang, Teks Miring)
    }

    [System.Serializable]
    public struct DialogueLine
    {
        public SpeakerType speaker;
        [TextArea(3, 5)] public string message;
    }

    [System.Serializable]
    public struct NarrationSequence
    {
        public string id; // ID Unik (misal: "intro", "ending")
        public DialogueLine[] lines;
    }

    // --- REFERENSI UI ---
    [Header("UI Components")]
    public GameObject narrationPanel;    // Panel Hitam/Kotak Dialog Khusus Narasi
    public TextMeshProUGUI narrationText; // Teks TMP
    public GameObject girlVisual;        // Gambar Karakter Cewe di UI/Scene

    [Header("Database")]
    public List<NarrationSequence> narrations; // Isi cerita di sini

    // --- STATE ---
    private Queue<DialogueLine> _linesQueue;
    public bool IsNarrationActive { get; private set; } = false; // Flag Global

    private System.Action _onNarrationFinished;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        _linesQueue = new Queue<DialogueLine>();
        
        // Sembunyikan saat awal
        if (narrationPanel) narrationPanel.SetActive(false);
        if (girlVisual) girlVisual.SetActive(false);
    }

    void Update()
    {
        // Jika Narasi sedang aktif, dengarkan klik mouse/spasi untuk lanjut
        if (IsNarrationActive)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                DisplayNextLine();
            }
        }
    }

    // --- FUNGSI UTAMA ---

        public void StartNarration(string id, System.Action onFinished = null)
        {
        _onNarrationFinished = onFinished;
        NarrationSequence sequence = narrations.Find(n => n.id == id);

        if (string.IsNullOrEmpty(sequence.id))
        {
            Debug.LogWarning($"Narasi ID '{id}' tidak ditemukan!");
            return;
        }

        // 1. Matikan Input Game Lainnya (Freeze Game)
        IsNarrationActive = true;

        // 2. Siapkan Antrian
        _linesQueue.Clear();
        foreach (var line in sequence.lines)
        {
            _linesQueue.Enqueue(line);
        }

        // 3. Munculkan UI
        if (narrationPanel) narrationPanel.SetActive(true);

        // 4. Mulai
        DisplayNextLine();
    }

    public void DisplayNextLine()
    {
        if (_linesQueue.Count == 0)
        {
            EndNarration();
            return;
        }

        DialogueLine line = _linesQueue.Dequeue();

        // LOGIKA TAMPILAN
        if (line.speaker == SpeakerType.Girl)
        {
            // Cewe Ngomong: Visual ON, Teks Normal
            if (girlVisual) girlVisual.SetActive(true);
            // Kita buat array sementara berisi ID suara yang mau diacak
                string[] girlVoices = { "girl1", "girl2", "girl3", "girl4" };
                
                // Panggil AudioManager
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayRandomSFXFromList(girlVoices);
                }
            narrationText.text = line.message;
        }
        else // SpeakerType.AI
        {
            // AI Ngomong: Visual OFF, Teks Miring (Italic)
            if (girlVisual) girlVisual.SetActive(false);
            narrationText.text = $"<i>{line.message}</i>";
        }
    }

public void EndNarration()
    {
        IsNarrationActive = false;
        if (narrationPanel) narrationPanel.SetActive(false);
        if (girlVisual) girlVisual.SetActive(false);

        if (_onNarrationFinished != null)
        {
            _onNarrationFinished.Invoke(); // Jalankan fungsinya
            _onNarrationFinished = null;   // Kosongkan lagi biar aman
        }
    }
}