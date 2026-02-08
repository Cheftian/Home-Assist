using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject pausePanel;
    // public GameObject gameHUDPanel;

    [Header("Narration IDs")]
    public string trueEndingID = "ending_meta_exit"; // Ending Penurutan
    public string fakeExitID = "refuse_exit"; // Kalau belum main tapi udah mau exit

    // --- STATE ---
    public bool IsGamePaused { get; private set; } = false;
    public bool IsPlaying { get; private set; } = false;

    [Header("Script References")]
    public SceneStartTrigger prologueTrigger;
    
    // Flag Penting: Apakah pemain sudah pernah masuk ke gameplay?
    // Ini syarat True Ending: Start -> Pause -> Menu -> Exit
    private bool _hasStartedGameplay = false; 

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Mulai game di Main Menu
        ShowMainMenu();
    }

    void Update()
    {
        // Fitur Tombol ESC untuk Pause
        // Hanya bisa dipencet kalau sedang Main (IsPlaying) dan tidak ada Narasi
        if (IsPlaying && Input.GetKeyDown(KeyCode.Escape))
        {
            if (NarrationManager.Instance.IsNarrationActive) return;

            if (IsGamePaused) ResumeGame();
            else PauseGame();
        }
    }

    // ... (Bagian atas sama) ...

    public void ShowMainMenu()
    {
        IsPlaying = false;
        IsGamePaused = false;
        Time.timeScale = 1; 

        mainMenuPanel.SetActive(true);
        pausePanel.SetActive(false);
        // gameHUDPanel.SetActive(false);
        
        // --- KAMERA TURUN KE BAWAH ---
        if(CameraMove.Instance) CameraMove.Instance.SetStateSystem();

        if(AudioManager.Instance) AudioManager.Instance.PlayBGM("bgm_menu");
    }

    public void StartGame()
    {
        if (NarrationManager.Instance.IsNarrationActive) return;

        _hasStartedGameplay = true; 
        IsPlaying = true;
        IsGamePaused = false;
        Time.timeScale = 1;

        mainMenuPanel.SetActive(false);
        pausePanel.SetActive(false);
        // gameHUDPanel.SetActive(true);

        // 1. Kamera Naik
        if(CameraMove.Instance) CameraMove.Instance.SetStateGameplay();

        // 2. Trigger Prologue (Hanya akan jalan kalau belum pernah triggered)
        if (prologueTrigger != null)
        {
            prologueTrigger.BeginPrologue(); 
        }
    }

    public void PauseGame()
    {
        IsGamePaused = true;
        Time.timeScale = 0; 
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        IsGamePaused = false;
        Time.timeScale = 1; 

        pausePanel.SetActive(false);
        // gameHUDPanel.SetActive(true);

        // --- KAMERA NAIK KE ATAS (BALIK KE GAMEPLAY) ---
        if(CameraMove.Instance) CameraMove.Instance.SetStateGameplay();
    }

    public void ReturnToMenu()
    {
        // Dari Pause -> Menu
        ShowMainMenu();
    }

    // --- INI BAGIAN PALING MENARIK: META EXIT (UPDATED) ---

    public void OnClickExit()
    {
        // Cek Syarat True Ending:
        // Apakah pemain sudah pernah masuk game sebelumnya?
        if (_hasStartedGameplay)
        {
            // SYARAT TERPENUHI: Start -> Pause -> Menu -> Exit
            Debug.Log("TRUE ENDING TRIGGERED: The AI Leaves.");
            
            // --- PERBAIKAN DI SINI ---
            if (NarrationManager.Instance) 
            {
                // Kita "menitipkan" fungsi RestartScene ke NarrationManager.
                // Fungsi RestartScene baru akan dipanggil SETELAH dialog selesai.
                NarrationManager.Instance.StartNarration(trueEndingID, RestartScene);
            }
            else
            {
                // Fallback kalau gak ada NarrationManager
                RestartScene();
            }
        }
        else
        {
            // Kalau baru buka game langsung klik Exit (Iseng)
            Debug.Log("Fake Exit Triggered");
            
            // Trigger Narasi Penolakan Ringan (Tanpa Restart)
            if (NarrationManager.Instance) 
                NarrationManager.Instance.StartNarration(fakeExitID);
        }
    }

    // Fungsi Tambahan untuk me-restart scene
    // Fungsi ini dipanggil otomatis oleh NarrationManager saat ending selesai
    void RestartScene()
    {
        Debug.Log("Meta Ending Finished. Goodbye AI.");
        string currentScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentScene);
    }
}