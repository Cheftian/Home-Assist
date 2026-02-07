using UnityEngine;

public class VacuumEndingTrigger : MonoBehaviour
{
    [Header("--- 1. REFERENCES ---")]
    [Tooltip("Objek Vakum (Logic Posisi)")]
    public Transform vacuumTransform; 
    
    [Tooltip("Script Visual Vakum (Cek Fase)")]
    public VacuumVisuals vacuumVisuals;

    [Tooltip("Script Gerak Vakum (Untuk dimatikan saat ending)")]
    public VacuumPosition vacuumMovementScript;

    [Header("--- 2. CONDITIONS ---")]
    [Tooltip("Titik Meja Coder (Biasanya Point Leaf 1)")]
    public Transform coderDeskPoint; 

    [Tooltip("Jarak toleransi")]
    public float detectRange = 0.5f;

    [Header("--- 3. ENDING SETTINGS ---")]
    public string endingNarrationID = "hydration_ending";
    
    private bool _hasTriggered = false;

    void Update()
    {
        if (_hasTriggered) return;

        // 1. Cek Jarak ke Meja
        float dist = Vector3.Distance(vacuumTransform.position, coderDeskPoint.position);

        if (dist <= detectRange)
        {
            // 2. Cek Fase Vakum (Harus Fase 5 / Monster)
            if (vacuumVisuals != null && vacuumVisuals.GetCurrentPhase() == 5)
            {
                TriggerEnding();
            }
        }
    }

    void TriggerEnding()
    {
        _hasTriggered = true;
        Debug.Log("ENDING TRIGGERED: Vacuum Delivered the Drink!");

        // A. Hentikan Gerakan Vakum (Supaya gak jalan-jalan pas lagi ngobrol)
        if (vacuumMovementScript != null)
        {
            vacuumMovementScript.enabled = false;
        }

        // B. Putar Narasi Ending
        if (NarrationManager.Instance != null)
        {
            NarrationManager.Instance.StartNarration(endingNarrationID);
        }

        // C. (Opsional) Matikan sistem game lain atau panggil Scene Credits setelah narasi selesai
        // Bisa dilakukan dengan menambahkan event listener di NarrationManager, 
        // tapi untuk sekarang biarkan narasi menutup permainan.
    }
}