using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

abstract class PesananTransportasi
{

    private string namaPenumpang;
    private string idPesanan;
    private string namaTujuan;      
        
    public string NamaPenumpang
    {
        get { return namaPenumpang; }
        set { namaPenumpang = value; }
    }

    public string IdPesanan
    {
        get { return idPesanan; }
        set { idPesanan = value; }
    }
    
    public string NamaTujuan
    {
        get { return namaTujuan; }
        set { namaTujuan = value; }
    }
   

    public PesananTransportasi (string nama, string id, string namaTujuan)
    {
        namaPenumpang = nama;
        idPesanan = id;
        this.namaTujuan = namaTujuan;
    }
    public void TampilkanInfo()
    {
        Console.WriteLine($"Nama: {namaPenumpang} | ID: {idPesanan} | Nama Tujuan: {namaTujuan}");
    }

    public abstract int HitungTarif(int jarakKm);
}

class LayananMotor : PesananTransportasi
{
    private int tarifPerKm;

    public LayananMotor(string nama, string id, string namaTujuan, int tarifPerKm)
        : base(nama, id, namaTujuan)
    {
        this.tarifPerKm = tarifPerKm;
    }

    public override int HitungTarif(int jarakKm)
    {
        return jarakKm * tarifPerKm;
    }
}

class LayananMobil : PesananTransportasi
{
    private int tarifPerKm;
    private int biayaTol;

    public LayananMobil(string nama, string id, string lokasi, int tarifPerKm, int biayaTol)
        : base(nama, id, lokasi)
    {
        this.tarifPerKm = tarifPerKm;
        this.biayaTol = biayaTol;
    }
    public override int HitungTarif(int jarakKm)
    {
        return (jarakKm * tarifPerKm) + biayaTol;
    }
}

class RiwayatPerjalanan
{
    private string jenisLayanan;
    private int jarakKm;
    private string tanggalpesan;

    public RiwayatPerjalanan(string jenisLayanan, int jarakKm, string tanggalpesan)
    {
        this.jenisLayanan = jenisLayanan;
        this.jarakKm = jarakKm;
        this.tanggalpesan = tanggalpesan;
    }

    public void CetakRiwayat(int nomor)
    {
        Console.WriteLine($"{nomor}. {jenisLayanan} | Jarak: {jarakKm} km | Tanggal: {tanggalpesan}");
    }
}

    class Program
{
    static void Main(string[] args)
    {
        LayananMobil pesananBudi = new LayananMobil("Budi", "TRX01", "Stasiun", 5000, 15000);
        int jarakTempuh = 10;
        string tanggal = "10-10-2025";

        RiwayatPerjalanan riwayatBudi = new RiwayatPerjalanan("Mobil", jarakTempuh, tanggal);

        pesananBudi.TampilkanInfo();

        int totalBayar = pesananBudi.HitungTarif(jarakTempuh);
        Console.WriteLine($"Total: Rp {totalBayar}");

        riwayatBudi.CetakRiwayat(1);

    }
}