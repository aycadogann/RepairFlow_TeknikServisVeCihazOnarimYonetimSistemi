namespace RepairFlow;

public class Teknisyen
{
    public Teknisyen(string teknisyenNumarasi, string adSoyad, int maksimumCihazKapasitesi)
    {
        TeknisyenNumarasi = teknisyenNumarasi;
        AdSoyad = adSoyad;
        MaksimumCihazKapasitesi = maksimumCihazKapasitesi;
    }
    public string TeknisyenNumarasi { get; set; }
    public string AdSoyad { get; set; }
    public int MaksimumCihazKapasitesi { get; set; }
    public int TamamlananOnarimSayisi { get; set; }

    public List<Cihaz> AktifCihazlar = new List<Cihaz>();


}
