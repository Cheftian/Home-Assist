using UnityEngine;
using System.Collections;

public class CatEventManager : MonoBehaviour
{
    [Header("--- 1. CAT STATES (Game Objects) ---")]
    // Masukkan GameObject Kucing untuk masing-masing pose
    public GameObject catSleepObj;    // Fase 1 (Tidur)
    public GameObject catScared1Obj;  // Fase 2 (Kaget Jam)
    public GameObject catWatchTVObj;  // Fase 3 (Nonton TV)
    public GameObject catScared2Obj;  // Fase 4 (Kaget TV Horror)

    [Header("--- 2. MUG EVENT LOGIC ---")]
    public GameObject mugOnTable;      // Mug Utuh
    public GameObject mugBrokenOnFloor;// Mug Pecah (Lantai)
    
    [Header("--- 3. VACUUM LOGIC ---")]
    public Transform vacuumTracker;    // Posisi Vakum (Invisible Tracker)
    public VacuumVisuals vacuumVisuals;// Script Ganti Baju Vakum
    public Transform leafPoint2;       // Titik Jatuh Daun 2 (Target Mug)

    [Header("--- 4. SETTINGS ---")]
    public float scaredDuration = 2.0f;// Berapa lama kucing kaget sebelum ganti pose

    // State Internal
    private bool _hasMugFallen = false; // Penanda Mug jatuh (Sekali seumur hidup)
    private bool _isWatchingTV = false; // Penanda apakah kucing siap dikagetkan TV

    void Start()
    {
        // Pastikan awal game: Hanya Kucing Tidur yang aktif
        ResetVisuals();
    }

    void ResetVisuals()
    {
        if(catSleepObj) catSleepObj.SetActive(true);
        if(catScared1Obj) catScared1Obj.SetActive(false);
        if(catWatchTVObj) catWatchTVObj.SetActive(false);
        if(catScared2Obj) catScared2Obj.SetActive(false);
    }

    // --- FUNGSI 1: DIPANGGIL OLEH JAM (CLOCK) ---
    public void TriggerClockShock()
    {
        // Hanya bereaksi kalau kucing TIDAK sedang nonton TV
        if (!_isWatchingTV) 
        {
            StartCoroutine(Sequence_SleepToTV());
        }
    }

    // --- FUNGSI 2: DIPANGGIL OLEH TV (HORROR) ---
    public void TriggerTVShock()
    {
        // Hanya bereaksi kalau kucing SEDANG nonton TV
        if (_isWatchingTV)
        {
            StartCoroutine(Sequence_TVToSleep());
        }
    }

    // --- ALUR 1: JAM NYALA -> KAGET -> NONTON TV ---
    IEnumerator Sequence_SleepToTV()
    {
        // 1. Matikan Tidur, Nyalakan Kaget 1
        catSleepObj.SetActive(false);
        catScared1Obj.SetActive(true);

        // Tahan pose kaget sebentar
        yield return new WaitForSeconds(scaredDuration);

        // 2. Matikan Kaget 1, Nyalakan Nonton TV
        catScared1Obj.SetActive(false);
        catWatchTVObj.SetActive(true);

        _isWatchingTV = true; // Sekarang kucing fokus ke TV
    }

    // --- ALUR 2: TV HORROR -> KAGET -> (MUG JATUH) -> TIDUR ---
    IEnumerator Sequence_TVToSleep()
    {
        _isWatchingTV = false; // Kucing tidak lagi fokus nonton

        // 1. Matikan Nonton TV, Nyalakan Kaget 2
        catWatchTVObj.SetActive(false);
        catScared2Obj.SetActive(true);

        // --- MOMEN SPESIAL: MUG JATUH ---
        // Terjadi saat kucing sedang kaget (hanya sekali seumur hidup)
        if (!_hasMugFallen)
        {
            HandleMugDrop();
            _hasMugFallen = true; // Tandai sudah jatuh
        }

        // Tahan pose kaget sebentar
        yield return new WaitForSeconds(scaredDuration);

        // 2. Matikan Kaget 2, Balik ke Tidur
        catScared2Obj.SetActive(false);
        catSleepObj.SetActive(true);
    }

   // --- LOGIKA MUG & VAKUM (UPDATE) ---
    void HandleMugDrop()
    {
        Debug.Log("MUG EVENT TRIGGERED!");

        // 1. Cek Jarak Vakum ke Titik Daun 2 (Tempat Mug Jatuh)
        float dist = Vector3.Distance(vacuumTracker.position, leafPoint2.position);

        // 2. Cek Fase Vakum Sekarang
        int currentPhase = 1; // Default fase 1
        if (vacuumVisuals != null) 
        {
            currentPhase = vacuumVisuals.GetCurrentPhase();
        }

        // --- SYARAT GANDA: Posisi Pas DAN Vakum Harus Fase 2 ---
        if (dist < 0.5f && currentPhase == 2) 
        {
            // SKENARIO A (SUKSES): 
            // Vakum ada di tempat DAN sudah Fase 2 (Kuat)
            Debug.Log("Sukses! Vakum Fase 2 menangkap Mug -> Evolusi Fase 3!");
            
            // Mug Utuh hilang (Dimakan Vakum)
            if (mugOnTable != null) mugOnTable.SetActive(false);
            
            // Ubah Vakum ke Fase 3
            if (vacuumVisuals != null) vacuumVisuals.SetPhase(3);
        }
        else
        {
            // SKENARIO B (GAGAL): 
            // Bisa jadi Vakum jauh, ATAU Vakum masih Fase 1 (Lemah)
            if (dist < 0.5f && currentPhase != 2)
            {
                Debug.Log("Gagal! Vakum ada di tempat tapi masih Fase 1 (Cupu). Mug Pecah.");
            }
            else
            {
                Debug.Log("Gagal! Vakum kejauhan. Mug Pecah.");
            }

            // Mug Utuh hilang
            if (mugOnTable != null) mugOnTable.SetActive(false);

            // Mug Pecah muncul di lantai
            if (mugBrokenOnFloor != null) mugBrokenOnFloor.SetActive(true);
        }
    }
}