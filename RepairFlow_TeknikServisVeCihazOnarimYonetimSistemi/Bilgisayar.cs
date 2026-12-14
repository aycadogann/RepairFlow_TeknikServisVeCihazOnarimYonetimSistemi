namespace RepairFlow;

public class Bilgisayar : Cihaz
{
    public override bool OnarilabilirMi()
    {
       if(this.ArizaSeviyesi==5 && this.AnakartArizaliMi())
        {
            Console.WriteLine("Arıza seviyesi 5 olan ve anakart arızası bulunan cihazlar onarılamaz.");
            return false;
        }
       return true;
    }

    public override decimal OnarimUcretiHesapla()
    {
        decimal toplam = 0;
        decimal temelIscilik = 600;
        decimal anakartOnarimi = 2500;
        decimal depolamaBirimiOnarimi = 1000;
        if (GarantiKapsamindaMi)
        {
            toplam = anakartOnarimi + depolamaBirimiOnarimi + this.ParcaMaliyeti;
            return toplam;
        }
        else
        {
            toplam = temelIscilik + anakartOnarimi + depolamaBirimiOnarimi + this.ParcaMaliyeti;
            return toplam;
        }
    }

    public override int TahminiOnarimSuresi()
    {
        return  this.ArizaSeviyesi*2;
    }

    public bool AnakartArizaliMi()
    {
        return true; //İçi dolacak
    }
    public bool DepolamaBirimiArizaliMi()
    {
        return true; //İçi dolacak
    }
}
