namespace RepairFlow;

public class Teknisyen
{
    public Teknisyen(string teknisyenNumarasi, string adSoyad, string uzmanlikAlani, int maksimumCihazKapasitesi)
    {
        TeknisyenNumarasi = teknisyenNumarasi;
        AdSoyad = adSoyad;
        UzmanlikAlani = uzmanlikAlani;
        MaksimumCihazKapasitesi = maksimumCihazKapasitesi;
    }
    public string TeknisyenNumarasi { get; set; }
    public string AdSoyad { get; set; }
    public string UzmanlikAlani { get; set; }
    public int MaksimumCihazKapasitesi { get; set; }
    public int TamamlananOnarimSayisi { get; set; }

    public List<Cihaz> AktifCihazlar = new List<Cihaz>();

    public bool KapasiteVarMi()
    {
        if (string.IsNullOrWhiteSpace(this.TeknisyenNumarasi))
        {
            Console.WriteLine("Teknisyen numarası boş olamaz");
            return false;
        }
        if (AktifCihazlar.Count >= MaksimumCihazKapasitesi)
            return false;

        return true;
    }
    public bool CihazAta(Cihaz cihaz)
    {
        if (cihaz == null || string.IsNullOrWhiteSpace(cihaz.ServisTakipNumarasi))
        {
            Console.WriteLine("cihaz boş olamaz");
            return false;
        }
        if (!KapasiteVarMi())
        {
            Console.WriteLine("Teknisyen kapasitesi dolu");
            return false;
        }
        if (!string.IsNullOrWhiteSpace(cihaz.TeknisyenNumarasi))
        {
            Console.WriteLine("Cihazın teknisyen ataması zaten yapılmış");
            return false;
        }
        if (cihaz is Bilgisayar bilgisayar)
        {
            if (!this.UzmanlikAlani.Equals("Bilgisayar", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Teknisyenin uzmanlık alanı cihaz türüne uygun değil");
                return false;
            }
        }
        if (cihaz is Telefon telefon)
        {
            if (!this.UzmanlikAlani.Equals("Telefon", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Teknisyenin uzmanlık alanı cihaz türüne uygun değil");
                return false;
            }
        }
        if (cihaz is Tablet tablet)
        {
            if (!this.UzmanlikAlani.Equals("Tablet", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Teknisyenin uzmanlık alanı cihaz türüne uygun değil");
                return false;
            }
        }
        if (this.AktifCihazlar.Contains(cihaz))
        {
            Console.WriteLine("Cihaz aktif cihazlar listesinde kayıtllı");
            return false;
        }
        this.AktifCihazlar.Add(cihaz);
        cihaz.TeknisyenNumarasi = this.TeknisyenNumarasi;
        return true;
    }

    public bool CihazCikar(Cihaz cihaz)
    {
        if (cihaz == null || string.IsNullOrWhiteSpace(cihaz.ServisTakipNumarasi))
        {
            Console.WriteLine("cihaz boş olamaz");
            return false;
        }

        AktifCihazlar.Remove(cihaz);
        return true;
    }
    public void TeknisyenBilgisiGoster()
    {
        Console.WriteLine("\n===Teknisyen Bilgisi===");
        Console.WriteLine($"Teknisyen numarası: {this.TeknisyenNumarasi}");
        Console.WriteLine($"Teknisyen adı soyadı: {this.AdSoyad}");
        Console.WriteLine($"Uzmanlık alanı: {this.UzmanlikAlani}");
        Console.WriteLine($"Maksimum cihaz kapasitesi: {this.MaksimumCihazKapasitesi}");
        Console.WriteLine($"Tamamlanan onarım sayısı: {this.TamamlananOnarimSayisi}");
        Console.WriteLine($"Aktif cihaz sayısı: {this.AktifCihazlar.Count}");
    }
}
