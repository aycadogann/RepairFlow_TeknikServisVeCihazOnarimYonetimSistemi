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
        int temelIscilik = 250;
        int dokunmatikOnarimi = 1200;
        int sarjsoketiOnarimi = 500;
        int toplam = temelIscilik + dokunmatikOnarimi + sarjsoketiOnarimi + (int)this.ParcaMaliyeti;
        return toplam;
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
