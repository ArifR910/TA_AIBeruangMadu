using UnityEngine;

public class PengaruhPerilaku : MonoBehaviour
{
    [Header("Referensi Status Beruang")]
    public PlayerController playerController;
    public StatusBeruang statusBeruang;

    [Header("Referensi Panca Indra")]
    private PancaIndra pancaIndra;

    [Header("Pengaturan Ancaman Berdasarkan Jarak")]
    public float jarakDekat = 5f;
    public float jarakSedang = 10f;
    public float jarakJauh = 25f;
    public int ancamanDekat = 25;
    public int ancamanSedang = 10;
    public int ancamanJauh = 5;

    [Header("Pengaturan Ancaman Berdasarkan Kecepatan")]
    public float kecepatanLambat = 1f;
    public float kecepatanSedang = 3f;
    public float kecepatanCepat = 6f;
    public int ancamanKecepatanLambat = 5;
    public int ancamanKecepatanSedang = 40;
    public int ancamanKecepatanCepat = 75;

    [Header("Ancaman Saat Ini")]
    public int nilaiAncamanSaatIni = 0;
    public float kecepatanTarget = 0f;

    [Header("Pengaturan Peluruhan Ancaman")]
    public float waktuPeluruhanAncaman = 30f;
    private float waktuSejakHilang = 0f;
    private int ancamanSebelumnya = 0;

    [Header("Kecepatan Perubahan Ancaman")]
    public float kecepatanPerubahanAncaman = 2f;

    private Vector3 lastTargetPosition;
    private bool targetDetected = false;
    private float ancamanSekarang = 0f;

    void Awake()
    {
        Application.targetFrameRate = 60; // Menstabilkan frame rate di Android
    }

    void Start()
    {
        pancaIndra = GetComponent<PancaIndra>();
    }

    void Update()
    {
        HitungAncaman();

        // Debug untuk pemantauan nilai ancaman
        Debug.Log($"[ANCAMAN] Nilai: {nilaiAncamanSaatIni} | Target: {targetDetected} | Kecepatan: {kecepatanTarget:F2}");
    }

    void HitungAncaman()
    {
        if (pancaIndra == null) return;

        Transform transformTargetAncaman = null;

        if (pancaIndra.visibleTargets.Count > 0)
            transformTargetAncaman = pancaIndra.visibleTargets[0];
        else if (pancaIndra.audibleTargets.Count > 0)
            transformTargetAncaman = pancaIndra.audibleTargets[0];

        // === Tidak ada target ===
        if (transformTargetAncaman == null)
        {
            if (waktuSejakHilang < waktuPeluruhanAncaman)
            {
                waktuSejakHilang += Time.deltaTime;
                ancamanSekarang = Mathf.Lerp(ancamanSebelumnya, 0f, waktuSejakHilang / waktuPeluruhanAncaman);
            }
            else
            {
                ancamanSekarang = 0f;
            }

            nilaiAncamanSaatIni = Mathf.RoundToInt(ancamanSekarang);
            targetDetected = false;
            kecepatanTarget = 0f;
            return;
        }

        // === Target terdeteksi ===
        waktuSejakHilang = 0f;

        float jarak = Vector3.Distance(transform.position, transformTargetAncaman.position);

        if (!targetDetected)
        {
            lastTargetPosition = transformTargetAncaman.position;
            targetDetected = true;
        }
        else
        {
            kecepatanTarget = Vector3.Distance(transformTargetAncaman.position, lastTargetPosition) / Time.deltaTime;
            lastTargetPosition = transformTargetAncaman.position;
        }

        int ancamanJarak = 0;
        if (jarak < jarakDekat)
            ancamanJarak = ancamanDekat;
        else if (jarak < jarakSedang)
            ancamanJarak = ancamanSedang;
        else if (jarak < jarakJauh)
            ancamanJarak = ancamanJauh;

        int ancamanKecepatan = 0;
        if (kecepatanTarget >= kecepatanCepat)
            ancamanKecepatan = ancamanKecepatanCepat;
        else if (kecepatanTarget >= kecepatanSedang)
            ancamanKecepatan = ancamanKecepatanSedang;
        else if (kecepatanTarget >= kecepatanLambat)
            ancamanKecepatan = ancamanKecepatanLambat;

        // 🔁 Penjumlahan ancaman dari dua sumber
        float targetAncaman = ancamanJarak + ancamanKecepatan;
        targetAncaman = Mathf.Clamp(targetAncaman, 0f, 100f);

        // Lerp agar transisi halus
        ancamanSekarang = Mathf.Lerp(ancamanSekarang, targetAncaman, kecepatanPerubahanAncaman * Time.deltaTime);

        nilaiAncamanSaatIni = Mathf.RoundToInt(ancamanSekarang);
        ancamanSebelumnya = nilaiAncamanSaatIni;
    }
}
