List<Kendaraan> data_kendaraan = new List<Kendaraan>()
{
    new Kendaraan("Civic", 110000, "R 2112 C"),
    new Kendaraan("BYD", 170000, "N 1617 M" ),
    new Mobil("Hyundai", 200000, "L 1117 K"),
    new Mobil("Honda", 150000, "M 6767 L"),
    new MiniBus("Lexus", 500000, "H 7117 K"),
    new MiniBus("Toyota", 300000, "K 7167 L")
};

while (true)
{
    Console.Clear();

    Console.WriteLine("-----RENTAL KENDARAAN-----");
    Console.WriteLine("\nDAFTAR KENDARAAN::");

    foreach (var dk in data_kendaraan)
    {
        dk.tampilkanInfo();
    }

    Console.WriteLine("\nPILIH MENU:");
    Console.WriteLine("1. Sewa\n2. Kembali\n3. Keluar");
    Console.Write("Masukkan Pilihan Anda:");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        //prosses sewa
        Console.Write("\nInput nama kendaraan:");
        string nama_kendaraan = Console.ReadLine();

        var cari_kendaraan = data_kendaraan.FirstOrDefault(ck => string.Equals(ck.NamaKendaraan, nama_kendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_kendaraan == null)
        {
            Console.WriteLine("\nKendaraan tidak ditemukan");
        }
        else if (cari_kendaraan.IsAvailable)
        {
            Console.Write("\nIput jumlah hari sewa:");
            int hari = int.Parse(Console.ReadLine());

            double total_sewa = cari_kendaraan.HitungTotal(hari);

            cari_kendaraan.UbahStatus();

            Console.WriteLine($"Total pembayaran sewa: Rp{total_sewa}\n");
        }
        else
        {
            Console.WriteLine("\nKendaraan tidak tersedia");
        }
    }
    else if (pilihan == "2")
    {
        //prosses kembali
        Console.Write("\nInput nama kendaraan:");
        string nama_kendaraan = Console.ReadLine();

        var cari_kendaraan = data_kendaraan.FirstOrDefault(ck => string.Equals(ck.NamaKendaraan, nama_kendaraan, StringComparison.OrdinalIgnoreCase));

        if (cari_kendaraan == null)
        {
            Console.WriteLine("\nKendaraan tidak ditemukan");
        }
        else if (!cari_kendaraan.IsAvailable)
        {
            cari_kendaraan.UbahStatus();

            Console.WriteLine("\nKendaraan berhasil dikembalikan!");
        }
        else
        {
            Console.WriteLine("\nProses pengembalian tidak bisa dilakukan!");
        }
    }
    else if (pilihan == "3")
    {
        Console.WriteLine("Tekan ENTER untuk menutup apikasi...");
        Console.ReadLine();
        break;
    }
    else
    {
        Console.WriteLine("\nPilihan Invalid");
    }
    Console.WriteLine("\nTekan ENTER untuk mengulang...");
    Console.ReadLine();
}

class Kendaraan
{
    protected string _namaKendaraan;
    protected double _HargaSewaPerHari;
    protected string _nomorPolisi;
    protected bool _isAvailable = true;

    public Kendaraan(string nama_Kendaraan, double harga_Sewa, string nomor_Polisi)
    {
        _namaKendaraan = nama_Kendaraan;
        _HargaSewaPerHari = harga_Sewa;
        _nomorPolisi = nomor_Polisi;
        _isAvailable = true;
    }

    //property 
    public string NamaKendaraan
    {
        get { return _namaKendaraan; }
        set { _namaKendaraan = value; }

    }

    public double HargaSewa
    {
        get { return _HargaSewaPerHari; }
        set
        {
            if (value > 0)
            {
                _HargaSewaPerHari = value;
            }
            else
            {
                Console.WriteLine("Harga sewa harus lebih besar dari 0");
            }
        }
    }

    public string NomorPolisi
    {
        get { return _nomorPolisi; }
    }

    public bool IsAvailable
    {
        get { return _isAvailable; }
    }
    public void tampilkanInfo()
    {
        Console.WriteLine($"{_namaKendaraan} | {_nomorPolisi} | Rp {_HargaSewaPerHari} / hari | {(_isAvailable ? "Tersedia" : "Tidak tersedia")} ");
    }
    public void UbahStatus()
    {
        _isAvailable = !_isAvailable;
    }

    public virtual double HitungTotal(int jumlahHari)
    {
        return _HargaSewaPerHari * jumlahHari;
    }
}

class Mobil : Kendaraan
{
    private double _biayaAsuransi;
    public Mobil(string nama_Kendaraan, double harga_Sewa, string nomor_Polisi)
        : base(nama_Kendaraan, harga_Sewa, nomor_Polisi)
    {
        _biayaAsuransi = 50000;
    }
    public override double HitungTotal(int jumlahHari)
    {
        // base = memamnggil member parent(HitungTotal)
        return base.HitungTotal(jumlahHari) + _biayaAsuransi;

    }
}

class MiniBus : Kendaraan
{
    private double _biayaSopir;
    public MiniBus(string nama_Kendaraan, double harga_Sewa, string nomor_Polisi)
        : base(nama_Kendaraan, harga_Sewa, nomor_Polisi)
    {
        _biayaSopir = 100000;
    }
    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + _biayaSopir * jumlahHari;

    }
}