namespace RepairFlow;

public class Teknisyen
{
    public Teknisyen(string teknisyenNumarasi, string adSoyad, string uzmanlikAlani ,int maksimumCihazKapasitesi)
    {
        TeknisyenNumarasi = teknisyenNumarasi;
        AdSoyad = adSoyad;
        UzmanlikAlani=uzmanlikAlani;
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
        if(string.IsNullOrWhiteSpace(this.TeknisyenNumarasi))
        {
            Console.WriteLine("Teknisyen numarası boş olamaz");
            return false;
        }
        if (AktifCihazlar.Count >= MaksimumCihazKapasitesi)
            return false;

        return true;
    }

}
