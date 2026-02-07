using UnityEngine;

public class CameraMove : MonoBehaviour
{
    private Camera _cam; // Referensi ke komponen Kamera

    [Header("Movement Settings")]
    [Tooltip("Kecepatan geser pakai Keyboard")]
    public float keyboardSpeed = 10f;
    [Tooltip("Kecepatan geser pakai Mouse/Sentuh")]
    public float dragSpeed = 0.5f;
    [Tooltip("Seberapa mulus pergerakan kamera")]
    public float smoothTime = 0.2f;

    [Header("Zoom Settings")]
    [Tooltip("Seberapa cepat zoom berubah")]
    public float zoomSpeed = 2f;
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
        // 1. Input Keyboard Horizontal (A/D atau Panah Kanan/Kiri)
        float hInput = Input.GetAxis("Horizontal");
        if (Mathf.Abs(hInput) > 0.01f)
        {
            _targetPosition.x += hInput * keyboardSpeed * Time.deltaTime;
        }

        // 2. Input Mouse Drag (Klik Kiri & Geser)
        if (Input.GetMouseButton(0))
        {
            // Kita pakai tanda minus (-) agar rasanya "menarik" dunia
            // Semakin jauh zoom, semakin cepat drag-nya (biar imbang)
            float adjustedDragSpeed = dragSpeed * (_cam.orthographicSize / 5f); 
            float mouseDelta = Input.GetAxis("Mouse X") * adjustedDragSpeed;
            
            _targetPosition.x -= mouseDelta;
        }

        // 3. Batasi Posisi X (Clamp)
        _targetPosition.x = Mathf.Clamp(_targetPosition.x, minX, maxX);
    }

    void HandleZoomInput()
    {
        float scrollInput = 0f;

        // 1. Input Scroll Mouse
        // Scroll Up (Positif) biasanya untuk Zoom In
        scrollInput += Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;

        // 2. Input Keyboard Vertikal (Panah Atas/Bawah)
        // Atas = Zoom In, Bawah = Zoom Out
        if (Input.GetKey(KeyCode.UpArrow))
        {
            scrollInput += zoomSpeed * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            scrollInput -= zoomSpeed * Time.deltaTime;
        }

        // Terapkan ke target zoom
        // Ingat: Zoom In = Size MENGECIL (-), Zoom Out = Size MEMBESAR (+)
        _targetZoom -= scrollInput; 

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