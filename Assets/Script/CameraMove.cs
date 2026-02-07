using UnityEngine;

public class CameraMove : MonoBehaviour
{
    private Camera _cam; // Referensi ke komponen Kamera

    [Header("Movement Settings")]
    [Tooltip("Kecepatan geser pakai Keyboard")]
    public float keyboardSpeed = 10f;
    [Tooltip("Kecepatan geser pakai Mouse/Sentuh (Horizontal)")]
    public float dragSpeed = 0.5f;
    [Tooltip("Seberapa mulus pergerakan kamera")]
    public float smoothTime = 0.2f;

    [Header("Zoom Settings")]
    [Tooltip("Seberapa cepat zoom berubah pakai Scroll Wheel/Keyboard")]
    public float zoomSpeed = 2f;
    [Tooltip("Seberapa cepat zoom berubah saat Drag Layar (Vertikal)")]
    public float zoomDragSpeed = 0.5f; // <-- FITUR BARU
    [Tooltip("Batas Zoom Paling Dekat (Angka Kecil)")]
    public float minZoom = 3f;
    [Tooltip("Batas Zoom Paling Jauh (Angka Besar)")]
    public float maxZoom = 8f;

    [Header("Boundaries (Batasan Gerak)")]
    public float minX = -10f;
    public float maxX = 10f;

    private Vector3 _currentVelocity; // Untuk smoothing gerak
    private float _zoomVelocity;      // Untuk smoothing zoom (biar enak)
    private Vector3 _targetPosition;
    private float _targetZoom;

    void Start()
    {
        _cam = GetComponent<Camera>();
        
        // Inisialisasi posisi dan zoom awal sesuai kondisi scene sekarang
        _targetPosition = transform.position;
        _targetZoom = _cam.orthographicSize;
    }

    void Update()
    {
        if (NarrationManager.Instance != null && NarrationManager.Instance.IsNarrationActive) return;
        
        HandleMovementInput();
        HandleZoomInput();
        
        ApplyMovement();
        ApplyZoom();
    }

    void HandleMovementInput()
    {
        // 1. Input Keyboard Horizontal
        float hInput = Input.GetAxis("Horizontal");
        if (Mathf.Abs(hInput) > 0.01f)
        {
            _targetPosition.x += hInput * keyboardSpeed * Time.deltaTime;
        }

        // 2. Input Mouse Drag Horizontal
        if (Input.GetMouseButton(0))
        {
            float adjustedDragSpeed = dragSpeed * (_cam.orthographicSize / 5f); 
            float mouseDeltaX = Input.GetAxis("Mouse X") * adjustedDragSpeed;
            
            _targetPosition.x -= mouseDeltaX;
        }

        // --- PERBAIKAN DI SINI ---
        // Clamp (Pagar) harus ditaruh PALING BAWAH, DI LUAR if manapun.
        // Supaya berlaku untuk Keyboard DAN Mouse.
        _targetPosition.x = Mathf.Clamp(_targetPosition.x, minX, maxX);
    }

    void HandleZoomInput()
    {
        float zoomChange = 0f;

        // 1. Input Scroll Mouse (Roda Mouse)
        zoomChange += Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;

        // 2. Input Keyboard Vertikal (Panah Atas/Bawah)
        if (Input.GetKey(KeyCode.UpArrow))
        {
            zoomChange += zoomSpeed * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            zoomChange -= zoomSpeed * Time.deltaTime;
        }

        // 3. FITUR BARU: Input Mouse Drag Vertikal (Geser Atas/Bawah)
        if (Input.GetMouseButton(0))
        {
            // Mouse Y Positif = Geser ke Atas. Mouse Y Negatif = Geser ke Bawah.
            // Logika: Geser ke Atas -> Zoom In (Mengecilkan Size)
            // Geser ke Bawah -> Zoom Out (Membesarkan Size)
            
            float mouseDeltaY = Input.GetAxis("Mouse Y");
            
            // Kita kalikan positif mouseDeltaY karena logic pengurangan ada di bawah (_targetZoom -= ...)
            zoomChange += mouseDeltaY * zoomDragSpeed;
        }

        // Terapkan ke target zoom
        // Ingat: Orthographic Size KECIL = Zoom IN, Size BESAR = Zoom OUT
        // Jadi kalau zoomChange positif (Scroll Up / Drag Up), kita KURANGI size-nya.
        _targetZoom -= zoomChange; 

        // Batasi Zoom (Clamp)
        _targetZoom = Mathf.Clamp(_targetZoom, minZoom, maxZoom);
    }

    void ApplyMovement()
    {
        // Gerakan Kamera (Smooth)
        // Kita kunci Y dan Z agar tidak berubah, hanya X yang geser
        Vector3 targetPos = new Vector3(_targetPosition.x, transform.position.y, transform.position.z);
        
        transform.position = Vector3.SmoothDamp(
            transform.position, 
            targetPos, 
            ref _currentVelocity, 
            smoothTime
        );
    }

    void ApplyZoom()
    {
        // Zoom Kamera (Smooth)
        _cam.orthographicSize = Mathf.SmoothDamp(
            _cam.orthographicSize, 
            _targetZoom, 
            ref _zoomVelocity, 
            smoothTime
        );
    }
}