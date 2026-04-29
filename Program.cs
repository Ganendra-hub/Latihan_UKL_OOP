List<Kendaraan> data_kendaraan = new List<Kendaraan>()
{
    new Kendaraan("Vario", 125000, "N 4588 JY"),
    new Kendaraan("NMax", 150000, "B 6738 NB"),

};

class Kendaraan
{
    protected string _namaKendaraan;
    protected double _hargaSewaPerHari;
    protected string _nomorPolisi;
    protected bool _IsAvailable;

    public Kendaraan(string nama_Kendaraan, double harga_sewa, string nomor_polisi)
    {
        _namaKendaraan = nama_Kendaraan;
        _hargaSewaPerHari = harga_sewa;
        _nomorPolisi = nomor_polisi;
        _IsAvailable = true;
    }
    public string NamaKendaraan
    {
        get { return _namaKendaraan; }
        set { _namaKendaraan = value; }
    }
    public double HargaSewa
    {
        get { return _hargaSewaPerHari;}
        set { 
        if (value > 0)
            {
                _hargaSewaPerHari = value;
            }
            else
            {
                Console.WriteLine("Harga sewa harus lebih besar dari 0.");
            }
        }
    }
    public string NomerPolisi
    {
        get { return _nomorPolisi; }
    }
    public bool IsAvailable
    {
        get { return _IsAvailable;  }
    }
    public void tampilkanInfo()
    {
        Console.WriteLine($"Nama Kendaraan: {_namaKendaraan}");
        Console.WriteLine($"Harga Sewa Per Hari: {_hargaSewaPerHari}");
        Console.WriteLine($"Nomer Polisi: {_nomorPolisi}");
        Console.WriteLine($"Ketersediaan: {(_IsAvailable ? "Tersedia" : "Tidak Tersedia")}");
    }
    public void ubahstatus()
    {
        _IsAvailable = !_IsAvailable;
    }

    public virtual double hitungtotal(int jumlahHari)
    {
        return _hargaSewaPerHari * jumlahHari;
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
    public override double hitungtotal(int jumlahHari)
    {
        return base.hitungtotal (jumlahHari) * _biayaAsuransi;
    }
}

class MiniBus : Kendaraan
{
    private double _biayaSopir;
    public MiniBus (string nama_Kendaraan, double harga_Sewa, string nomor_Polisi)
        : base(nama_Kendaraan, harga_Sewa, nomor_Polisi)
    {
        _biayaSopir = 100000;
    }
    public override double hitungtotal(int jumlahHari)
    {
        return base.hitungtotal(jumlahHari) * _biayaSopir;
    }

}

