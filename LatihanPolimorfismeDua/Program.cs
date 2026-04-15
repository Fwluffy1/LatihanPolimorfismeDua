using System;

class MetodePembayaran
{
    public virtual void Bayar(int jumlah) => Console.WriteLine($"Memproses Rp{jumlah}");
}

class BankTransfer : MetodePembayaran
{
    public override void Bayar(int jumlah) => Console.WriteLine($"[Bank] Berhasil bayar Rp{jumlah}");
}

class EWallet : MetodePembayaran
{
    public override void Bayar(int jumlah) => Console.WriteLine($"[E-Wallet] Berhasil bayar Rp{jumlah}");
}

class KartuKredit : MetodePembayaran
{
    public override void Bayar(int jumlah) => Console.WriteLine($"[Kartu Kredit] Berhasil bayar Rp{jumlah}");
}

class Program
{
    static void Main()
    {
        Console.Write("Input Jumlah: ");
        int total = int.Parse(Console.ReadLine());

        Console.WriteLine("Pilih: 1.Bank, 2.E-Wallet, 3.Kartu");
        string pil = Console.ReadLine();

        // Menggunakan Switch Expression agar lebih pendek
        MetodePembayaran mp = pil switch
        {
            "1" => new BankTransfer(),
            "2" => new EWallet(),
            "3" => new KartuKredit(),
            _ => new MetodePembayaran()
        };

        mp.Bayar(total);
    }
}
