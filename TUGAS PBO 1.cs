using System;
using System.Collections.Generic;

// ==== KELAS ORANG (Base Class) ====
class Orang
{
    public string Nama { get; set; }
    public int Umur { get; set; }

    public Orang(string nama, int umur) { Nama = nama; Umur = umur; }

    public virtual void Aktivitas()
    { Console.WriteLine($"Nama: {Nama}, Umur: {Umur} tahun"); }
    public void InfoOrang()
    { Console.WriteLine($"Nama: {Nama}, Umur: {Umur} tahun"); }
}

class Pasien : Orang
{
    public string Keluhan { get; set; }
    public Pasien(string nama, int umur, string keluhan) : base(nama, umur) { Keluhan = keluhan; }
    public void CekKeluhan() { Console.WriteLine($"[Pasien] {Nama} keluhan: {Keluhan}"); } 
    public override void Aktivitas() { Console.WriteLine($"[Pasien] {Nama} beristirahat."); }
}

class PasienAnak : Pasien
{
    public PasienAnak(string nama, int umur, string keluhan) : base(nama, umur, keluhan) {}
    public void Menangis() { Console.WriteLine($"[PasienAnak] {Nama} sedang menangis."); }
    public override void Aktivitas() { Console.WriteLine($"[PasienAnak] {Nama} bermain."); }
}

class PasienDewasa : Pasien
{
    public PasienDewasa(string nama, int umur, string keluhan) : base(nama, umur, keluhan) {}
    public void Konsultasi() { Console.WriteLine($"[PasienDewasa] {Nama} berkontribusi."); }
    public override void Aktivitas() { Console.WriteLine($"[PasienDewasa] {Nama} membaca."); }
}

class TenagaMedis : Orang 
{
    public string Spesialisasi { get; set; }
    public TenagaMedis(string nama, int umur, string spesialisasi) : base(nama, umur) { Spesialisasi = spesialisasi; }
    public void CekSpesialis() { Console.WriteLine($"[TenagaMedis] {Nama} spesialisasi: {Spesialisasi}"); }
    public override void Aktivitas() { Console.WriteLine($"[TenagaMedis] {Nama} bertugas."); }
}

class Dokter : TenagaMedis
{
    public Dokter(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) {}
    public void Diagnosa() { Console.WriteLine($"[Perawat] {Nama} mengecek kondisi pasien."); }
    public override void Aktivitas() { Console.WriteLine($"[Dokter] Dr. {Nama} memeriksa pasien."); }
}

class Perawat : TenagaMedis
{
    public Perawat(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) {}
    public void CekPasien() { Console.WriteLine($"[Perawat] {Nama} mengecek kondisi pasien."); }
    public override void Aktivitas() { Console.WriteLine($"[Perawat] {Nama} merawat pasien."); }
}

class RumahSakit
{
    private List<Orang> daftarOrang = new List<Orang>();
    public void TambahOrang(Orang o) { daftarOrang.Add(o); Console.WriteLine($"{o.Nama} ditambahkan."); }
    public void DaftarOrang() { foreach (var o in daftarOrang) { o.InfoOrang(); o.Aktivitas(); } }
}

class Program
{
    static void Main(string[] args)
    {
        RumahSakit rs = new RumahSakit();
        Dokter dokter1 = new Dokter("Andi Wijaya", 45, "Jantung");
        Perawat perawat1 = new Perawat("Siti Nurhaliza", 30, "ICU");
        PasienAnak pasienA = new PasienAnak("Budi Kecil", 7, "Demam");
        PasienDewasa pasienD= new PasienDewasa("Dewi Sartika", 38, "Hipertensi");

        rs.TambahOrang(dokter1); rs.TambahOrang(perawat1);
        rs.TambahOrang(pasienA); rs.TambahOrang(pasienD);
        rs.DaftarOrang();

        // Soal 1
        dokter1.Aktivitas(); pasienA.Aktivitas();
        // Soal 2
        dokter1.Diagnosa();
        // Soal 3
        dokter1.InfoOrang(); dokter1.CekSpesialis();
        // Soal 4
        pasienA.Menangis();
        // Soal 5
        Orang orang = new Perawat("Rina", 27, "UGD");
        orang.Aktivitas();
    }
}