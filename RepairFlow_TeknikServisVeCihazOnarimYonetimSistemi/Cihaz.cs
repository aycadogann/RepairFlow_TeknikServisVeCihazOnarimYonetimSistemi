namespace RepairFlow;

public abstract class Cihaz:IOnarilabilir
{
    private static int sayac = 1000;
    protected Cihaz()
    {
        sayac++;
        ServisTakipNumarasi = "SRV-" + sayac.ToString();
        KayitTarihi=DateTime.Now;
    }
    private int arizaSeviyesi;
    private decimal parcaMaliyeti;
    public readonly string ServisTakipNumarasi;
    public string? SeriNumarasi { get; set; }
    public string? Marka { get; set; }
    public string? Model { get; set; }
    public string? MusteriNumarasi { get; set; }
    public string? TeknisyenNumarasi { get; set; }
    public string? ArizaAciklamasi { get; set; }
    public int ArizaSeviyesi
    {
        get => arizaSeviyesi;
        set
        {
            if (value < 1 || value > 5)
                throw new ArgumentOutOfRangeException(nameof(arizaSeviyesi), "Arıza seviyesi 1-5 arasında olabilir");
            else
                arizaSeviyesi = value;
        }
    }
    public decimal ParcaMaliyeti
    {
        get => parcaMaliyeti;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Parça maliyeti sıfırdan küçük olamaz");
            else
                parcaMaliyeti = value;
        }
    }
    public CihazDurumu Durum { get; private set; }
    
    public DateTime? KayitTarihi { get; set; }
    public bool GarantiKapsamindaMi { get; set; }

    public abstract decimal OnarimUcretiHesapla();
    public abstract bool OnarilabilirMi();
    public abstract int TahminiOnarimSuresi();
    public bool DurumGuncelle(CihazDurumu cihazDurumu)
    {
        if (!OnarilabilirMi())
        {
            return false;
        }
        this.Durum = cihazDurumu;
        return true;
    }
    public void CihazBilgisiGoster()
    {
        Console.WriteLine("\n===Cihaz Bilgisi===");
        Console.WriteLine($"Servis takip numarası: {this.ServisTakipNumarasi}");
        Console.WriteLine($"Seri numarası: {this.SeriNumarasi}");
        Console.WriteLine($"Müşteri numarası: {this.MusteriNumarasi}");
        Console.WriteLine($"Teknisyen numarası: {this.TeknisyenNumarasi}");
        Console.WriteLine($"Marka: {this.Marka}");
        Console.WriteLine($"Model: {this.Model}");
        Console.WriteLine($"Arıza açıklaması: {this.ArizaAciklamasi}");
        Console.WriteLine($"Arıza seviyesi: {this.ArizaSeviyesi}");
        Console.WriteLine($"Parça maliyeti: {this.ParcaMaliyeti}");
        Console.WriteLine($"Durumu: {this.Durum}");
        Console.WriteLine($"Kayıt tarihi: {KayitTarihi}");
        Console.WriteLine($"Garanti kapsamında mı: {(this.GarantiKapsamindaMi ? "Evet": "Hayır")}");
    }

}
