using UnityEngine;

public class VacuumPhaseTrigger : MonoBehaviour
{
    [Header("--- 1. REFERENCES ---")]
    [Tooltip("Objek Vakum yang bergerak (untuk cek posisi)")]
    public Transform vacuumTransform; 
    
    [Tooltip("Script Visual Vakum (untuk cek & ganti fase)")]
    public VacuumVisuals vacuumVisuals; 

    [Header("--- 2. CONDITIONS ---")]
    [Tooltip("Titik X/Y di mana trigger ini terjadi")]
    public Transform triggerPoint; 
    
    [Tooltip("Objek yang HARUS AKTIF supaya trigger ini jalan")]
    public GameObject requiredObject; 

    [Header("--- 3. PHASE SETTINGS ---")]
    [Tooltip("Syarat: Vakum harus di fase berapa? (Default 3)")]
    public int requiredCurrentPhase = 3; 
    
    [Tooltip("Hasil: Vakum berubah ke fase berapa? (Default 4)")]
    public int targetPhase = 4;

    [Header("--- 4. NARRATIVE ---")]
    public string dialogueID; // Narasi saat evolusi terjadi

    // State Internal
    private bool _hasTriggered = false; // Supaya cuma kejadian sekali

    void Update()
    {
        // Kalau sudah kejadian, jangan cek lagi (Hemat performa)
        if (_hasTriggered) return;

        // 1. CEK OBJEK SYARAT: Apakah objek pemicu (misal: Air/Api) sedang Aktif?
        if (requiredObject == null || !requiredObject.activeSelf) return;

        // 2. CEK JARAK: Apakah Vakum sudah sampai di titik trigger?
        // Kita pakai jarak Euclidean sederhana
        float dist = Vector3.Distance(vacuumTransform.position, triggerPoint.position);

        // Ambang batas jarak (0.5f cukup dekat)
        if (dist < 0.5f)
        {
            CheckAndEvolve();
        }
    }

    void CheckAndEvolve()
    {
        // 3. CEK FASE VAKUM: Apakah Vakum sedang di Fase 3?
        // Kita panggil fungsi GetCurrentPhase() dari script VacuumVisuals
        int currentPhase = vacuumVisuals.GetCurrentPhase();

        if (currentPhase == requiredCurrentPhase)
        {
            // SYARAT TERPENUHI SEMUA!
            ExecuteEvolution();
        }
    }

    void ExecuteEvolution()
    {
        _hasTriggered = true;
        Debug.Log($"Vacuum Evolution: Phase {requiredCurrentPhase} -> {targetPhase}");

        // A. Ganti Fase Vakum
        vacuumVisuals.SetPhase(targetPhase);

        // B. Munculkan Narasi
        if (DialogueManager.Instance != null && !string.IsNullOrEmpty(dialogueID))
        {
            DialogueManager.Instance.ShowDialogue(dialogueID);
        }

        // C. Opsional: Matikan Objek Pemicu (Misal airnya tersedot)
        // requiredObject.SetActive(false); 
    }
}