using RepairFlow;

string secim;

List<Musteri> musteriler=new List<Musteri>();
List<Cihaz> cihazlar=new List<Cihaz>();
List<Teknisyen> teknisyenler=new List<Teknisyen>();
Dictionary<string,Cihaz> cihazBul=new Dictionary<string, Cihaz>();
Dictionary<string,Teknisyen> teknisyenBul=new Dictionary<string, Teknisyen>();
Queue<Cihaz> cihazKuyruk=new Queue<Cihaz>();
Stack<Cihaz> cihazYigin=new Stack<Cihaz>();


do
{
    Console.WriteLine(new string('=',40));
    Console.WriteLine("     REPAIRFLOW TEKNİK SERVİS");
    Console.WriteLine(new string('=',40));
    Console.WriteLine("\n1. Müşteri kaydet");
    Console.WriteLine("2. Teknisyen kaydet");
    Console.WriteLine("3. Arızalı cihaz kaydet");
    Console.WriteLine("4. İnceleme kuyruğunu görüntüle");
    Console.WriteLine("5. Sıradaki cihazı incele");
    Console.WriteLine("6. Cihazı teknisyene ata");
    Console.WriteLine("7. Son teknisyen atamasını geri al");
    Console.WriteLine("8. Onarımı tamamla");
    Console.WriteLine("9. Cihazı başka teknisyene aktar");
    Console.WriteLine("10. Cihazı müşteriye teslim et");
    Console.WriteLine("11. Onarılmayan cihazları listele");
    Console.WriteLine("12. Onarılmayan cihazları listele");
    Console.WriteLine("13. Cihaz sorgula");
    Console.WriteLine("14. Müşteri bilgilerini görüntüle");
    Console.WriteLine("15. Tüm cihazları listele");
    Console.WriteLine("16. İstatistik ve raporlar");
    Console.WriteLine("\n\n0. Çıkış");
    Console.Write("\n\nSeçiminiz:  ");
    secim= Console.ReadLine() ?? "0";

    switch (secim)
    {
        case "0":
            Console.WriteLine("Çıkış yapılıyor...");
            break;
        //case "1":
        //case "2":
        //case "3":
        //case "4":
        //case "5":
        //case "6":
        //case "7":
        //case "8":
        //case "9":
        //case "10":
        //case "11":
        //case "12":
        //case "13":
        //case "14":
        //case "15":
        //case "16":
        default: 
            Console.WriteLine("Geçersiz seçim");
            break;
    }

}
while (secim!="0");