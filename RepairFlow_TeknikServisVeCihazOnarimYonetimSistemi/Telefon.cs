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
        decimal temelIscilik = 300;
        decimal ekranOnarimi = 1500;
        decimal bataryaOnarimi = 800;

        if (!GarantiKapsamindaMi)
            toplam += temelIscilik;
        if (EkranHasarliMi)
            toplam += ekranOnarimi;
        if (BataryaHasarliMi)
            toplam += bataryaOnarimi;
        toplam += ParcaMaliyeti;

        return toplam;

    }
}
