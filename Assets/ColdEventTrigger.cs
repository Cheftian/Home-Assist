using UnityEngine;
using System.Collections;

public class ColdEventManager : MonoBehaviour
{
    [Header("--- 1. TRIGGERS ---")]
    public GameObject acObject;       // Visual AC Nyala
    public GameObject fanObject;      // Visual Kipas Nyala
    public GameObject windowObject;   // Visual Jendela Terbuka

    [Header("--- 2. OBJECT OFF (Visual Mati) ---")]
    public GameObject acOffObject;    // Visual AC Mati
    public GameObject fanOffObject;   // Visual Kipas Mati

    [Header("--- 3. KARAKTER & REMOTE ---")]
    public GameObject charIdle;       
    public GameObject charAction;     
    public GameObject remoteObject;   

    [Header("--- 4. NAPKINS ---")]
    public GameObject napkinOnTable;  
    public GameObject napkinOnFloor;  
    public float fallDuration = 0.5f; 

    [Header("--- 5. VACUUM LOGIC ---")]
    [Tooltip("Objek Logic Vakum (Untuk Cek Posisi)")]
    public Transform vacuumPositionTracker; 
    
    [Tooltip("Objek Visual Vakum (Yang ada script VacuumVisuals)")]
    public VacuumVisuals vacuumVisualScript; // <--- GANTI INI (Referensi ke Script Baru)

    [Tooltip("Titik referensi jatuh Daun 1")]
    public Transform leafPoint1;      

    [Header("--- 6. DIALOGUES ---")]
    public string coldDialogue1;      
    public string coldDialogue2;      
    public string vacuumEvolveDialogue; 

    private bool _isSequenceRunning = false; 
    private bool _hasNapkinFallen = false;   

    void Update()
    {
        if (!_isSequenceRunning)
        {
            if (acObject.activeSelf && fanObject.activeSelf && windowObject.activeSelf)
            {
                StartCoroutine(RunColdSequence());
            }
        }
    }

    IEnumerator RunColdSequence()
    {
        _isSequenceRunning = true;

        // NARASI 1
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowDialogue(coldDialogue1);
        yield return new WaitForSeconds(1.0f); 

        // REMOTE & KARAKTER
        if (remoteObject != null) remoteObject.SetActive(false); 
        if (charIdle != null) charIdle.SetActive(false);
        if (charAction != null) charAction.SetActive(true); 

        // EVENT TISU & VAKUM
        if (!_hasNapkinFallen)
        {
            yield return StartCoroutine(HandleNapkinEvent());
            _hasNapkinFallen = true; 
        }
        else
        {
            yield return new WaitForSeconds(1.0f);
        }

        // RESET KARAKTER & REMOTE
        if (charAction != null) charAction.SetActive(false);
        if (charIdle != null) charIdle.SetActive(true); 
        if (remoteObject != null) remoteObject.SetActive(true); 

        // RESET AC & KIPAS
        acObject.SetActive(false);
        fanObject.SetActive(false);
        if (acOffObject != null) acOffObject.SetActive(true);
        if (fanOffObject != null) fanOffObject.SetActive(true);

        // NARASI 2
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.ShowDialogue(coldDialogue2);

        _isSequenceRunning = false;
    }

    IEnumerator HandleNapkinEvent()
    {
        // A. Animasi Jatuh
        if (napkinOnTable != null)
        {
            float timer = 0;
            Vector3 startPos = napkinOnTable.transform.position;
            Vector3 endPos = startPos + new Vector3(0, -1.5f, 0); 

            while (timer < fallDuration)
            {
                timer += Time.deltaTime;
                napkinOnTable.transform.position = Vector3.Lerp(startPos, endPos, timer / fallDuration);
                yield return null;
            }
            napkinOnTable.SetActive(false);
        }

        // B. Cek Posisi Vakum
        float dist = Vector3.Distance(vacuumPositionTracker.position, leafPoint1.position);

        if (dist < 0.5f)
        {
            // --- SKENARIO 1: EVOLUSI VAKUM ---
            Debug.Log("Vakum Evolusi ke Fase 2!");

            // PANGGIL SCRIPT BARU UNTUK GANTI FASE
            if (vacuumVisualScript != null)
            {
                vacuumVisualScript.SetPhase(2); // Ganti ke Fase 2
            }

            yield return new WaitForSeconds(0.5f);
            if (DialogueManager.Instance != null)
                DialogueManager.Instance.ShowDialogue(vacuumEvolveDialogue);
            
            yield return new WaitForSeconds(1.5f); 
        }
        else
        {
            // --- SKENARIO 2: JATUH KE LANTAI ---
            if (napkinOnFloor != null) napkinOnFloor.SetActive(true);
            yield return new WaitForSeconds(0.5f);
        }
    }
}