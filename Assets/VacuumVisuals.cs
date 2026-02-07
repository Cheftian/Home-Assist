using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class VacuumVisuals : MonoBehaviour
{
    [Header("Koleksi Kostum Vakum (Isi 5 Fase)")]
    // Array untuk menyimpan 5 gambar. 
    // Element 0 = Fase 1, Element 1 = Fase 2, dst.
    public Sprite[] vacuumPhases; 

    private SpriteRenderer _sr;
    private int _currentPhaseIndex = 0;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        // Pastikan mulai dari Fase 1 (Index 0)
        SetPhase(1);
    }

    // Fungsi Publik: Bisa dipanggil oleh Script ColdTrigger atau script lain
    // Masukkan angka 1 sampai 5
    public void SetPhase(int phaseNumber)
    {
        // Validasi biar gak error kalau lupa isi sprite
        if (vacuumPhases == null || vacuumPhases.Length == 0) return;

        // Konversi dari "Fase 1-5" ke "Index 0-4"
        int index = phaseNumber - 1;

        // Pastikan index valid (tidak minus, tidak lebih dari jumlah gambar)
        if (index >= 0 && index < vacuumPhases.Length)
        {
            if (vacuumPhases[index] != null)
            {
                _sr.sprite = vacuumPhases[index];
                _currentPhaseIndex = index;
                Debug.Log($"Vakum berubah ke Fase {phaseNumber}");
            }
        }
        else
        {
            Debug.LogWarning($"Fase {phaseNumber} tidak ditemukan! Cek Inspector.");
        }
    }

    // Fungsi buat ngecek fase sekarang (opsional, siapa tau butuh)
    public int GetCurrentPhase()
    {
        return _currentPhaseIndex + 1;
    }
}