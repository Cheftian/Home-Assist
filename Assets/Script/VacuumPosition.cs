using UnityEngine;
using System.Collections.Generic;

public class VacuumPosition : MonoBehaviour
{
    [Header("4 Titik Penting (Koordinat X)")]
    public Transform pointLeaf1;    // Area 1 (Kiri)
    public Transform pointDoorStop; // Area Pintu
    public Transform pointLeaf2;    // Area 2 (Tengah)
    public Transform pointLeaf3;    // Area 3 (Kanan)

    [Header("Referensi Objek")]
    public GameObject doorObstacle; // Pintu

    [Header("Settings")]
    public float moveSpeed = 4f;
    public float eatDistance = 0.2f; // Jarak makan

    // --- LOGIC BARU: TARGET LOCKING ---
    private Transform _lockedTargetLeaf; // Daun yang sedang dikejar
    private Vector3 _moveDestination;    // Titik tujuan saat ini

    void Start()
    {
        // Posisi awal (misal di kanan)
        transform.position = pointLeaf3.position;
    }

    void Update()
    {
        // 1. VALIDASI TARGET: Apakah target daun kita masih ada/valid?
        if (_lockedTargetLeaf != null)
        {
            // Kalau daunnya sudah dimakan (disabled/destroy) atau null, lupakan.
            if (!_lockedTargetLeaf.gameObject.activeInHierarchy || !IsLeafValid(_lockedTargetLeaf))
            {
                _lockedTargetLeaf = null;
            }
        }

        // 2. CARI TARGET BARU: Hanya jika tidak punya target (Idle)
        if (_lockedTargetLeaf == null)
        {
            _lockedTargetLeaf = FindClosestLeaf();
        }

        // 3. TENTUKAN GERAKAN
        if (_lockedTargetLeaf != null)
        {
            MoveToLeaf(_lockedTargetLeaf);
        }
    }

    // Fungsi Mencari Daun Terdekat
    Transform FindClosestLeaf()
    {
        FloatingLeaf[] leaves = FindObjectsOfType<FloatingLeaf>();
        Transform closest = null;
        float minDist = float.MaxValue;

        foreach (var leaf in leaves)
        {
            // Syarat: Daun harus sudah mendarat (enabled == false)
            if (leaf.enabled == false)
            {
                float d = Vector3.Distance(transform.position, leaf.transform.position);
                if (d < minDist)
                {
                    minDist = d;
                    closest = leaf.transform;
                }
            }
        }
        return closest;
    }

    // Cek apakah ini benar-benar daun yang valid (script FloatingLeaf mati)
    bool IsLeafValid(Transform target)
    {
        if (target == null) return false;
        var script = target.GetComponent<FloatingLeaf>();
        return (script != null && script.enabled == false); 
    }

    void MoveToLeaf(Transform targetLeaf)
    {
        float myX = transform.position.x;
        float leafX = targetLeaf.position.x;
        float doorX = pointDoorStop.position.x;
        bool isDoorClosed = (doorObstacle != null && doorObstacle.activeSelf);

        // --- CEK RINTANGAN PINTU ---
        
        // KASUS A: Vakum di KANAN, Daun di KIRI (Mau nyebrang ke kiri)
        if (myX > doorX && leafX < doorX)
        {
            if (isDoorClosed)
            {
                // Pintu tutup -> Berhenti di depan pintu
                _moveDestination = pointDoorStop.position;
            }
            else
            {
                // Pintu buka -> Lanjut ke daun
                _moveDestination = targetLeaf.position;
            }
        }
        // KASUS B: Vakum di KIRI, Daun di KANAN (Mau nyebrang ke kanan)
        else if (myX < doorX && leafX > doorX)
        {
            if (isDoorClosed)
            {
                // Pintu tutup -> Berhenti di titik daun 1 (atau mundur dikit dari pintu)
                // Kita anggap titik aman di kiri adalah PointLeaf1
                _moveDestination = pointLeaf1.position;
            }
            else
            {
                // Pintu buka -> Lanjut ke daun
                _moveDestination = targetLeaf.position;
            }
        }
        // KASUS C: Satu area (Tidak nyebrang pintu)
        else
        {
            _moveDestination = targetLeaf.position;
        }

        // --- EKSEKUSI GERAKAN ---
        
        // Jarak ke tujuan sementara (bisa daun, bisa pintu)
        float dist = Vector3.Distance(transform.position, _moveDestination);

        if (dist > 0.05f)
        {
            // Jalan
            transform.position = Vector3.MoveTowards(transform.position, _moveDestination, moveSpeed * Time.deltaTime);

            // Flip Badan
            float dir = Mathf.Sign(_moveDestination.x - transform.position.x);
            if (dir != 0) transform.localScale = new Vector3(dir, 1, 1);
        }

        // --- MAKAN DAUN ---
        // Cek jarak ke TARGET ASLI (Daun), bukan ke pintu
        float distToLeaf = Vector3.Distance(transform.position, targetLeaf.position);
        
        if (distToLeaf <= eatDistance)
        {
            Destroy(targetLeaf.gameObject);
            _lockedTargetLeaf = null; // Reset target biar nyari lagi
        }
    }
}