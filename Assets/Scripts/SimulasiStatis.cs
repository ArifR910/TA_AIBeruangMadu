using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusBeruangStatis : MonoBehaviour
{
    [Header("Status Manual")]
    public float energi = 100f;
    public float lapar = 0f;
    public float ancaman = 0f;

    [Header("UI Sliders")]
    public Slider sliderEnergi;
    public Slider sliderLapar;
    public Slider sliderAncaman;

    [Header("Panel Kontrol UI")]
    public GameObject panelEdit;
    public Button tombolBukaPanel;
    public Button tombolTutupPanel;


    public TextMeshProUGUI labelEnergi;
    public TextMeshProUGUI labelLapar;
    public TextMeshProUGUI labelAncaman;

    public TextMeshProUGUI labelTingkatEnergi;
    public TextMeshProUGUI labelTingkatLapar;
    public TextMeshProUGUI labelTingkatAncaman;

    [Header("Manual Input UI")]
    public Slider sliderEnergiInput;
    public TMP_InputField inputEnergi;

    public Slider sliderLaparInput;
    public TMP_InputField inputLapar;

    public Slider sliderAncamanInput;
    public TMP_InputField inputAncaman;

    [Header("Hasil Fuzzy")]
    public Text textHasilFuzzy;
    public Text textKeputusan;

    void Start()
    {
        // Inisialisasi nilai input UI
        SyncUIFromValue();

        // Listener dua arah
        sliderEnergiInput.onValueChanged.AddListener((val) =>
        {
            energi = val;
            inputEnergi.text = val.ToString("F0");
        });
        inputEnergi.onValueChanged.AddListener((val) =>
        {
            if (float.TryParse(val, out float f))
            {
                energi = Mathf.Clamp(f, 0, 100);
                sliderEnergiInput.value = energi; // ✅ Tambahkan ini
            }
        });

        sliderLaparInput.onValueChanged.AddListener((val) =>
        {
            lapar = val;
            inputLapar.text = val.ToString("F0");
        });
        inputLapar.onValueChanged.AddListener((val) =>
        {
            if (float.TryParse(val, out float f))
            {
                lapar = Mathf.Clamp(f, 0, 100);
                sliderLaparInput.value = lapar; // ✅ Tambahkan ini
            }
        });

        sliderAncamanInput.onValueChanged.AddListener((val) =>
        {
            ancaman = val;
            inputAncaman.text = val.ToString("F0");
        });
        inputAncaman.onValueChanged.AddListener((val) =>
        {
            if (float.TryParse(val, out float f))
            {
                ancaman = Mathf.Clamp(f, 0, 100);
                sliderAncamanInput.value = ancaman; // ✅ Tambahkan ini
            }
        });

        if (panelEdit) panelEdit.SetActive(false); // Awalnya sembunyikan panel

        if (tombolBukaPanel)
            tombolBukaPanel.onClick.AddListener(() => panelEdit.SetActive(true));

        if (tombolTutupPanel)
            tombolTutupPanel.onClick.AddListener(() => panelEdit.SetActive(false));

    }

    void Update()
    {
        // Update ke label dan slider utama
        if (sliderEnergi) sliderEnergi.value = energi;
        if (sliderLapar) sliderLapar.value = lapar;
        if (sliderAncaman) sliderAncaman.value = ancaman;

        if (labelEnergi) labelEnergi.text = energi.ToString("F0");
        if (labelLapar) labelLapar.text = lapar.ToString("F0");
        if (labelAncaman) labelAncaman.text = ancaman.ToString("F0");

        // Update tingkatan
        if (labelTingkatEnergi) labelTingkatEnergi.text = DapatkanTingkatanEnergi(energi);
        if (labelTingkatLapar) labelTingkatLapar.text = DapatkanTingkatanLapar(lapar);
        if (labelTingkatAncaman) labelTingkatAncaman.text = DapatkanTingkatanAncaman(ancaman);

        // Fuzzy
        float z = FuzzySugeno.HitungFuzzySugeno(energi, lapar, ancaman);
        if (textHasilFuzzy) textHasilFuzzy.text = z.ToString("F2");
        if (textKeputusan) textKeputusan.text = FuzzySugeno.KeputusanFuzzy(z);
    }

    void SyncUIFromValue()
    {
        sliderEnergiInput.value = energi;
        inputEnergi.text = energi.ToString("F0");

        sliderLaparInput.value = lapar;
        inputLapar.text = lapar.ToString("F0");

        sliderAncamanInput.value = ancaman;
        inputAncaman.text = ancaman.ToString("F0");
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
