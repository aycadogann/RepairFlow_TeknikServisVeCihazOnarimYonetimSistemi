namespace RepairFlow;

public abstract class Cihaz : IOnarilabilir
{
    private static int sayac = 1000;
    protected Cihaz()
    {
        sayac++;
        ServisTakipNumarasi = "SRV-" + sayac.ToString();
        KayitTarihi = DateTime.Now;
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
    public CihazDurumu? OnarimSonucu { get; set; }
    public decimal KesinlesenUcret { get; set; }
    public bool OdemeAlindiMi { get; set; }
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
        if (this.Durum == cihazDurumu)
        {
            Console.WriteLine($"Cihaz durumu zaten {cihazDurumu}");
            return false;
        }
        if(this.Durum == CihazDurumu.IncelemeBekliyor)
        {
            //if(cihazDurumu==CihazDurumu.Incelendi || cihazDurumu==CihazDurumu.Onarimda)
            if(cihazDurumu==CihazDurumu.Incelendi)
            {
                this.Durum = cihazDurumu;
                return true;
            }
            Console.WriteLine("Geçersiz geçiş");
            return false;
        }
        else if(this.Durum==CihazDurumu.Incelendi)
        {
            //if(cihazDurumu==CihazDurumu.Onarimda || cihazDurumu==CihazDurumu.TeslimEdildi)
            if(cihazDurumu==CihazDurumu.Onarimda)
            {
                this.Durum = cihazDurumu;
                return true;
            }
            Console.WriteLine("Geçersiz geçiş");
            return false;
        }
        else if (this.Durum == CihazDurumu.Onarimda)
        {
            if (cihazDurumu == CihazDurumu.Onarildi || cihazDurumu == CihazDurumu.Onarilamadi
                || cihazDurumu == CihazDurumu.IncelemeBekliyor)
            {
                this.Durum = cihazDurumu;
                return true;
            }
            Console.WriteLine("Geçersiz geçiş");
            return false;
        }
        else if (this.Durum == CihazDurumu.Onarildi || this.Durum==CihazDurumu.Onarilamadi)
        {
            if (cihazDurumu == CihazDurumu.TeslimEdildi)
            {
                this.Durum = CihazDurumu.TeslimEdildi;
                return true;
            }
            else 
            {
                Console.WriteLine("Geçersiz geçiş");
                return false; 
            }
        }
        else if (this.Durum == CihazDurumu.TeslimEdildi)
        {
            Console.WriteLine("Cihaz teslim edilmiş");
            return false;
        }
        Console.WriteLine("Geçersiz geçiş");
        return false;
    }
    public void CihazBilgisiGoster()
    {
        Console.WriteLine("\n===Cihaz Bilgisi===");
        Console.WriteLine($"Servis takip numarası: {this.ServisTakipNumarasi}");
        //Console.WriteLine($"Seri numarası: {this.SeriNumarasi}");
        Console.WriteLine($"Müşteri numarası: {this.MusteriNumarasi}");
        Console.WriteLine($"Teknisyen numarası: {this.TeknisyenNumarasi}");
        Console.WriteLine($"Marka: {this.Marka}");
        Console.WriteLine($"Model: {this.Model}");
        Console.WriteLine($"Arıza açıklaması: {this.ArizaAciklamasi}");
        //Console.WriteLine($"Arıza seviyesi: {this.ArizaSeviyesi}");
        //Console.WriteLine($"Parça maliyeti: {this.ParcaMaliyeti}");
        Console.WriteLine($"Durumu: {this.Durum}");
        Console.WriteLine($"Kayıt tarihi: {KayitTarihi}");
        //Console.WriteLine($"Garanti kapsamında mı: {(this.GarantiKapsamindaMi ? "Evet" : "Hayır")}");
    
    //ücret bilgisini ekle
    }

}
