using System.Collections.Generic;
using UnityEngine;

public class FuzzySugeno : MonoBehaviour
{
    // **Fungsi Keanggotaan Fuzzy**
    
    // Energi
    public static float EnergiRendah(float x) => LinearTurun(x, 20, 50);
    public static float EnergiSedang(float x) => Segitiga(x, 20, 50, 90);
    public static float EnergiTinggi(float x) => LinearNaik(x, 50, 90);

    // Lapar
    public static float LaparRendah(float x) => LinearTurun(x, 10, 40);
    public static float LaparSedang(float x) => Segitiga(x, 10, 50, 80);
    public static float LaparTinggi(float x) => LinearNaik(x, 40, 80);

    // Ancaman
    public static float AncamanRendah(float x) => LinearTurun(x, 20, 50);
    public static float AncamanSedang(float x) => Segitiga(x, 20, 50, 90);
    public static float AncamanTinggi(float x) => LinearNaik(x, 50, 90);

    // **Fungsi Keanggotaan Linear & Segitiga**
    private static float LinearTurun(float x, float a, float b) => (x <= a) ? 1 : (x >= b) ? 0 : (b - x) / (b - a);
    private static float LinearNaik(float x, float a, float b) => (x <= a) ? 0 : (x >= b) ? 1 : (x - a) / (b - a);
    private static float Segitiga(float x, float a, float b, float c) => (x <= a || x >= c) ? 0 : (x < b) ? (x - a) / (b - a) : (c - x) / (c - b);

    // **Hitung Output Fuzzy Sugeno**
    public static float HitungFuzzySugeno(float energi, float lapar, float ancaman)
    {
        // **Hitung Derajat Keanggotaan untuk setiap input**
        float eR = EnergiRendah(energi);
        float eS = EnergiSedang(energi);
        float eT = EnergiTinggi(energi);

        float lR = LaparRendah(lapar);
        float lS = LaparSedang(lapar);
        float lT = LaparTinggi(lapar);

        float aR = AncamanRendah(ancaman);
        float aS = AncamanSedang(ancaman);
        float aT = AncamanTinggi(ancaman);

        // **Aturan Fuzzy Sugeno**
        List<(float, float)> aturan = new List<(float, float)>
        {
            (Mathf.Min(eR, lR, aR), 5),   // Tidur
            (Mathf.Min(eR, lR, aS), 20),  // Mengamati
            (Mathf.Min(eR, lR, aT), 75),  // Melarikan Diri

            (Mathf.Min(eR, lS, aR), 35),  // Cari Makan
            (Mathf.Min(eR, lS, aS), 55),  // Menghindar
            (Mathf.Min(eR, lS, aT), 75),  // Melarikan Diri

            (Mathf.Min(eR, lT, aR), 35),  // Cari Makan
            (Mathf.Min(eR, lT, aS), 55),  // Menghindar
            (Mathf.Min(eR, lT, aT), 75),  // Melarikan Diri

            (Mathf.Min(eS, lR, aR), 20),  // Mengamati
            (Mathf.Min(eS, lR, aS), 55),  // Menghindar
            (Mathf.Min(eS, lR, aT), 90),  // Menyerang

            (Mathf.Min(eS, lS, aR), 35),  // Cari Makan
            (Mathf.Min(eS, lS, aS), 55),  // Menghindar
            (Mathf.Min(eS, lS, aT), 90),  // Menyerang

            (Mathf.Min(eS, lT, aR), 35),  // Cari Makan
            (Mathf.Min(eS, lT, aS), 55),  // Menghindar
            (Mathf.Min(eS, lT, aT), 75),  // Melarikan Diri

            (Mathf.Min(eT, lR, aR), 20),  // Mengamati
            (Mathf.Min(eT, lR, aS), 55),  // Menghindar
            (Mathf.Min(eT, lR, aT), 90),  // Menyerang

            (Mathf.Min(eT, lS, aR), 35),  // Cari Makan
            (Mathf.Min(eT, lS, aS), 55),  // Menghindar
            (Mathf.Min(eT, lS, aT), 90),  // Menyerang

            (Mathf.Min(eT, lT, aR), 35),  // Cari Makan
            (Mathf.Min(eT, lT, aS), 55),  // Menghindar
            (Mathf.Min(eT, lT, aT), 90)   // Menyerang
        };

        // **Hitung Output Sugeno (z) dengan rata-rata berbobot**
        float sumProduk = 0, sumBobot = 0;
        foreach (var item in aturan)
        {
            if (item.Item1 > 0) // Pastikan bobot > 0 agar aturan aktif
            {
                sumProduk += item.Item1 * item.Item2;
                sumBobot += item.Item1;
            }
        }

        float z = (sumBobot == 0) ? 0 : sumProduk / sumBobot;
        return z;
    }

    // **Konversi nilai `z` ke Keputusan**
    public static string KeputusanFuzzy(float z)
    {
        if (z <= 10) return "Tidur";
        if (z <= 25) return "Mengamati";
        if (z <= 50) return "Mencari Makan";
        if (z <= 65) return "Menghindar";
        if (z <= 85) return "Melarikan Diri";
        return "Menyerang";
    }
}
