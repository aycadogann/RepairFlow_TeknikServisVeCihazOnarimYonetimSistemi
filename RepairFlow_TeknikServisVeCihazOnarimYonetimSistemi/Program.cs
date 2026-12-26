using RepairFlow;
using System.Text;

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
                if (string.IsNullOrWhiteSpace(teknisyenNo))
                {
                    Console.WriteLine("Teknisyen numarası boş olamaz");
                    break;
                }
                Console.Write("Teknisyen adı soyadını giriniz: ");
                string adSoyad = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(adSoyad))
                {
                    Console.WriteLine("Teknisyen adı soyadı boş olamaz");
                    break;
                }
                Console.Write("Uzmanlık alanını giriniz (1-Bilgisayar 2-Telefon 3-Tablet): ");
                string uzmanlikSecim = Console.ReadLine()?.Trim() ?? "";
                string uzmanlikAlani = "";
                if (uzmanlikSecim == "1")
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
                Console.Write("Maksimum cihaz kapasitesini giriniz: ");
                if (!int.TryParse(Console.ReadLine(), out int yeniCihazKapasite) || yeniCihazKapasite <= 0)
                {
                    Console.WriteLine("Geçersiz kapasite girişi!");
                    continue;
                }
                Teknisyen teknisyen = new Teknisyen(teknisyenNo, adSoyad, uzmanlikAlani, yeniCihazKapasite);
                if (TeknisyenKaydet(teknisyen))
                {
                    Console.WriteLine("Teknisyen başarılı bir şekilde kaydedildi.");
                }

            }
            break;
        case "3":
            {
                Console.Write("Müşteri numarasını giriniz: ");
                string musteriNo = Console.ReadLine()?.Trim() ?? "";
                if (String.IsNullOrWhiteSpace(musteriNo))
                {
                    Console.WriteLine("Geçersiz müşteri numarası");
                    break;
                }
                if (!MusteriKontrol(musteriNo))
                {
                    Console.WriteLine("Müşteri sistemde kayıtlı değil");
                    break;
                }
                Console.Write("Cihaz türünü giriniz (1-Bilgisayar 2-Telefon 3-Tablet): ");
                string tur = Console.ReadLine()?.Trim() ?? "";
                Cihaz cihaz;
                if (tur == "1")
                {
                    cihaz = new Bilgisayar();
                }
                else if (tur == "2")
                {
                    cihaz = new Telefon();
                }
                else if (tur == "3")
                {
                    cihaz = new Tablet();
                }
                else { Console.WriteLine("Geçersiz seçim"); break; }
                Console.Write("Marka giriniz: ");
                string marka = Console.ReadLine()?.Trim() ?? "";
                if (String.IsNullOrWhiteSpace(marka))
                {
                    Console.WriteLine("Marka boş olamaz");
                    break;
                }
                Console.Write("Model giriniz: ");
                string model = Console.ReadLine()?.Trim() ?? "";
                if (String.IsNullOrWhiteSpace(model))
                {
                    Console.WriteLine("Model boş olamaz");
                    break;
                }
                Console.Write("Seri numarası giriniz: ");
                string seriNo = Console.ReadLine()?.Trim() ?? "";
                if (String.IsNullOrWhiteSpace(seriNo))
                {
                    Console.WriteLine("Seri numarası boş olamaz");
                    break;
                }
                Console.Write("Arıza açıklamasını giriniz: ");
                string aciklama = Console.ReadLine()?.Trim() ?? "";
                if (String.IsNullOrWhiteSpace(aciklama))
                {
                    Console.WriteLine("Açıklama boş olamaz");
                    break;
                }
                Console.Write("Arıza seviyesini giriniz (1-5): ");
                if (!int.TryParse(Console.ReadLine(), out int arizaSeviye) || arizaSeviye < 1 || arizaSeviye > 5)
                {
                    Console.WriteLine("Geçersiz seviye girişi");
                    continue;
                }
                cihaz.SeriNumarasi = seriNo;
                cihaz.MusteriNumarasi = musteriNo;
                cihaz.Marka = marka;
                cihaz.Model = model;
                cihaz.ArizaAciklamasi = aciklama;
                cihaz.ArizaSeviyesi = arizaSeviye;

                string arizaSecim;
                if (cihaz is Bilgisayar bilgisayar)
                {
                    Console.Write("Anakart arızalı mı? (E/H) ");
                    arizaSecim = Console.ReadLine()?.Trim() ?? "";
                    if (arizaSecim.ToUpper() == "E")
                        bilgisayar.AnakartArizaliMi = true;
                    else if (arizaSecim.ToUpper() == "H")
                        bilgisayar.AnakartArizaliMi = false;
                    else
                    {
                        Console.WriteLine("Geçersiz seçim");
                        continue;
                    }

                    Console.Write("Depolama birimi arızalı mı? (E/H) ");
                    arizaSecim = Console.ReadLine()?.Trim() ?? "";
                    if (arizaSecim.ToUpper() == "E")
                        bilgisayar.DepolamaBirimiArizaliMi = true;
                    else if (arizaSecim.ToUpper() == "H")
                        bilgisayar.DepolamaBirimiArizaliMi = false;
                    else
                    {
                        Console.WriteLine("Geçersiz seçim");
                        continue;
                    }
                }
                else if (cihaz is Telefon telefon)
                {
                    Console.Write("Ekran hasarlı mı? (E/H) ");
                    arizaSecim = Console.ReadLine()?.Trim() ?? "";
                    if (arizaSecim.ToUpper() == "E")
                        telefon.EkranHasarliMi = true;
                    else if (arizaSecim.ToUpper() == "H")
                        telefon.EkranHasarliMi = false;
                    else
                    {
                        Console.WriteLine("Geçersiz seçim");
                        continue;
                    }

                    Console.Write("Batarya hasarlı mı? (E/H) ");
                    arizaSecim = Console.ReadLine()?.Trim() ?? "";
                    if (arizaSecim.ToUpper() == "E")
                        telefon.BataryaHasarliMi = true;
                    else if (arizaSecim.ToUpper() == "H")
                        telefon.BataryaHasarliMi = false;
                    else
                    {
                        Console.WriteLine("Geçersiz seçim");
                        continue;
                    }
                }
                else if (cihaz is Tablet tablet)
                {
                    Console.Write("Dokunmatik arızalı mı? (E/H) ");
                    arizaSecim = Console.ReadLine()?.Trim() ?? "";
                    if (arizaSecim.ToUpper() == "E")
                        tablet.DokunmatikArizaliMi = true;
                    else if (arizaSecim.ToUpper() == "H")
                        tablet.DokunmatikArizaliMi = false;
                    else
                    {
                        Console.WriteLine("Geçersiz seçim");
                        continue;
                    }

                    Console.Write("Şarj soketi arızalı mı? (E/H) ");
                    arizaSecim = Console.ReadLine()?.Trim() ?? "";
                    if (arizaSecim.ToUpper() == "E")
                        tablet.SarjSoketiArizaliMi = true;
                    else if (arizaSecim.ToUpper() == "H")
                        tablet.SarjSoketiArizaliMi = false;
                    else
                    {
                        Console.WriteLine("Geçersiz seçim");
                        continue;
                    }
                }

                Console.Write("Parça maliyetini giriniz: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal maliyet) || maliyet < 0)
                {
                    Console.WriteLine("Geçersiz maliyet girişi");
                    continue;
                }
                cihaz.ParcaMaliyeti = maliyet;

                Console.Write("Garanti kapsamında mı? (E/H) ");
                string garanti = Console.ReadLine()?.Trim() ?? "";
                //string garanti=Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";
                //cihaz.GarantiKapsamindaMi=garanti=="E";
                if (garanti.ToUpper() == "E")
                    cihaz.GarantiKapsamindaMi = true;
                else if (garanti.ToUpper() == "H")
                    cihaz.GarantiKapsamindaMi = false;
                else
                {
                    Console.WriteLine("Geçersiz giriş");
                    continue;
                }
                if (CihazKaydet(cihaz))
                {
                    Console.WriteLine("Cihaz başarıyla kaydedildi");
                }
            }
            break;
        case "4":
            {
                if (cihazKuyruk.Count == 0)
                {
                    Console.WriteLine("İncelenecek cihaz yok");
                    continue;
                }
                foreach (var item in cihazKuyruk)
                {
                    item.CihazBilgisiGoster();
                }
            }
            break;
        case "5":
            {
                if (cihazKuyruk.Count == 0)
                {
                    Console.WriteLine("İncelenecek cihaz bulunmamaktadır");
                    break;
                }
                Cihaz siradakiCihaz = cihazKuyruk.Peek();
                if (siradakiCihaz.OnarilabilirMi())
                {
                    if (siradakiCihaz.DurumGuncelle(CihazDurumu.Incelendi))
                        cihazKuyruk.Dequeue();
                    Console.WriteLine($"{siradakiCihaz.SeriNumarasi} seri numaralı cihaz incelendi");
                }
                else
                {
                    if (siradakiCihaz.DurumGuncelle(CihazDurumu.Onarilamadi))
                        cihazKuyruk.Dequeue();
                    Console.WriteLine($"{siradakiCihaz.SeriNumarasi} seri numaralı cihaz onarılamadı");
                }
            }
            break;
        case "6":
            {
                Console.Write("Cihazın servis takip numarasını giriniz: ");
                string servisNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(servisNo))
                {
                    Console.WriteLine("Servis numarası boş olamaz");
                    break;
                }
                Console.Write("Teknisyen numarasını giriniz: ");
                string teknisyenNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(teknisyenNo))
                {
                    Console.WriteLine("Teknisyen numarası boş olamaz");
                    break;
                }
                if (!cihazBul.TryGetValue(servisNo, out Cihaz? cihaz))
                {
                    Console.WriteLine("Cihaz sistemde kayıtlı değil");
                    break;
                }
                if (!teknisyenBul.TryGetValue(teknisyenNo, out Teknisyen? teknisyen))
                {
                    Console.WriteLine("Teknisyen sistemde kayıtlı değil");
                    break;
                }
                if (!teknisyen.KapasiteVarMi())
                {
                    Console.WriteLine("Teknisyenin kapasitesi dolu");
                    break;
                }

                if (!string.IsNullOrWhiteSpace(cihaz.TeknisyenNumarasi))
                {
                    Console.WriteLine("Cihaza teknisyen ataması daha önce yapılmıştır");
                    break;
                }
                if (cihaz.Durum != CihazDurumu.Incelendi)
                {
                    Console.WriteLine("İncelenmeyen cihazlara atama yapılamaz");
                    break;
                }
                if (cihaz is Bilgisayar bilgisayar)
                {
                    if (!teknisyen.UzmanlikAlani.Equals("Bilgisayar", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Teknisyenin uzmanlık alanı cihaz türüne uygun değil");
                        break;
                    }
                }
                if (cihaz is Telefon telefon)
                {
                    if (!teknisyen.UzmanlikAlani.Equals("Telefon", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Teknisyenin uzmanlık alanı cihaz türüne uygun değil");
                        break;
                    }
                }
                if (cihaz is Tablet tablet)
                {
                    if (!teknisyen.UzmanlikAlani.Equals("Tablet", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Teknisyenin uzmanlık alanı cihaz türüne uygun değil");
                        break;
                    }
                }
                if (cihaz.DurumGuncelle(CihazDurumu.Onarimda))
                {
                    if (!teknisyen.CihazAta(cihaz))
                    {
                        Console.WriteLine("Cihaz atama gerçekleştirilemedi");
                        break;
                    }
                    cihazYigin.Push(cihaz);
                }
            }
            break;
        case "7":
            {
                if (cihazYigin.Count == 0)
                {
                    Console.WriteLine("Cihaz bulunmamaktadır");
                    break;
                }
                Cihaz sonCihaz = cihazYigin.Peek();
                if (string.IsNullOrWhiteSpace(sonCihaz.TeknisyenNumarasi) || !teknisyenBul.TryGetValue(sonCihaz.TeknisyenNumarasi, out Teknisyen? teknisyen))
                {
                    Console.WriteLine("Cihazın bağlı olduğu bir teknisyen bulunmamaktadır");
                    break;
                }
                if (!teknisyen.AktifCihazlar.Contains(sonCihaz))
                {
                    Console.WriteLine("Cihaz teknisyenin aktif cihaz listesinde yer almamakta");
                    break;
                }
                if (sonCihaz.Durum != CihazDurumu.Onarimda)
                {
                    Console.WriteLine("Bu cihazın ataması geri alınamaz");
                    break;
                }
                //todo: cihazı başka teknisyene ata kontrolü yapılacak!!!!
                if (!sonCihaz.DurumGuncelle(CihazDurumu.Incelendi))
                {
                    Console.WriteLine("Cihaz durumu güncellenemedi");
                    break;
                }
                if (cihazYigin.TryPop(out Cihaz? chz))
                {
                    chz.TeknisyenNumarasi = null;
                    teknisyen.AktifCihazlar.Remove(chz);
                    break;
                }
            }
            break;
        case "8":
            {
                Console.Write("Servis takip numarasını giriniz: ");
                string servisNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(servisNo))
                {
                    Console.WriteLine("Servis numarası boş olamaz");
                    break;
                }
                if (!cihazBul.TryGetValue(servisNo, out Cihaz? cihaz))
                {
                    Console.WriteLine("Cihaz kayıtlı değil");
                    break;
                }
                if (cihaz.Durum != CihazDurumu.Onarimda)
                {
                    Console.WriteLine("Cihaz onarimda değil");
                    break;
                }
                Teknisyen? teknisyen = null;
                if (string.IsNullOrWhiteSpace(cihaz.TeknisyenNumarasi))
                {
                    Console.WriteLine("Teknisyen numarası boş olamaz");
                    break;
                }
                if (!teknisyenBul.TryGetValue(cihaz.TeknisyenNumarasi, out teknisyen))
                {
                    Console.WriteLine("Teknisyen kayıtlı değil");
                    break;
                }
                if (!teknisyen.AktifCihazlar.Contains(cihaz))
                {
                    Console.WriteLine("Cihaz teknisyen listesinde kayıtlı değil");
                    break;
                }
                if (cihaz.OnarilabilirMi())
                {
                    if (teknisyen.CihazCikar(cihaz))
                    {
                        if (cihaz.DurumGuncelle(CihazDurumu.Onarildi))
                        {
                            cihaz.OnarimSonucu = CihazDurumu.Onarildi;
                            cihaz.KesinlesenUcret=cihaz.OnarimUcretiHesapla();
                            teknisyen.TamamlananOnarimSayisi++;
                            Console.WriteLine("Cihaz başarılıyla onarıldı");
                        }
                        else
                        {
                            teknisyen.CihazAta(cihaz);
                            Console.WriteLine("Durum güncellenemedi.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Cihaz teknisyen listesinden çıkarılamadı");
                    }
                }
                else
                {
                    if (teknisyen.CihazCikar(cihaz))
                    {
                        if (cihaz.DurumGuncelle(CihazDurumu.Onarilamadi))
                        {
                            cihaz.OnarimSonucu = CihazDurumu.Onarilamadi;
                            cihaz.KesinlesenUcret = 0m;
                            Console.WriteLine("Cihaz onarılamadı");
                        }
                        else
                        {
                            teknisyen.CihazAta(cihaz);
                            Console.WriteLine("Durum güncellenemedi");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Cihaz teknisyen listesinden çıkarılamadı");
                    }
                }
            }
            break;
        //case "9":
        case "10":
            {
                Console.Write("Servis numarasını giriniz: ");
                string servisNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(servisNo))
                {
                    Console.WriteLine("Servis numarası boş olamaz");
                    break;
                }
                if (!cihazBul.TryGetValue(servisNo, out Cihaz? cihaz))
                {
                    Console.Write("Cihaz bulunamadı");
                    break;
                }
                if (cihaz.Durum == CihazDurumu.Onarildi || cihaz.Durum == CihazDurumu.Onarilamadi)
                {
                    bool bulunduMu = false;
                    foreach (var mst in musteriler)
                    {
                        if (mst.MusteriNumarasi.ToUpper() == cihaz?.MusteriNumarasi?.ToUpper())
                        {
                            if (cihaz.Durum == CihazDurumu.Onarildi)
                            {
                                decimal ucret = cihaz.KesinlesenUcret;

                                Console.WriteLine($"Onarım ücreti: {ucret:F2}");
                                Console.Write("Ödeme yapmak istiyor musunuz? (e/h): ");
                                string odeme=Console.ReadLine()?.Trim() ??  "";
                                if(string.IsNullOrWhiteSpace(odeme))
                                {
                                    Console.WriteLine("Ödeme seçimi boş olamaz");
                                    break;
                                }
                                if(odeme.ToUpper()=="E")
                                {
                                    Console.WriteLine("Ödeme başarıyla gerçekleşti");
                                    if(cihaz.DurumGuncelle(CihazDurumu.TeslimEdildi))
                                    { 
                                        cihaz.OdemeAlindiMi = true;
                                        Console.WriteLine("Cihaz ödemesi teslim alındı");
                                        Console.WriteLine("Cihaz müşteriye teslim edildi");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Cihaz durumu güncellenmedi");
                                    }
                                }
                                else if(odeme.ToUpper()=="H")
                                {
                                    Console.WriteLine("Ödeme yapılmadı. Cihaz teslim edilmedi");
                                }
                                else
                                {
                                    Console.WriteLine("Geçersiz seçim. Cihaz teslim edilmedi");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Cihaz onarılamadı, ücret alınmayacak");
                                cihaz.OnarimSonucu = CihazDurumu.Onarilamadi;
                                cihaz.KesinlesenUcret = 0m;
                                cihaz.OdemeAlindiMi = false;
                                if (cihaz.DurumGuncelle(CihazDurumu.TeslimEdildi))
                                {
                                    Console.WriteLine("Cihaz müşteriye teslim edildi");
                                }
                                else
                                {
                                    Console.WriteLine("Cihaz durumu güncellenmedi");
                                }
                            }
                            mst.MusteriBilgisiGoster();
                            bulunduMu = true;
                            break;
                        }
                    }
                    if (!bulunduMu)
                    {
                        Console.WriteLine("Müşteri bulunamadı");
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Cihaz durumu teslim edilmeye uygun değil");
                }
            }
            break;
        case "11":
            {
                foreach (var item in cihazlar)
                {
                    if (item.Durum == CihazDurumu.Onarilamadi)
                    {
                        item.CihazBilgisiGoster();
                    }
                }
            }
            break;
        case "12":
            {
                Console.Write("Cihaz servis numarasını giriniz: ");
                string servisNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(servisNo))
                {
                    Console.WriteLine("Servis numarası boş olamaz");
                    break;
                }
                Cihaz? cihaz = null;
                if (!cihazBul.TryGetValue(servisNo, out cihaz))
                {
                    Console.WriteLine($"{servisNo} ile kayıtlı bir cihaz bulunamadı");
                    break;
                }
                cihaz.CihazBilgisiGoster();

            }
            break;
        case "13":
            {
                Console.Write("Müşteri numarasını giriniz: ");
                string musteriNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(musteriNo))
                {
                    Console.WriteLine("Müşteri numarası boş olamaz");
                    break;
                }
                bool bulduMu = false;
                foreach (var mst in musteriler)
                {
                    if (mst.MusteriNumarasi == musteriNo)
                    {
                        mst.MusteriBilgisiGoster();
                        bulduMu = true;
                    }
                }
                if (!bulduMu)
                {
                    Console.WriteLine("Müşteri bulunamadı");
                }
            }
            break;
        case "14":
            {
                Console.Write("Teknisyen numarasını giriniz: ");
                string teknisyenNo = Console.ReadLine()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(teknisyenNo))
                {
                    Console.WriteLine("Teknisyen numarası boş olamaz");
                    break;
                }
                Teknisyen? teknisyen = null;
                if (teknisyenBul.TryGetValue(teknisyenNo, out teknisyen))
                {
                    teknisyen.TeknisyenBilgisiGoster();
                }
                else
                {
                    Console.WriteLine("Teknisyen bulunamadı");
                }
            }
            break;
        case "15":
            {
                if (cihazlar.Count == 0)
                {
                    Console.WriteLine("Kayıtlı cihaz bulunmamaktadır");
                    break;
                }
                foreach (var chz in cihazlar)
                {
                    chz.CihazBilgisiGoster();
                }
            }
            break;
        case "16":
            {
                Console.WriteLine(Rapor());
            }
            break;
        default:
            Console.WriteLine("Geçersiz seçim");
            break;
    }

}
while (secim != "0");

