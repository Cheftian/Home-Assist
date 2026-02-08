using UnityEngine;
using UnityEngine.SceneManagement;

public class VacuumEndingTrigger : MonoBehaviour
{
    [Header("--- 1. REFERENCES ---")]
    public Transform vacuumTransform; 
    public VacuumVisuals vacuumVisuals;
    public VacuumPosition vacuumMovementScript;

    [Header("--- 2. CONDITIONS ---")]
    public Transform coderDeskPoint; 
    public float detectRange = 0.5f;

    [Header("--- 3. ENDING SETTINGS ---")]
    public string endingNarrationID = "hydration_ending";
    
    private bool _hasTriggered = false;

    void Update()
    {
        if (_hasTriggered) return;

        float dist = Vector3.Distance(vacuumTransform.position, coderDeskPoint.position);

        if (dist <= detectRange)
        {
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

        // A. Matikan Gerakan Vakum
        if (vacuumMovementScript != null)
        {
            vacuumMovementScript.enabled = false;
        }

        // B. Putar Narasi & TITIPKAN FUNGSI RESTART
        if (NarrationManager.Instance != null)
        {
            // Parameter kedua adalah fungsi yang akan dijalankan SETELAH narasi selesai
            NarrationManager.Instance.StartNarration(endingNarrationID, RestartScene);
        }
        else
        {
            // Fallback kalau gak ada narration manager, langsung restart aja
            RestartScene();
        }
    }

    // Fungsi ini baru akan dipanggil saat pemain selesai baca narasi
    void RestartScene()
    {
        Debug.Log("Narasi Selesai. Restarting Game...");
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }
}