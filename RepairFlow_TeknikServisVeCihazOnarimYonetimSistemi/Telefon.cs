namespace RepairFlow;

public class Telefon : Cihaz
{
    public bool EkranHasarliMi { get; set; }
    public bool BataryaHasarliMi { get; set; }
    public override bool OnarilabilirMi()
    {
        if (this.ArizaSeviyesi == 5)
        {
            Console.WriteLine("Arıza seviyesi 5 olan cihazlar onarılamaz");
            return false;
        }
        return true;
    }

    public override decimal OnarimUcretiHesapla()
    {
        decimal toplam = 0m;
        decimal temelIscilik = 300m;
        decimal ekranOnarimi = 1500m;
        decimal bataryaOnarimi = 800m;

        if (this.Durum == CihazDurumu.Onarilamadi)
        {
            return toplam;
        }
        if (!GarantiKapsamindaMi)
            toplam += temelIscilik;
        if (EkranHasarliMi)
            toplam += ekranOnarimi;
        if (BataryaHasarliMi)
            toplam += bataryaOnarimi;
        toplam += ParcaMaliyeti;

        return toplam;

    }

    public override int TahminiOnarimSuresi()
    {
        return ArizaSeviyesi;
    }
}
