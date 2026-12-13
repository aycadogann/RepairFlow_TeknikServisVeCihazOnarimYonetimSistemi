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

    public override decimal OnarımUcretiHesapla()
    {
        int temelIscilik = 600;
        int anakartOnarimi = 2500;
        int depolamaBirimiOnarimi = 500;
        int toplam = temelIscilik + anakartOnarimi + depolamaBirimiOnarimi + (int)this.ParcaMaliyeti;
        return toplam;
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
