using UnityEngine;

public class SwitchFanControl : MonoBehaviour
{
    [Header("Sumber Trigger (Saklar)")]
    [Tooltip("Masukkan Game Object visual Saklar saat posisi NYALA")]
    public GameObject switchOnStateObject; 

    [Header("Target (Kipas)")]
    [Tooltip("Kipas A: Visual saat Kipas MATI (Diam)")]
    public GameObject fanOffObject;  
    
    [Tooltip("Kipas B: Visual saat Kipas NYALA (Muter)")]
    public GameObject fanOnObject; 
    private bool _lastIsOn;

    void Start()
    {
        // Saat game mulai, paksa Kipas menyesuaikan kondisi Saklar saat ini
        UpdateFanState(switchOnStateObject.activeSelf, true);
    }

    void Update()
    {
        // Cek status saklar sekarang
        bool isSwitchOn = switchOnStateObject.activeSelf;

        // Jika status saklar berubah dari frame sebelumnya...
        if (isSwitchOn != _lastIsOn)
        {
            UpdateFanState(isSwitchOn);
        }
    }

    void UpdateFanState(bool isOn, bool forceUpdate = false)
    {
        // Simpan status baru
        _lastIsOn = isOn;

        if (isOn)
        {
            // KONDISI: Saklar NYALA
            // Kipas A (Diam) -> Disable
            // Kipas B (Muter) -> Enable
            if(fanOffObject != null) fanOffObject.SetActive(false);
            if(fanOnObject != null) fanOnObject.SetActive(true);
        }
        else
        {
            // KONDISI: Saklar MATI
            // Kipas A (Diam) -> Enable
            // Kipas B (Muter) -> Disable
            if(fanOffObject != null) fanOffObject.SetActive(true);
            if(fanOnObject != null) fanOnObject.SetActive(false);
        }
    }
}