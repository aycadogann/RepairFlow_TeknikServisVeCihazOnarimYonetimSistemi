namespace RepairFlow;

public class Telefon : Cihaz
{
    public override bool OnarilabilirMi()
    {
        if(this.ArizaSeviyesi==5)
        {
            Console.WriteLine("Arıza seviyesi 5 olan cihazlar onarılamaz");
            return false;
        }
        return true;
    }

    public override decimal OnarımUcretiHesapla()
    {
        throw new NotImplementedException();
    }

    public override int TahminiOnarimSuresi()
    {
        return this.ArizaSeviyesi;
    }

    public bool EkranHasarliMi()
    {
        return true; //içi dolacak
    }
    public bool BataryaHasarliMi()
    {
        return true; //içi dolacak
    }
}
