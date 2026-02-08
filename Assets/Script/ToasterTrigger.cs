using UnityEngine;
using System.Collections;

public class ToasterTrigger : MonoBehaviour
{
    [Header("--- 1. SETTING ROTI ---")]
    public GameObject breadObject;    
    public float downDistance = 0.5f; 
    public float popHeight = 2.0f;    
    public float landingY = -1.0f;    
    
    [Header("--- 2. LOGIKA MASAK ---")]
    public float cookTime = 10.0f;    
    public string startDialogueID;    
    
    [Header("--- 3. KONDISI KOMBO (BERAS) ---")]
    public GameObject riceObject;     // Objek Beras (Syarat Kombo)
    
    [Header("--- 4. OBJEK KOMBO ---")]
    public GameObject[] objsToDisable; // Roti & Beras (Hilang)
    public GameObject[] objsToEnable;  // Hasil Kombo (Muncul)

    // STATE INTERNAL
    private Vector3 _initialPos;      
    private bool _isCooking = false;  
    private bool _isDone = false;     

    void Start()
    {
        if (breadObject != null)
        {
            _initialPos = breadObject.transform.localPosition;
        }
    }

    void OnMouseDown()
    {
        if (GameManager.Instance.IsGamePaused || !GameManager.Instance.IsPlaying) return;
        // PENTING: Cek jika dialog sedang aktif (Biar gak tabrakan)
        if (NarrationManager.Instance != null && NarrationManager.Instance.IsNarrationActive) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;
        
        if (_isDone) return; // Kalau sudah matang, tidak bisa diganggu

        Interact();
    }

    void Interact()
    {
        if (!_isCooking)
        {
            StartCoroutine(StartCooking());
        }
        else
        {
            CancelCooking();
        }
    }

    IEnumerator StartCooking()
    {
        _isCooking = true;

        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowDialogue(startDialogueID);

        // Turunkan Roti
        if (breadObject != null)
        {
            breadObject.transform.localPosition = _initialPos - new Vector3(0, downDistance, 0);
        }

        // Tunggu 10 Detik
        yield return new WaitForSeconds(cookTime);

        // Waktu Habis -> Lompat!
        PopUpBread();
    }

    void CancelCooking()
    {
        Debug.Log("Masak dibatalkan!");
        _isCooking = false;
        StopAllCoroutines(); 

        // Reset Posisi Roti
        if (breadObject != null)
        {
            breadObject.transform.localPosition = _initialPos;
        }
    }

    void PopUpBread()
    {
        _isCooking = false;
        _isDone = true; 

        // Mulai Animasi Lompat
        StartCoroutine(AnimateJumpSequence());
    }

    IEnumerator AnimateJumpSequence()
    {
        if (breadObject == null) yield break;

        // --- FASE 1: MELUNCUR KE ATAS (NAIK) ---
        float timer = 0;
        float jumpDuration = 0.3f; // Cepat
        Vector3 startJumpPos = breadObject.transform.localPosition;
        Vector3 peakPos = _initialPos + new Vector3(0, popHeight, 0);

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;
            breadObject.transform.localPosition = Vector3.Lerp(startJumpPos, peakPos, timer / jumpDuration);
            yield return null;
        }
        
        // Pastikan roti pas di puncak ketinggian
        breadObject.transform.localPosition = peakPos;

        // --- MOMEN PUNCAK (CHECKPOINT) ---
        // Saat roti sedang melayang di titik tertinggi, kita cek Beras!
        if (riceObject != null && riceObject.activeSelf)
        {
            Debug.Log("KOMBO UDARA TERJADI! POOF!");
            
            // Lakukan Transformasi
            TriggerSecretCombo();
            
            // HENTIKAN SKRIP DI SINI!
            // Jangan lanjutkan ke Fase Jatuh, karena roti aslinya sudah kita hilangkan/ganti.
            yield break; 
        }

        // --- FASE 2: JATUH KE BAWAH (Hanya jika TIDAK ada beras) ---
        timer = 0;
        float fallDuration = 0.5f; 
        Vector3 landingPos = new Vector3(_initialPos.x, landingY, _initialPos.z); 

        while (timer < fallDuration)
        {
            timer += Time.deltaTime;
            breadObject.transform.localPosition = Vector3.Lerp(peakPos, landingPos, timer / fallDuration);
            yield return null;
        }
        
        // Mendarat dengan selamat
        breadObject.transform.localPosition = landingPos;
    }

    void TriggerSecretCombo()
    {
        // 1. Matikan Roti (sedang di udara) & Beras
        foreach (var obj in objsToDisable)
        {
            if (obj != null) obj.SetActive(false);
        }

        // 2. Munculkan Masakan Jadi
        // (Pastikan posisi objek masakan jadi ini sudah diatur di meja/piring di scene editor)
        foreach (var obj in objsToEnable)
        {
            if (obj != null) obj.SetActive(true);
        }
    }
}