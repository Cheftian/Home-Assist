using UnityEngine;

public class FloatingLeaf : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 2f;      
    public float swayAmount = 0.5f;   
    public float swaySpeed = 2f;      
    public float rotateSpeed = 50f;   

    private Vector3 _startPos;
    private Vector3 _targetPos;
    private float _journeyLength;
    private float _startTime;
    private bool _isLanded = false; // Status mendarat

    public void Initialize(Vector3 start, Vector3 target)
    {
        _startPos = start;
        _targetPos = target;
        _journeyLength = Vector3.Distance(_startPos, _targetPos);
        _startTime = Time.time;
        
        transform.position = _startPos;
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
    }

    void Update()
    {
        // Kalau sudah mendarat, jangan update lagi (hemat performa)
        if (_isLanded) return;

        // 1. Hitung Perjalanan
        float distCovered = (Time.time - _startTime) * moveSpeed;
        float fractionOfJourney = distCovered / _journeyLength;

        // 2. Gerakan Dasar (Lerp)
        Vector3 currentBasePos = Vector3.Lerp(_startPos, _targetPos, fractionOfJourney);

        // 3. Tambahkan Goyangan (Sinewave)
        // Kita kurangi goyangan saat mendekati lantai biar pendaratannya mulus
        float swayDamping = 1f - fractionOfJourney; 
        float swayOffset = Mathf.Sin(Time.time * swaySpeed) * swayAmount * swayDamping;
        
        transform.position = currentBasePos + new Vector3(swayOffset, 0, 0);

        // 4. Rotasi
        transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);

        // 5. Cek Sampai Tujuan
        if (fractionOfJourney >= 1f)
        {
            Land();
        }
    }

    void Land()
    {
        _isLanded = true;
        transform.position = _targetPos; // Pastikan posisi pas di titik target
        
        // Matikan script ini agar Update berhenti jalan (Daun jadi objek statis)
        this.enabled = false; 
    }
}