namespace RepairFlow;
public class Tablet : Cihaz
{
    public override bool OnarilabilirMi()
    {
        if (this.ArizaSeviyesi == 4 || this.ArizaSeviyesi == 5)
            return false;
        return true;
    }

    public override decimal OnarımUcretiHesapla()
    {
        decimal toplam = 0;
        decimal temelIscilik = 250;
        decimal dokunmatikOnarimi = 1200;
        decimal sarjsoketiOnarimi = 500;
        if (GarantiKapsamindaMi)
        {
            toplam = dokunmatikOnarimi + sarjsoketiOnarimi + this.ParcaMaliyeti;
            return toplam;
        }
        else
        {
            toplam = temelIscilik + dokunmatikOnarimi + sarjsoketiOnarimi + this.ParcaMaliyeti;
            return toplam;
        }
    }

    public override int TahminiOnarimSuresi()
    {
        return this.ArizaSeviyesi + 1;
    }

    public bool DokunmatikArizaliMi()
    {
        return true; //İçi dolaca
    }

    public bool ŞarjSoketiArizaliMi()
    {
        return true; //İçi dolacak
    }
}
