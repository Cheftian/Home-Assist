using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ada untuk mengatur Scene

[RequireComponent(typeof(BoxCollider2D))] // Otomatis nambahin Collider kalau lupa
public class RestartGame : MonoBehaviour
{
    void OnMouseDown()
    {
        // 1. Ambil nama scene yang sedang aktif saat ini
        string currentScene = SceneManager.GetActiveScene().name;

        // 2. Muat ulang scene tersebut (Restart)
        SceneManager.LoadScene(currentScene);
        
        // Debugging (Opsional)
        Debug.Log("Game Direset! Mengulang Scene: " + currentScene);
    }
}