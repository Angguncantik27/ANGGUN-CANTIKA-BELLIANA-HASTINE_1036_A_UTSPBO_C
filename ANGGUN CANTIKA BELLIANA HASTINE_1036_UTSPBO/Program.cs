using System;

abstract class TiketBioskop
{
    private string namaPenonton;
    private string idBooking;
    private string judulFilm;

    private List<RiwayatNonton> riwayatList = new List<RiwayatNonton>();

    public string NamaPenonton
    {
        get
        {
            return namaPenonton;
        }
        set
        {
            namaPenonton = value;
        }
    }

    public string IdBooking
    {
        get
        {
            return idBooking;
        }
        set
        {
            idBooking = value;
        }
    }

    public string JudulFilm
    {
        get
        {
            return judulFilm;
        }
        set
        {
            judulFilm = value;
        }
    }

    public TiketBioskop(string namaPenonton, string idBooking, string judulFilm)
    {
        this.namaPenonton = namaPenonton;
        this.idBooking = idBooking;
        this.judulFilm = judulFilm;
    }

    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {namaPenonton} | ID: {idBooking} | Film: {judulFilm}");
    }

    public abstract double HitungTotalHarga(int jumlahTiket);

    public void TambahRiwayat(RiwayatNonton riwayat)
    {
        riwayatList.Add(riwayat);
    }

    public void CetakRiwayat()
    {

        foreach (RiwayatNonton r in riwayatList)
        {
            Console.WriteLine($"{r.JenisStudio} | {r.JumlahTiket} tiket | {r.TanggalNonton} ");
        }
    }
}

class TiketReguler : TiketBioskop
{
    public double HargaTiket { get; set; }

    public TiketReguler(string namaPenonton, string idBooking, string judulFilm, double hargaTiket) : base(namaPenonton, idBooking, judulFilm)
    {
        HargaTiket = hargaTiket;
    }

    public override double HitungTotalHarga(int jumlahTiket)
    {
        return jumlahTiket * HargaTiket;
    }
}

class TiketPremiere : TiketBioskop
{
    public double HargaTiket { get; set; }
    public double BiayaLounge { get; set; }

    public TiketPremiere(string namaPenonton, string idBooking, string judulFilm, double hargaTiket, double biayaLounge) : base(namaPenonton, idBooking, judulFilm)
    {
        HargaTiket = hargaTiket;
        BiayaLounge = biayaLounge;
    }

    public override double HitungTotalHarga(int jumlahTiket)
    {
        return (jumlahTiket * HargaTiket) + BiayaLounge;
    }
}

class RiwayatNonton
{
    public string JenisStudio { get; set; }
    public int JumlahTiket { get; set; }
    public string TanggalNonton { get; set; }

    public RiwayatNonton(string jenisStudio, int jumlahTiket, string tanggalNonton)
    {
        JenisStudio = jenisStudio;
        JumlahTiket = jumlahTiket;
        TanggalNonton = tanggalNonton;
    }
}

class Program
{
    static void Main(string[] args)
    {
        TiketPremiere pengunjung1 = new TiketPremiere("Andi","BKS02","Spider-Man",70000, 40000);

        pengunjung1.TampilInfo();

        int jumlahPremiere = 3;
        double totalPremiere = pengunjung1.HitungTotalHarga(jumlahPremiere);

        Console.WriteLine($"Total: Rp {totalPremiere}");
        pengunjung1.TambahRiwayat(new RiwayatNonton($"1. Priemere", jumlahPremiere, "12-10-2025"));

        pengunjung1.CetakRiwayat();
    }
}


