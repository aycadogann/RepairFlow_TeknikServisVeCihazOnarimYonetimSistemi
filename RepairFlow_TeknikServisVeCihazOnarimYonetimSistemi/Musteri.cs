namespace RepairFlow;

public class Musteri
{
    private static int sayac=1000;
    public Musteri(string adSoyad)
    {
        sayac++;
        MusteriNumarasi = "MST-"+sayac.ToString();
        AdSoyad = adSoyad;

    }
    public string MusteriNumarasi { get; set; }
    public string AdSoyad { get; set; }
    public string? TelefonNumarasi { get; set; }
    public string? Email { get; set; }
    public List<Cihaz> Cihazlar = new List<Cihaz>();

    public void MusteriBilgisiGoster()
    {
        Console.WriteLine("===Müşteri Bilgisi===");
        Console.WriteLine($"Müşteri numarası: {MusteriNumarasi}" +
            $"\nAd Soyad: {AdSoyad}" +
            $"\nTelefon numarası: {TelefonNumarasi}" +
            $"\nEmail: {Email}");
    }

    public int ToplamCihazSayisi()
    {
        return Cihazlar.Count;
    }

    public decimal ToplamOnarimUcreti()
    {
        if (Cihazlar.Count == 0) return 0m;

        decimal toplamUcret = 0m;
        foreach (var cihaz in Cihazlar)
        {
            //onarılmış ama teslim edilmiş cihazlar için tekrar bak
            if (cihaz.Durum == CihazDurumu.Onarildi || cihaz.Durum == CihazDurumu.TeslimEdildi)
            {
                toplamUcret += cihaz.OnarimUcretiHesapla();
            }
        }
        return toplamUcret;
    }
}
//Bir müşterinin cihazı başka bir müşterinin listesine yanlışlıkla eklenmemeli.