using UnityEngine;

public class LeafSpawner : MonoBehaviour
{
    [Header("Conditions (Syarat Aktif)")]
    public GameObject curtainOpenObj; 
    public GameObject windowOpenObj;  

    [Header("Spawning Settings")]
    public GameObject leafPrefab;     
    public Transform spawnPoint;      
    public Transform landPoint;       

    // Variabel untuk menyimpan referensi daun yang terakhir dispawn
    private GameObject _currentActiveLeaf; 
    
    // Penanda supaya logika spawn hanya jalan sekali per aksi buka jendela
    private bool _hasAttemptedSpawn = false; 

    void Update()
    {
        // Cek apakah Gorden DAN Jendela terbuka?
        bool conditionMet = curtainOpenObj.activeSelf && windowOpenObj.activeSelf;

        if (conditionMet)
        {
            // Jika kondisi terpenuhi DAN kita belum mencoba spawn sejak jendela dibuka
            if (!_hasAttemptedSpawn)
            {
                // CEK KRUSIAL: Apakah daun sebelumnya masih ada?
                // Kalau _currentActiveLeaf == null, artinya daun lama sudah hancur/belum ada.
                if (_currentActiveLeaf == null)
                {
                    SpawnLeaf();
                }
                else
                {
                    // Kalau daun masih ada, jangan spawn apa-apa.
                    // Biarkan saja pemain menikmati angin tanpa sampah tambahan.
                    Debug.Log("Daun lama masih ada, skip spawning.");
                }

                // Tandai kita sudah melakukan pengecekan untuk sesi "Buka Jendela" kali ini
                _hasAttemptedSpawn = true; 
            }
        }
        else
        {
            // Jika kondisi TIDAK terpenuhi (Jendela/Gorden ditutup kembali)
            // Kita reset penandanya.
            // Supaya nanti pas dibuka lagi, skrip akan nge-cek lagi kondisi daunnya.
            _hasAttemptedSpawn = false;
        }
    }

    void SpawnLeaf()
    {
        if (leafPrefab == null) return;

        // Munculkan daun DAN SIMPAN ke variabel _currentActiveLeaf
        _currentActiveLeaf = Instantiate(leafPrefab, spawnPoint.position, Quaternion.identity);

        FloatingLeaf leafScript = _currentActiveLeaf.GetComponent<FloatingLeaf>();
        if (leafScript != null)
        {
            Vector3 randomOffset = new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.1f, 0.1f), 0);
            leafScript.Initialize(spawnPoint.position, landPoint.position + randomOffset);
        }
    }
}