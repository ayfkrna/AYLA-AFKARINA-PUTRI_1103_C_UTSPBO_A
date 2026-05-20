using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
public class PesananTransportasi
{
    private string namaPenumpang { get; set; }
    private int idPesanan { get; set; }
    private string lokasiTujuan { get; set; }

    private PesananTransportasi(string namaPenumpang, int idPesanan, string lokasiTujuan)
    {
        this.namaPenumpang = namaPenumpang;
        this.idPesanan = idPesanan;
        this.lokasiTujuan = lokasiTujuan;   
    }

    private void TampilkanInfo()
    {
        Console.WriteLine("TampilkanInfo");
        Console.WriteLine($"Informasi Pelanggan", namaPenumpang);
        Console.WriteLine($"Informasi Pelanggan", idPesanan);
        Console.WriteLine($"Informasi Pelanggan", lokasiTujuan);
    }

    class Program
    {
        static void main()
        {
            PesananTransportasi user1 = new PesananTransportasi("Ayla", 10000);
        }
    }

}


class LayananTransportasi : PesananTransportasi
{
    private string hargaPerKm {  get; set; }
    private string biayaTol { get; set; }
}

