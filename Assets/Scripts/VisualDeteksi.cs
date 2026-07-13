using UnityEngine;
using UnityEngine.AI;

public class VisualisasiDeteksi : MonoBehaviour
{
    [Header("Referensi Komponen")]
    public PancaIndra pancaIndra;
    public NavMeshAgent agent;

    private LineRenderer garisAncaman;
    private LineRenderer garisMakanan;
    private LineRenderer garisPath;

    void Awake()
    {
        // Buat semua LineRenderer otomatis
        garisAncaman = BuatLineRenderer("Garis_Ancaman", Color.red);
        garisMakanan = BuatLineRenderer("Garis_Makanan", Color.green);
        garisPath    = BuatLineRenderer("Garis_Path", Color.black);
    }

    void Update()
    {
        TampilkanGarisAncaman();
        TampilkanGarisMakanan();
        TampilkanGarisPathfinding();
    }

    LineRenderer BuatLineRenderer(string nama, Color warna)
    {
        GameObject go = new GameObject(nama);
        go.transform.parent = this.transform;

        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Unlit/Color"));
        lr.material.color = warna;
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.useWorldSpace = true;
        lr.positionCount = 0;
        return lr;
    }

    void TampilkanGarisAncaman()
    {
        Transform target = null;
        Color warna = Color.clear;

        if (pancaIndra.visibleTargets.Count > 0)
        {
            target = pancaIndra.visibleTargets[0];
            warna = Color.red; // 🔴 terlihat
        }
        else if (pancaIndra.audibleTargets.Count > 0)
        {
            target = pancaIndra.audibleTargets[0];
            warna = Color.blue; // 🔵 hanya terdengar
        }

        if (target != null)
        {
            garisAncaman.enabled = true;
            garisAncaman.positionCount = 2;
            garisAncaman.SetPosition(0, transform.position + Vector3.up);
            garisAncaman.SetPosition(1, target.position + Vector3.up);
            garisAncaman.material.color = warna;
        }
        else
        {
            garisAncaman.enabled = false;
            garisAncaman.positionCount = 0;
        }
    }

    void TampilkanGarisMakanan()
    {
        Transform food = null;
        Color warna = Color.clear;

        if (pancaIndra.visibleFood.Count > 0)
        {
            food = pancaIndra.visibleFood[0];
            warna = Color.green; // 🟢 terlihat
        }
        else if (pancaIndra.smellTargets.Count > 0)
        {
            food = pancaIndra.smellTargets[0];
            warna = Color.yellow; // 🟡 hanya tercium
        }

        if (food != null)
        {
            garisMakanan.enabled = true;
            garisMakanan.positionCount = 2;
            garisMakanan.SetPosition(0, transform.position + Vector3.up);
            garisMakanan.SetPosition(1, food.position + Vector3.up);
            garisMakanan.material.color = warna;
        }
        else
        {
            garisMakanan.enabled = false;
            garisMakanan.positionCount = 0;
        }
    }

    void TampilkanGarisPathfinding()
    {
        if (agent == null || !agent.hasPath || agent.path.corners.Length < 2)
        {
            garisPath.enabled = false;
            garisPath.positionCount = 0;
            return;
        }

        garisPath.enabled = true;
        garisPath.positionCount = agent.path.corners.Length;

        for (int i = 0; i < agent.path.corners.Length; i++)
        {
            garisPath.SetPosition(i, agent.path.corners[i] + Vector3.up * 0.2f);
        }
    }
}
