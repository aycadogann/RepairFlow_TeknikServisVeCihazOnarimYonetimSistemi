namespace RepairFlow;
public class Tablet : Cihaz
{
    public bool DokunmatikArizaliMi { get; set; }
    public bool SarjSoketiArizaliMi { get; set; }
    public override bool OnarilabilirMi()
    {
        if (this.ArizaSeviyesi == 4 || this.ArizaSeviyesi == 5)
            return false;
        return true;
    }

    public override decimal OnarimUcretiHesapla()
    {
        decimal toplam = 0m;
        decimal temelIscilik = 250m;
        decimal dokunmatikOnarimi = 1200m;
        decimal sarjsoketiOnarimi = 500m;

        if (this.Durum == CihazDurumu.Onarilamadi)
        {
            return toplam;
        }
        if (!GarantiKapsamindaMi)
            toplam += temelIscilik;
        if (DokunmatikArizaliMi)
            toplam += dokunmatikOnarimi;
        if (SarjSoketiArizaliMi)
            toplam += sarjsoketiOnarimi;
        toplam += ParcaMaliyeti;

        return toplam;
    }

    public override int TahminiOnarimSuresi()
    {
        return this.ArizaSeviyesi + 1;
    }

}