bool MusteriKaydet(Musteri musteri)
{
    if (musteri == null || string.IsNullOrWhiteSpace(musteri.MusteriNumarasi))
    {
        Console.WriteLine("Müşteri boş olamaz");
        return false;
    }
    if (string.IsNullOrWhiteSpace(musteri.AdSoyad))
    {
        Console.WriteLine("Müşteri adı soyadı olamaz");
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
bool MusteriKontrol(string musteriNo)
{
    if (String.IsNullOrWhiteSpace(musteriNo))
        return false;
    foreach (var item in musteriler)
    {
        if (item.MusteriNumarasi.ToUpper() == musteriNo.ToUpper())
        {
            return true;
        }
    }
    return false;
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
        if (item.TeknisyenNumarasi.ToUpper() == teknisyen.TeknisyenNumarasi.ToUpper())
        {
            Console.WriteLine("Teknisyen zaten kayıtlı");
            return false;
        }
    }

    teknisyenler.Add(teknisyen);
    teknisyenBul.Add(teknisyen.TeknisyenNumarasi, teknisyen);
    return true;

}
bool CihazKaydet(Cihaz cihaz)
{
    if (cihaz == null || String.IsNullOrWhiteSpace(cihaz.SeriNumarasi))
    {
        Console.WriteLine("Cihaz veya seri numarası boş olamaz");
        return false;
    }
    if (string.IsNullOrWhiteSpace(cihaz.MusteriNumarasi) || !MusteriKontrol(cihaz.MusteriNumarasi))
    {
        Console.WriteLine("Müşteri numarasını kontrol edin");
        return false;
    }
    if (cihaz.ArizaSeviyesi < 1 || cihaz.ArizaSeviyesi > 5)
    {
        Console.WriteLine("Arıza seviyesi 1-5 arasında olmalı");
        return false;
    }
    foreach (var item in cihazlar)
    {
        if (item.SeriNumarasi?.ToUpper() == cihaz.SeriNumarasi.ToUpper())
        {
            Console.WriteLine("Cihaz daha önce kaydedilmiş");
            return false;
        }
    }
    if (!cihaz.DurumGuncelle(CihazDurumu.IncelemeBekliyor))
    {
        Console.WriteLine("Cihaz durumu güncelleme başarısız");
        return false;
    }

    cihazlar.Add(cihaz);
    cihazBul.Add(cihaz.ServisTakipNumarasi, cihaz);
    cihazKuyruk.Enqueue(cihaz);
    foreach (var item in musteriler)
    {
        if (item.MusteriNumarasi.ToUpper() == cihaz.MusteriNumarasi?.ToUpper())
        {
            item.Cihazlar.Add(cihaz);
        }
    }
    return true;
}
(int telefonSayisi, int bilgisayarSayisi, int tabletSayisi) CihazSayisiBul()
{

    int telefonSayisi = 0;
    int bilgisayarSayisi = 0;
    int tabletSayisi = 0;

    foreach (var item in cihazlar)
    {
        if (item is Telefon telefon)
            telefonSayisi++;
        if (item is Bilgisayar bilgisayar)
            bilgisayarSayisi++;
        if (item is Tablet tablet)
            tabletSayisi++;
    }
    return (telefonSayisi, bilgisayarSayisi, tabletSayisi);
}
(int incelemeBekleyen, int incelenmis, int onarimda, int onarilmis, int onarilamayan, int teslimEdilen) DurumaGoreCihazSayisi()
{
    int incelemeBekleyen = 0;
    int incelenmis = 0;
    int onarimda = 0;
    int onarilmis = 0;
    int onarilamayan = 0;
    int teslimEdilen = 0;
    foreach (var item in cihazlar)
    {
        if (item.Durum == CihazDurumu.IncelemeBekliyor)
            incelemeBekleyen++;
        if (item.Durum == CihazDurumu.Incelendi)
            incelenmis++;
        if (item.Durum == CihazDurumu.Onarimda)
            onarimda++;
        if (item.Durum == CihazDurumu.Onarilamadi)
            onarilamayan++;
        if (item.Durum == CihazDurumu.Onarildi)
            onarilmis++;
        if (item.Durum == CihazDurumu.TeslimEdildi)
            teslimEdilen++;
    }
    return (incelemeBekleyen, incelenmis, onarimda, onarilmis, onarilamayan, teslimEdilen);
}
decimal ToplamUcret()
{
    decimal toplam = 0m;
    foreach (var item in cihazlar)
    {
        if(item.OdemeAlindiMi)
        {
            toplam+=item.KesinlesenUcret;
        }
    }
    return toplam;
}
decimal OrtalamaBasariliOnarim()
{
    decimal toplam = 0m;
    int basariliOnarim = 0;

    foreach(var item in cihazlar)
    {
        if(item.OnarimSonucu==CihazDurumu.Onarildi)
        {
            basariliOnarim++;
            toplam += item.KesinlesenUcret;
        }
    }
    if (basariliOnarim == 0)
        return 0m;
    return toplam / (decimal)basariliOnarim;

}
Musteri? EnFazlaCihaziOlanMusteri()
{
    Musteri? enFazlaCihaziOlanMusteri = null;
    int enYuksekDeger = -1;
    foreach (var item in musteriler)
    {
        if (item.Cihazlar.Count > enYuksekDeger)
        {
            enFazlaCihaziOlanMusteri = item;
            enYuksekDeger=item.Cihazlar.Count;  
        }
    }
    return enFazlaCihaziOlanMusteri;
}
Teknisyen? EnBasariliTeknisyen()
{
    Teknisyen? teknisyen = null;
    int onarimSayisi = -1;
    foreach (var item in teknisyenler)
    {
        if(item.TamamlananOnarimSayisi>onarimSayisi)
        {
            teknisyen = item;
            onarimSayisi=item.TamamlananOnarimSayisi;
        }
    }
    return teknisyen;
}
Cihaz? EnPahaliOnarim()
{
    Cihaz? cihaz = null;
    decimal ucret = 0m;
    foreach (var item in cihazlar)
    {
        if (item.OnarimSonucu == CihazDurumu.Onarildi)
        {
            if (item.KesinlesenUcret > ucret)
            {
                ucret = item.KesinlesenUcret;
                cihaz = item;
            }
        }
    }
    return cihaz;
}
string Rapor()
{
    StringBuilder sb = new StringBuilder();
    sb.AppendLine(new string('=', 40));
    sb.AppendLine("TEKNİK SERVİS RAPORU");
    sb.AppendLine(new string('=', 40));
    sb.AppendLine($"Toplam müşteri sayısı  : {musteriler.Count}");
    sb.AppendLine($"Toplam cihaz sayısı  : {cihazlar.Count}");
    sb.AppendLine($"Toplam teknisyen sayısı  : {teknisyenler.Count}");
    sb.AppendLine("");
    sb.AppendLine($"Telefon sayısı: {CihazSayisiBul().telefonSayisi}");
    sb.AppendLine($"Bilgisayar sayısı: {CihazSayisiBul().bilgisayarSayisi}");
    sb.AppendLine($"Tablet sayısı: {CihazSayisiBul().tabletSayisi}");
    sb.AppendLine("");
    sb.AppendLine($"İncelenme bekleyen cihaz : {DurumaGoreCihazSayisi().incelemeBekleyen}");
    sb.AppendLine($"İncelenmiş cihaz : {DurumaGoreCihazSayisi().incelenmis}");
    sb.AppendLine($"Onarımda olan cihaz : {DurumaGoreCihazSayisi().onarimda}");
    sb.AppendLine($"Onarılmış cihaz : {DurumaGoreCihazSayisi().onarilmis}");
    sb.AppendLine($"Onarılamayan cihaz : {DurumaGoreCihazSayisi().onarilamayan}");
    sb.AppendLine($"Teslim edilen cihaz : {DurumaGoreCihazSayisi().teslimEdilen}");
    sb.AppendLine("");
    sb.AppendLine($"Toplam tahsil edilen ücret : {ToplamUcret():F2}");
    sb.AppendLine($"Ortalama başarılı onarım : {OrtalamaBasariliOnarim():F2}");
    sb.AppendLine("");
    sb.AppendLine($"En fazla cihazı olan müşteri : {EnFazlaCihaziOlanMusteri()?.Cihazlar.Count}");
    sb.AppendLine($"En başarılı teknisyen : {EnBasariliTeknisyen()?.TeknisyenNumarasi} - {EnBasariliTeknisyen()?.AdSoyad}");
    sb.AppendLine(EnPahaliOnarim()==null ? "Başarılı onarım yok" : $"EnPahaliOnarim: {EnPahaliOnarim()?.SeriNumarasi} - {EnPahaliOnarim()?.KesinlesenUcret:F2}");
    sb.AppendLine("");
    sb.AppendLine(new string('=', 40));


    return sb.ToString();
}
