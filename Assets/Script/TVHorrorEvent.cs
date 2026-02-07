using UnityEngine;
using System.Collections;

public class TVHorrorEvent : MonoBehaviour
{
    [Header("1. Referensi Visual TV")]
    public GameObject tvBase;    // Normal
    public GameObject tvOn;      // Semut/Static
    public GameObject tvHorror;  // Hantu
    public GameObject tvOffState; // Layar Hitam (Indikator Mati)

    [Header("2. Kontrol Interaksi")]
    public GameObject tvInteractableObject; 

    [Header("3. Setting Durasi")]
    public float flickerDuration1 = 3.0f;
    public float horrorDuration1 = 2.0f;
    public float flickerDuration2 = 2.0f;
    public float horrorDuration2 = 1.5f; 
    public float flickerSpeed = 0.1f;

    [Header("4. Narasi")]
    public string narrationStartID; 
    public string narrationEndID;   

    [Header("Connections")]
    public CatEventManager catManager; // <--- TAMBAHAN

    private bool _isSequenceRunning = false; 
    private bool _isBroken = false; // Status TV Rusak Permanen
    private Coroutine _currentRoutine;

    void Update()
    {
        // JIKA TV SUDAH RUSAK:
        // Pastikan visual mati terus, jangan biarkan Interactable menyalakannya lagi
        if (_isBroken)
        {
            if (tvOffState.activeSelf == false) 
            {
                ForceShutdown(); // Paksa mati kalau ada yang coba nyalain
            }
            return;
        }

        // CEK STATUS: Apakah TV dinyalakan Player?
        // (Indikatornya: Layar Hitam MATI, berarti salah satu layar Nyala sedang aktif)
        bool isTvTurnedOn = !tvOffState.activeSelf;

        if (isTvTurnedOn && !_isSequenceRunning)
        {
            // Player baru menyalakan TV -> Mulai Horor
            _currentRoutine = StartCoroutine(PlayHorrorSequence());
        }
        else if (!isTvTurnedOn && _isSequenceRunning)
        {
            // Player mematikan TV di tengah jalan -> STOP Horor
            StopHorrorImmediately();
        }
    }

    void StopHorrorImmediately()
    {
        if (_currentRoutine != null) StopCoroutine(_currentRoutine);
        
        _isSequenceRunning = false;
        
        // Matikan semua visual horor
        tvBase.SetActive(false);
        tvOn.SetActive(false);
        tvHorror.SetActive(false);
        
        // Pastikan layar hitam nyala
        tvOffState.SetActive(true);
        
        Debug.Log("TV Dimatikan Player. Horor berhenti sementara.");
    }

    IEnumerator PlayHorrorSequence()
    {
        _isSequenceRunning = true;

        // 1. NARASI AWAL
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowDialogue(narrationStartID);

        // 2. FASE KEDIP 1
        float timer = 0;
        while (timer < flickerDuration1)
        {
            // CEK SAFETY: Kalau player mematikan TV di tengah loop ini, langsung keluar
            if (tvOffState.activeSelf) yield break;

            bool showBase = Random.value > 0.5f;
            tvBase.SetActive(showBase);
            tvOn.SetActive(!showBase);
            tvHorror.SetActive(false);

            yield return new WaitForSeconds(flickerSpeed);
            timer += flickerSpeed;
        }

        // 3. FASE HORROR 1
        if (tvOffState.activeSelf) yield break; // Cek lagi
        tvBase.SetActive(false);
        tvOn.SetActive(false);
        tvHorror.SetActive(true); 
        
        if (catManager != null) catManager.TriggerTVShock();

        yield return new WaitForSeconds(horrorDuration1);

        // 4. FASE KEDIP 2
        timer = 0;
        while (timer < flickerDuration2)
        {
            if (tvOffState.activeSelf) yield break; // Cek lagi

            bool showBase = Random.value > 0.5f;
            tvBase.SetActive(showBase);
            tvOn.SetActive(!showBase);
            tvHorror.SetActive(false);

            yield return new WaitForSeconds(flickerSpeed);
            timer += flickerSpeed; 
        }

        // 5. FASE HORROR 2 (FINAL)
        if (tvOffState.activeSelf) yield break; // Cek lagi
        tvBase.SetActive(false);
        tvOn.SetActive(false);
        tvHorror.SetActive(true); 

        yield return new WaitForSeconds(horrorDuration2);

        // 6. ENDING: TV RUSAK
        // Hanya rusak kalau player bertahan menonton sampai akhir
        // Kalau dimatikan sebelum ini, TV gak jadi rusak.
        if (!tvOffState.activeSelf) 
        {
            PerformFinalBreakdown();
        }
    }

    void PerformFinalBreakdown()
    {
        Debug.Log("TV Horror Selesai. TV Rusak Permanen.");
        _isBroken = true;
        
        ForceShutdown();

        // Matikan Script Interactable biar gak bisa diklik lagi
        if (tvInteractableObject != null)
        {
            var interactScript = tvInteractableObject.GetComponent<InteractableObject>();
            if (interactScript != null) interactScript.enabled = false;
            
            var col = tvInteractableObject.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }

        // Narasi Akhir
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowDialogue(narrationEndID);
    }

    void ForceShutdown()
    {
        tvBase.SetActive(false);
        tvOn.SetActive(false);
        tvHorror.SetActive(false);
        tvOffState.SetActive(true);
    }
}