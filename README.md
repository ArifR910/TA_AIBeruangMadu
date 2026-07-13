# Implementasi Logika Fuzzy, Finite State Machine Dan Pathfinding Dalam Simulasi Game Interaktif (Studi Kasus: Perilaku Beruang Madu)

Project ini merupakan **Tugas Akhir / Skripsi** yang diajukan untuk memenuhi salah satu syarat memperoleh gelar Sarjana Teknik pada Program Studi Teknik Informatika, Universitas Sangga Buana YPKP.
Dokumen teks lengkap skripsi ini telah dipublikasikan secara resmi dan dapat diakses melalui:
**[Repository Universitas Sangga Buana YPKP - ID 6871](https://repository.usbypkp.ac.id/6871/)**

## Deskripsi Project
Project ini adalah sebuah prototipe game simulasi berbasis Kecerdasan Buatan (AI) yang merepresentasikan perilaku adaptif beruang madu (*Helarctos malayanus*) dalam menghadapi kondisi lingkungan hutan liar secara dinamis dan realistis. 

Simulasi ini mengintegrasikan tiga metode utama AI untuk mengolah parameter internal beruang (energi, lapar) dan parameter eksternal (ancaman dari manusia/predator):
1. **Logika Fuzzy Sugeno (Orde 0):** Digunakan sebagai pengendali utama untuk pengambilan keputusan perilaku berdasarkan kombinasi nilai input variabel energi, lapar, dan ancaman.
2. **Finite State Machine (FSM):** Bertanggung jawab mengelola transisi antar 7 *state* utama beruang madu (Tidur, Mengamati, Mencari Makan, Makan, Menghindar, Melarikan Diri, dan Menyerang).
3. **Pathfinding A* (Unity NavMesh):** Digunakan untuk mendukung navigasi dan pergerakan karakter agar efisien dan adaptif saat menuju objek target (makanan) atau menghindari bahaya.

## Fitur Utama
- **Simulasi Real-Time:** Karakter merespons perubahan kondisi lingkungan secara dinamis dan waktu nyata.
- **Simulasi Statis:** Mode khusus untuk kebutuhan pengujian respons sistem secara terkontrol dengan mengatur kombinasi nilai input secara manual.
- **Sistem Panca Indra Buatan:** Karakter beruang memiliki radius deteksi penglihatan, pendengaran, dan penciuman untuk berinteraksi dengan objek di sekitarnya.

## Teknologi yang Digunakan
- **Game Engine:** Unity Engine
- **Bahasa Pemrograman:** C# (.NET Ecosystem)
- **Sistem Navigasi:** Unity NavMesh
- **Pemodelan Sistem:** Unified Modeling Language (UML)
