using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusBeruang : MonoBehaviour
{
    [Header("Status Beruang")]
    public float energi = 100f;
    public float lapar = 0f;
    public float ancaman = 0f;

    [Header("Kecepatan Penurunan Ancaman")]
    [Tooltip("Semakin besar, ancaman turun lebih cepat")]
    public float kecepatanTurunAncaman = 2f;

    [Header("UI Ringkas")]
    public Slider sliderEnergiRingkas;
    public Slider sliderLaparRingkas;
    public Slider sliderAncamanRingkas;

    public TextMeshProUGUI labelEnergiRingkas;
    public TextMeshProUGUI labelLaparRingkas;
    public TextMeshProUGUI labelAncamanRingkas;

    public TextMeshProUGUI labelTingkatEnergiRingkas;
    public TextMeshProUGUI labelTingkatLaparRingkas;
    public TextMeshProUGUI labelTingkatAncamanRingkas;

    public Text textHasilFuzzyRingkas;
    public Text textKeputusanRingkas;

    [Header("UI Lengkap")]
    public Slider sliderEnergiLengkap;
    public Slider sliderLaparLengkap;
    public Slider sliderAncamanLengkap;

    public TextMeshProUGUI labelEnergiLengkap;
    public TextMeshProUGUI labelLaparLengkap;
    public TextMeshProUGUI labelAncamanLengkap;

    public TextMeshProUGUI labelTingkatEnergiLengkap;
    public TextMeshProUGUI labelTingkatLaparLengkap;
    public TextMeshProUGUI labelTingkatAncamanLengkap;

    public Text textHasilFuzzyLengkap;
    public Text textKeputusanLengkap;

    [Header("Kecepatan Perubahan Status per State")]
    public float tidurEnergiBertambah = 15f;
    public float DiamEnergiBertambah = 1f;
    public float GerakEnergiBerkurang = 2f;
    public float LariEnergiBerkurang = 5f;
    public float LaparBerkurang = 75f;
    public float laparDiamMeningkat = 3f;
    public float laparGerakLMeningkat = 3f;
    public float laparGerakSMeningkat = 3f;
    public float laparGerakTMeningkat = 3f;

    [Header("Perubahan Alami")]
    public float energiBerkurangAlami = 10f / 30f;
    public float laparBertambahAlami = 20f / 30f;

    private FSM fsm;
    private PengaruhPerilaku pengaruhPerilaku;

    void Start()
    {
        fsm = GetComponent<FSM>();
        pengaruhPerilaku = GetComponent<PengaruhPerilaku>();

        energi = Mathf.Clamp(energi, 0, 100);
        lapar = Mathf.Clamp(lapar, 0, 100);
        ancaman = Mathf.Clamp(ancaman, 0, 100);

        if (fsm == null) Debug.LogError("FSM tidak ditemukan!");
        if (pengaruhPerilaku == null) Debug.LogError("PengaruhPerilaku tidak ditemukan!");

        UpdateUI();
    }

    void Update()
    {
        PerbaruiStatus();

        // Lerp nilai ancaman agar menurun perlahan
        if (pengaruhPerilaku != null)
        {
            float targetAncaman = pengaruhPerilaku.nilaiAncamanSaatIni;
            ancaman = Mathf.Lerp(ancaman, targetAncaman, kecepatanTurunAncaman * Time.deltaTime);
        }

        ancaman = Mathf.Clamp(ancaman, 0f, 100f);

        UpdateUI();
    }

    public void PerbaruiStatus()
    {
        if (fsm == null) return;

        energi = Mathf.Clamp(energi, 0, 100);
        lapar = Mathf.Clamp(lapar, 0, 100);

        switch (fsm.currentState)
        {
            case FSM.State.Tidur:
                energi += tidurEnergiBertambah * Time.deltaTime;
                break;
            case FSM.State.CariMakan:
                energi -= GerakEnergiBerkurang * Time.deltaTime;
                lapar += laparGerakLMeningkat * Time.deltaTime;
                break;
            case FSM.State.Makan:
                lapar -= LaparBerkurang * Time.deltaTime;
                break;
            case FSM.State.Menghindar:
                energi -= GerakEnergiBerkurang * Time.deltaTime;
                lapar += laparGerakSMeningkat * Time.deltaTime;
                break;
            case FSM.State.Kabur:
                energi -= LariEnergiBerkurang * Time.deltaTime;
                lapar += laparGerakTMeningkat * Time.deltaTime;
                break;
            case FSM.State.Menyerang:
                energi -= LariEnergiBerkurang * Time.deltaTime;
                lapar += laparGerakTMeningkat * Time.deltaTime;
                break;
            case FSM.State.Mengamati:
                energi += DiamEnergiBertambah * Time.deltaTime;
                lapar += laparDiamMeningkat * Time.deltaTime;
                break;
        }
    }

    public void UpdateUI()
    {
        // Slider
        if (sliderEnergiRingkas) sliderEnergiRingkas.value = energi;
        if (sliderEnergiLengkap) sliderEnergiLengkap.value = energi;

        if (sliderLaparRingkas) sliderLaparRingkas.value = lapar;
        if (sliderLaparLengkap) sliderLaparLengkap.value = lapar;

        if (sliderAncamanRingkas) sliderAncamanRingkas.value = ancaman;
        if (sliderAncamanLengkap) sliderAncamanLengkap.value = ancaman;

        // Label Angka
        if (labelEnergiRingkas) labelEnergiRingkas.text = $"{energi:F0}";
        if (labelEnergiLengkap) labelEnergiLengkap.text = $"{energi:F0}";

        if (labelLaparRingkas) labelLaparRingkas.text = $"{lapar:F0}";
        if (labelLaparLengkap) labelLaparLengkap.text = $"{lapar:F0}";

        if (labelAncamanRingkas) labelAncamanRingkas.text = $"{ancaman:F0}";
        if (labelAncamanLengkap) labelAncamanLengkap.text = $"{ancaman:F0}";

        // Label Tingkatan
        string tingkatEnergi = DapatkanTingkatanEnergi(energi);
        string tingkatLapar = DapatkanTingkatanLapar(lapar);
        string tingkatAncaman = DapatkanTingkatanAncaman(ancaman);

        if (labelTingkatEnergiRingkas) labelTingkatEnergiRingkas.text = tingkatEnergi;
        if (labelTingkatEnergiLengkap) labelTingkatEnergiLengkap.text = tingkatEnergi;

        if (labelTingkatLaparRingkas) labelTingkatLaparRingkas.text = tingkatLapar;
        if (labelTingkatLaparLengkap) labelTingkatLaparLengkap.text = tingkatLapar;

        if (labelTingkatAncamanRingkas) labelTingkatAncamanRingkas.text = tingkatAncaman;
        if (labelTingkatAncamanLengkap) labelTingkatAncamanLengkap.text = tingkatAncaman;
    }

    public void TampilkanHasilFuzzy(float nilaiFuzzy)
    {
        if (textHasilFuzzyRingkas) textHasilFuzzyRingkas.text = $"{nilaiFuzzy:F2}";
        if (textHasilFuzzyLengkap) textHasilFuzzyLengkap.text = $"{nilaiFuzzy:F2}";
    }

    public void TampilkanKeputusan(string hasil)
    {
        if (textKeputusanRingkas) textKeputusanRingkas.text = hasil;
        if (textKeputusanLengkap) textKeputusanLengkap.text = hasil;
    }

    string DapatkanTingkatanEnergi(float energi)
    {
        float rendah = FuzzySugeno.EnergiRendah(energi);
        float sedang = FuzzySugeno.EnergiSedang(energi);
        float tinggi = FuzzySugeno.EnergiTinggi(energi);

        if (rendah >= sedang && rendah >= tinggi) return "Rendah";
        if (sedang >= rendah && sedang >= tinggi) return "Sedang";
        return "Tinggi";
    }

    string DapatkanTingkatanLapar(float lapar)
    {
        float rendah = FuzzySugeno.LaparRendah(lapar);
        float sedang = FuzzySugeno.LaparSedang(lapar);
        float tinggi = FuzzySugeno.LaparTinggi(lapar);

        if (rendah >= sedang && rendah >= tinggi) return "Rendah";
        if (sedang >= rendah && sedang >= tinggi) return "Sedang";
        return "Tinggi";
    }

    string DapatkanTingkatanAncaman(float ancaman)
    {
        float rendah = FuzzySugeno.AncamanRendah(ancaman);
        float sedang = FuzzySugeno.AncamanSedang(ancaman);
        float tinggi = FuzzySugeno.AncamanTinggi(ancaman);

        if (rendah >= sedang && rendah >= tinggi) return "Rendah";
        if (sedang >= rendah && sedang >= tinggi) return "Sedang";
        return "Tinggi";
    }
}
