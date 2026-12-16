using RepairFlow;

string secim;

List<Musteri> musteriler = new List<Musteri>();
List<Cihaz> cihazlar = new List<Cihaz>();
List<Teknisyen> teknisyenler = new List<Teknisyen>();
Dictionary<string, Cihaz> cihazBul = new Dictionary<string, Cihaz>(StringComparer.OrdinalIgnoreCase);
Dictionary<string, Teknisyen> teknisyenBul = new Dictionary<string, Teknisyen>(StringComparer.OrdinalIgnoreCase);
Queue<Cihaz> cihazKuyruk = new Queue<Cihaz>();
Stack<Cihaz> cihazYigin = new Stack<Cihaz>();


do
{
    Console.WriteLine(new string('=', 40));
    Console.WriteLine("     REPAIRFLOW TEKNİK SERVİS");
    Console.WriteLine(new string('=', 40));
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
    Console.WriteLine("12. Cihaz sorgula");
    Console.WriteLine("13. Müşteri bilgilerini görüntüle");
    Console.WriteLine("14. Teknisyen bilgilerini görüntüle");
    Console.WriteLine("15. Tüm cihazları listele");
    Console.WriteLine("16. İstatistik ve raporlar");
    Console.WriteLine("\n\n0. Çıkış");
    Console.Write("\n\nSeçiminiz:  ");
    secim = Console.ReadLine() ?? "0";

    switch (secim)
    {
        case "0":
            Console.WriteLine("Çıkış yapılıyor...");
            break;
        case "1":
            {
                Console.Write("Müşteri numarasını giriniz: ");
                string musteriNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(musteriNo))
                {
                    Console.WriteLine("Müşteri numarası boş olamaz");
                    break;
                }
                Console.Write("Müşteri ad soyadını giriniz: ");
                string adSoyad = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(adSoyad))
                {
                    Console.WriteLine("Müşteri adı soyadı boş olamaz");
                    break;
                }
                Console.Write("Telefon numarasını giriniz: ");
                string telefonNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(telefonNo))
                {
                    Console.WriteLine("Telefon numarası boş olamaz");
                    break;
                }
                Console.Write("Mail adresini giriniz: ");
                string email = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(email))
                {
                    Console.WriteLine("Mail adresi boş olamaz");
                    break;
                }
                //Musteri musteri = new Musteri(musteriNo, adSoyad, telefonNo, email);
                Musteri musteri = new Musteri(musteriNo, adSoyad) { TelefonNumarasi = telefonNo, Email = email };
                if (MusteriKaydet(musteri))
                {
                    Console.WriteLine("Müşteri başarılı bir şekilde kaydedildi.");
                }
            }
            break;
        case "2":
            {
                Console.Write("Teknisyen numarasını giriniz: ");
                string teknisyenNo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Teknisyen adı soyadını giriniz: ");
                string adSoyad = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Uzmanlık alanını giriniz (1-Bilgisayar 2-Telefon 3-Tablet): ");
                string uzmanlikSecim = Console.ReadLine() ?? "";
                Console.Write("Maksimum cihaz kapasitesini giriniz: ");
                if(!int.TryParse(Console.ReadLine(),out int yeniCihazKapasite) && yeniCihazKapasite<=0)
                {
                    Console.WriteLine("Geçersiz kapasite girişi!");
                    continue;
                }
                string uzmanlikAlani="";
                if(uzmanlikSecim=="1")
                    uzmanlikAlani = "Bilgisayar";
                else if (uzmanlikSecim == "2")
                    uzmanlikAlani = "Telefon";
                else if (uzmanlikSecim == "3")
                    uzmanlikAlani = "Tablet";
                else
                {
                    Console.WriteLine("Geçersiz giriş");
                    continue;
                }
                Teknisyen teknisyen = new Teknisyen(teknisyenNo, adSoyad, uzmanlikAlani, yeniCihazKapasite);
                if(TeknisyenKaydet(teknisyen))
                {
                    Console.WriteLine("Teknisyen başarılı bir şekilde kaydedildi.");
                }

            }
            break;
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
while (secim != "0");

bool MusteriKaydet(Musteri musteri)
{
    if (musteri == null)
    {
        Console.WriteLine("Müşteri boş olamaz");
        return false;
    }
    foreach (var item in musteriler)
    {
        //if (string.Equals(item.MusteriNumarasi, musteri.MusteriNumarasi, StringComparison.OrdinalIgnoreCase))
        if (item.MusteriNumarasi.ToUpper() == musteri.MusteriNumarasi.ToUpper())
        {
            Console.WriteLine("Müşteri zaten kayıtlı");
            return false;
        }
    }
    musteriler.Add(musteri);
    return true;
}

bool TeknisyenKaydet(Teknisyen teknisyen)
{
    if (teknisyen == null || string.IsNullOrWhiteSpace(teknisyen.TeknisyenNumarasi))
    {
        Console.WriteLine("Teknisyen numarası boş olamaz");
        return false;
    }
    foreach (var item in teknisyenler)
    {
        if(item.TeknisyenNumarasi.ToUpper()==teknisyen.TeknisyenNumarasi.ToUpper())
        {
            Console.WriteLine("Teknisyen zaten kayıtlı");
            return false;
        }
    }

    teknisyenler.Add(teknisyen);
    teknisyenBul.Add(teknisyen.TeknisyenNumarasi, teknisyen);
    return true;

}