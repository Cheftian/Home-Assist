using UnityEngine;

public class VacuumFinalTrigger : MonoBehaviour
{
    [Header("--- 1. ACTORS ---")]
    [Tooltip("Objek Vakum yang bergerak (Logic)")]
    public Transform vacuumTransform; 
    
    [Tooltip("Script Visual Vakum (untuk cek fase 4 & ubah ke 5)")]
    public VacuumVisuals vacuumVisuals; 

    [Header("--- 2. CONDITIONS ---")]
    [Tooltip("Titik Lokasi (Misal: Titik Jatuh Daun 3)")]
    public Transform targetLocation; 
    
    [Tooltip("Objek Pemicu Final (Misal: Listrik/Air/Api)")]
    public GameObject triggerObject; 

    [Header("--- 3. SETTINGS ---")]
    public int requiredPhase = 4; // Syarat: Harus Fase 4
    public int finalPhase = 5;    // Hasil: Jadi Fase 5
    public float detectRange = 0.5f; // Toleransi jarak

    [Header("--- 4. NARRATIVE ---")]
    public string finalDialogueID; // Narasi Penutup/Evolusi Terakhir

    private bool _hasTriggered = false;

    void Update()
    {
        // Jika sudah evolusi, stop logika ini
        if (_hasTriggered) return;

        // 1. CEK APAKAH OBJEK PEMICU AKTIF?
        if (triggerObject != null && triggerObject.activeSelf)
        {
            // 2. CEK APAKAH VAKUM ADA DI LOKASI?
            float dist = Vector3.Distance(vacuumTransform.position, targetLocation.position);
            
            if (dist <= detectRange)
            {
                // 3. CEK APAKAH VAKUM SEDANG FASE 4?
                // Kita panggil fungsi GetCurrentPhase() yang sudah kita buat sebelumnya
                if (vacuumVisuals.GetCurrentPhase() == requiredPhase)
                {
                    TriggerFinalEvolution();
                }
            }
        }
    }

    void TriggerFinalEvolution()
    {
        _hasTriggered = true;
        Debug.Log("FINAL EVOLUTION: VACUUM PHASE 5!");

        // A. Ubah Vakum ke Fase Terakhir
        if (vacuumVisuals != null)
        {
            vacuumVisuals.SetPhase(finalPhase);
        }

        // B. Munculkan Narasi
        if (DialogueManager.Instance != null && !string.IsNullOrEmpty(finalDialogueID))
        {
            DialogueManager.Instance.ShowDialogue(finalDialogueID);
        }

        // C. Opsional: Matikan objek pemicu setelah kejadian (biar gak nyala terus)
        // triggerObject.SetActive(false);
    }
}