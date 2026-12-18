namespace RepairFlow;

public class Bilgisayar : Cihaz
{
    public bool AnakartArizaliMi {  get; set; }
    public bool DepolamaBirimiArizaliMi { get; set; }
    public override bool OnarilabilirMi()
    {
       if(this.ArizaSeviyesi==5 && AnakartArizaliMi)
        {
            Console.WriteLine("Arıza seviyesi 5 olan ve anakart arızası bulunan cihazlar onarılamaz.");
            return false;
        }
       return true;
    }

    public override decimal OnarimUcretiHesapla()
    {
        decimal toplam = 0m;
        decimal temelIscilik = 600m;
        decimal anakartOnarimi = 2500m;
        decimal depolamaBirimiOnarimi = 1000m;

        if (this.Durum == CihazDurumu.Onarilamadi)
        {
            return toplam;
        }
        if (!GarantiKapsamindaMi)
        {
            toplam += temelIscilik;
        }
        if (AnakartArizaliMi)
        {
            toplam += anakartOnarimi;
        }
        if(DepolamaBirimiArizaliMi)
        {
            toplam += depolamaBirimiOnarimi;
        }
        toplam += ParcaMaliyeti;
        return toplam;
    }

    public override int TahminiOnarimSuresi()
    {
        return  this.ArizaSeviyesi*2;
    }
}
