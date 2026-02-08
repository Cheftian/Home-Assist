using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public static CameraMove Instance;

    public enum CameraState
    {
        Gameplay, // Di Atas (Y = 0)
        System    // Di Bawah (Y = -15, untuk Menu/Pause)
    }

    [Header("--- VERTICAL SETTINGS (THE LIFT) ---")]
    [Tooltip("Posisi Y saat main (Lantai Atas)")]
    public float gameplayHeight = 0f; 
    
    [Tooltip("Posisi Y saat Menu/Pause (Lantai Bawah)")]
    public float systemHeight = -15f; 
    
    [Tooltip("Kecepatan naik/turun lift")]
    public float verticalSmoothTime = 0.5f;

    [Header("--- GAMEPLAY SETTINGS ---")]
    public float keyboardSpeed = 10f;
    public float dragSpeed = 0.5f;
    public float minX = -10f;
    public float maxX = 10f;
    
    // Zoom Settings
    [Tooltip("Kecepatan zoom pakai Keyboard")]
    public float zoomSpeed = 2f;
    [Tooltip("Kecepatan zoom pakai Drag Mouse")]
    public float zoomDragSpeed = 0.5f;
    public float minZoom = 3f;
    public float maxZoom = 8f;

    // --- STATE ---
    public CameraState currentState = CameraState.System; // Mulai di Bawah (Menu)

    // --- INTERNAL ---
    private Camera _cam;
    private Vector3 _targetPosition;     // Target X (Gameplay)
    private float _targetY;              // Target Y (State)
    private float _targetZoom;

    // Velocity untuk SmoothDamp
    private Vector3 _moveVelocity; 
    private float _zoomVelocity;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        _cam = GetComponent<Camera>();
    }

    void Start()
    {
        // Setup Awal
        _targetPosition = transform.position;
        _targetZoom = _cam.orthographicSize;

        // Tentukan posisi awal berdasarkan state
        if (currentState == CameraState.System)
        {
            _targetY = systemHeight;
            transform.position = new Vector3(transform.position.x, systemHeight, transform.position.z);
        }
        else
        {
            _targetY = gameplayHeight;
        }
    }

    void Update()
    {
        // 1. TENTUKAN TARGET Y BERDASARKAN STATE
        if (currentState == CameraState.System)
        {
            _targetY = systemHeight; // Turun ke bawah
        }
        else
        {
            _targetY = gameplayHeight; // Naik ke atas
            
            // --- SYARAT INPUT (Sudah termasuk fix bug Pause) ---
            if (NarrationManager.Instance != null && !NarrationManager.Instance.IsNarrationActive
                && GameManager.Instance != null && !GameManager.Instance.IsGamePaused)
            {
                HandleHorizontalInput();
                HandleZoomInput();
            }
        }

        // 2. TERAPKAN PERGERAKAN
        ApplyMovement();
        ApplyZoom();
    }

    // --- CONTROL FUNTIONS ---

    public void SetStateSystem()
    {
        currentState = CameraState.System; 
    }

    public void SetStateGameplay()
    {
        currentState = CameraState.Gameplay; 
    }

    // --- LOGIC ---

    void HandleHorizontalInput()
    {
        // Keyboard (Tetap ada buat debug/PC)
        float hInput = Input.GetAxis("Horizontal");
        if (Mathf.Abs(hInput) > 0.01f)
        {
            _targetPosition.x += hInput * keyboardSpeed * Time.deltaTime;
        }

        // Mouse Drag Horizontal
        if (Input.GetMouseButton(0))
        {
            float adjustedDragSpeed = dragSpeed * (_cam.orthographicSize / 5f); 
            float mouseDeltaX = Input.GetAxis("Mouse X") * adjustedDragSpeed;
            _targetPosition.x -= mouseDeltaX;
        }

        // Clamp X
        _targetPosition.x = Mathf.Clamp(_targetPosition.x, minX, maxX);
    }

    void HandleZoomInput()
    {
        float zoomChange = 0f;

        // --- HAPUS BAGIAN SCROLL WHEEL DI SINI ---
        // zoomChange += Input.GetAxis("Mouse ScrollWheel") * zoomSpeed; // <-- Sudah dihapus

        // Keyboard (Panah Atas/Bawah) - Tetap disimpan sebagai alternatif
        if (Input.GetKey(KeyCode.UpArrow)) zoomChange += zoomSpeed * Time.deltaTime;
        else if (Input.GetKey(KeyCode.DownArrow)) zoomChange -= zoomSpeed * Time.deltaTime;

        // Mouse Drag Vertikal (FITUR UTAMA)
        if (Input.GetMouseButton(0))
        {
            float mouseDeltaY = Input.GetAxis("Mouse Y");
            // Geser ke Atas = Zoom In (+), Geser ke Bawah = Zoom Out (-)
            // (Logikanya nanti dikurang di bawah, jadi positif = zoom in)
            zoomChange += mouseDeltaY * zoomDragSpeed;
        }

        _targetZoom -= zoomChange; 
        _targetZoom = Mathf.Clamp(_targetZoom, minZoom, maxZoom);
    }

    void ApplyMovement()
    {
        Vector3 finalTarget = new Vector3(_targetPosition.x, _targetY, transform.position.z);

        transform.position = Vector3.SmoothDamp(
            transform.position, 
            finalTarget, 
            ref _moveVelocity, 
            verticalSmoothTime 
        );
    }

    void ApplyZoom()
    {
        _cam.orthographicSize = Mathf.SmoothDamp(_cam.orthographicSize, _targetZoom, ref _zoomVelocity, 0.2f);
    }
}