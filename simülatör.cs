using System;
using System.Collections.Generic;
using System.IO;

enum CihazTuru
{
    Lamba = 1,
    Klima = 2,
    GuvenlikSistemi = 3
}

interface IAyarlanabilir
{
    void Ayarla();
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

interface ISenaryo
{
    string Ad { get; }
    void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BİLDİRİM]: {mesaj}");
    }
}

class DosyaKayitServisi
{
    private readonly string _dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        _dosyaYolu = dosyaYolu;
    }

    public void Kaydet(string islem)
    {
        string kayitSatiri = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {islem}";
        File.AppendAllText(_dosyaYolu, kayitSatiri + Environment.NewLine);
    }

    public void GecmisiGoster()
    {
        if (!File.Exists(_dosyaYolu))
        {
            Console.WriteLine("Henüz kayıt bulunmamaktadır.");
            return;
        }

        string[] satirlar = File.ReadAllLines(_dosyaYolu);
        if (satirlar.Length == 0)
        {
            Console.WriteLine("Henüz kayıt bulunmamaktadır.");
            return;
        }

        Console.WriteLine("\n--- İşlem Geçmişi ---");
        foreach (string satir in satirlar)
        {
            Console.WriteLine(satir);
        }
    }
}

abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public CihazTuru Tur { get; set; }
    public bool AcikMi { get; set; }

    public Cihaz(int kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"{Kimlik} - {Ad} - {Tur} - {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    private int _parlaklik = 50;

    public int Parlaklik
    {
        get => _parlaklik;
        set
        {
            if (value >= 1 && value <= 100)
            {
                _parlaklik = value;
            }
            else
            {
                Console.WriteLine("Hata: Parlaklık 1-100 arasında olmalıdır! Mevcut ayar korundu.");
            }
        }
    }

    public Lamba(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Lamba)
    {
    }

    public void Ayarla()
    {
        Console.Write($"Yeni parlaklık değeri (1-100) [Mevcut: %{Parlaklik}]: ");
        if (int.TryParse(Console.ReadLine(), out int yeniParlaklik))
        {
            int eskiDeger = Parlaklik;
            Parlaklik = yeniParlaklik;
            if (Parlaklik == yeniParlaklik && eskiDeger != yeniParlaklik)
            {
                Console.WriteLine($"Parlaklık %{Parlaklik} olarak ayarlandı.");
            }
            else if (Parlaklik == yeniParlaklik)
            {
                Console.WriteLine($"Parlaklık zaten %{Parlaklik}.");
            }
        }
        else
        {
            Console.WriteLine("Hata: Geçerli bir sayı giriniz! Mevcut ayar korundu.");
        }
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"{Kimlik} - {Ad} - {Tur} - {(AcikMi ? "Açık" : "Kapalı")} - Parlaklık: %{Parlaklik}");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    private int _hedefSicaklik = 24;

    public int HedefSicaklik
    {
        get => _hedefSicaklik;
        set
        {
            if (value >= 16 && value <= 30)
            {
                _hedefSicaklik = value;
            }
            else
            {
                Console.WriteLine("Hata: Hedef sıcaklık 16-30 °C arasında olmalıdır! Mevcut ayar korundu.");
            }
        }
    }

    public Klima(int kimlik, string ad) : base(kimlik, ad, CihazTuru.Klima)
    {
    }

    public void Ayarla()
    {
        Console.Write($"Yeni hedef sıcaklık (16-30 °C) [Mevcut: {HedefSicaklik} °C]: ");
        if (int.TryParse(Console.ReadLine(), out int yeniSicaklik))
        {
            int eskiDeger = HedefSicaklik;
            HedefSicaklik = yeniSicaklik;
            if (HedefSicaklik == yeniSicaklik && eskiDeger != yeniSicaklik)
            {
                Console.WriteLine($"Hedef sıcaklık {HedefSicaklik} °C olarak ayarlandı.");
            }
            else if (HedefSicaklik == yeniSicaklik)
            {
                Console.WriteLine($"Hedef sıcaklık zaten {HedefSicaklik} °C.");
            }
        }
        else
        {
            Console.WriteLine("Hata: Geçerli bir sayı giriniz! Mevcut ayar korundu.");
        }
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"{Kimlik} - {Ad} - {Tur} - {(AcikMi ? "Açık" : "Kapalı")} - Hedef Sıcaklık: {HedefSicaklik} °C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }
}

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Çıkış Senaryosu";

    public void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c is Lamba || c is Klima)
            {
                if (c.AcikMi)
                {
                    c.Kapat();
                }
            }
            else if (c is GuvenlikSistemi)
            {
                if (!c.AcikMi)
                {
                    c.Ac();
                }
            }
        }
        Console.WriteLine("Evden Çıkış Senaryosu uygulandı: Lambalar ve klimalar kapatıldı, güvenlik sistemi açıldı.");
        bildirimServisi.BildirimGonder("Evden Çıkış Senaryosu çalıştırıldı.");
    }
}

class GeceSenaryosu : ISenaryo
{
    public string Ad => "Gece Senaryosu";

    public void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c is Lamba)
            {
                if (c.AcikMi)
                {
                    c.Kapat();
                }
            }
            else if (c is Klima klima)
            {
                if (!klima.AcikMi)
                {
                    klima.Ac();
                }
                klima.HedefSicaklik = 21;
            }
            else if (c is GuvenlikSistemi)
            {
                if (!c.AcikMi)
                {
                    c.Ac();
                }
            }
        }
        Console.WriteLine("Gece Senaryosu uygulandı: Lambalar kapatıldı, klimalar 21 °C olarak ayarlandı ve güvenlik sistemi açıldı.");
        bildirimServisi.BildirimGonder("Gece Senaryosu çalıştırıldı.");
    }
}

class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar;
    private readonly IBildirimServisi _bildirimServisi;
    private readonly DosyaKayitServisi _dosyaKayitServisi;
    private readonly List<ISenaryo> _senaryolar;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
    {
        _bildirimServisi = bildirimServisi;
        _dosyaKayitServisi = dosyaKayitServisi;
        _cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambası"),
            new Klima(2, "Oturma Odası Kliması"),
            new GuvenlikSistemi(3, "Giriş Kamerası")
        };
        _senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };
    }

    public Cihaz? CihazBul(int kimlik)
    {
        foreach (Cihaz c in _cihazlar)
        {
            if (c.Kimlik == kimlik)
            {
                return c;
            }
        }
        return null;
    }

    public void CihazlariListele()
    {
        if (_cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
            return;
        }

        foreach (Cihaz c in _cihazlar)
        {
            c.BilgileriGoster();
        }
    }

    public void CihazEkle(Cihaz yeniCihaz)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten var!");
            return;
        }

        _cihazlar.Add(yeniCihaz);
        Console.WriteLine("Cihaz eklendi.");
        _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} ({yeniCihaz.Tur}) sisteme eklendi.");
        _dosyaKayitServisi.Kaydet($"Cihaz Eklendi: {yeniCihaz.Kimlik} - {yeniCihaz.Ad} ({yeniCihaz.Tur})");
    }

    public void CihazAc(int kimlik)
    {
        Cihaz? bulunan = CihazBul(kimlik);
        if (bulunan == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip cihaz bulunamadı!");
            return;
        }

        if (bulunan.AcikMi)
        {
            Console.WriteLine("Bilgi: Cihaz zaten açık.");
            return;
        }

        bulunan.Ac();
        Console.WriteLine("Cihaz açıldı.");
        _bildirimServisi.BildirimGonder($"{bulunan.Ad} açıldı.");
        _dosyaKayitServisi.Kaydet($"Cihaz Açıldı: {bulunan.Kimlik} - {bulunan.Ad}");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz? bulunan = CihazBul(kimlik);
        if (bulunan == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip cihaz bulunamadı!");
            return;
        }

        if (!bulunan.AcikMi)
        {
            Console.WriteLine("Bilgi: Cihaz zaten kapalı.");
            return;
        }

        bulunan.Kapat();
        Console.WriteLine("Cihaz kapatıldı.");
        _bildirimServisi.BildirimGonder($"{bulunan.Ad} kapatıldı.");
        _dosyaKayitServisi.Kaydet($"Cihaz Kapatıldı: {bulunan.Kimlik} - {bulunan.Ad}");
    }

    public void CihazAyarla(int kimlik)
    {
        Cihaz? bulunan = CihazBul(kimlik);
        if (bulunan == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip cihaz bulunamadı!");
            return;
        }

        if (bulunan is not IAyarlanabilir ayarlanabilirCihaz)
        {
            Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir!");
            return;
        }

        if (!bulunan.AcikMi)
        {
            Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz! Önce cihazı açınız.");
            return;
        }

        int oncekiDeger = bulunan is Lamba l ? l.Parlaklik : (bulunan is Klima k ? k.HedefSicaklik : 0);

        ayarlanabilirCihaz.Ayarla();

        if (bulunan is Lamba lamba && lamba.Parlaklik != oncekiDeger)
        {
            _bildirimServisi.BildirimGonder($"{lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandı.");
            _dosyaKayitServisi.Kaydet($"Cihaz Ayarlandı: {lamba.Kimlik} - {lamba.Ad} (Parlaklık: %{lamba.Parlaklik})");
        }
        else if (bulunan is Klima klima && klima.HedefSicaklik != oncekiDeger)
        {
            _bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} °C dereceye ayarlandı.");
            _dosyaKayitServisi.Kaydet($"Cihaz Ayarlandı: {klima.Kimlik} - {klima.Ad} (Sıcaklık: {klima.HedefSicaklik} °C)");
        }
    }

    public void SenaryoCalistir()
    {
        Console.WriteLine("\nMevcut Senaryolar:");
        for (int i = 0; i < _senaryolar.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_senaryolar[i].Ad}");
        }

        Console.Write("Çalıştırmak istediğiniz senaryo numarası: ");
        if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 1 || secim > _senaryolar.Count)
        {
            Console.WriteLine("Hata: Geçersiz senaryo seçimi!");
            return;
        }

        ISenaryo secilenSenaryo = _senaryolar[secim - 1];
        secilenSenaryo.Calistir(_cihazlar, _bildirimServisi);
        _dosyaKayitServisi.Kaydet($"Senaryo Çalıştırıldı: {secilenSenaryo.Ad}");
    }

    public void IslemGecmisiniGoster()
    {
        _dosyaKayitServisi.GecmisiGoster();
    }
}

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

        while (true)
        {
            Console.WriteLine("\n1. Cihazları Listele");
            Console.WriteLine("2. Yeni Cihaz Ekle");
            Console.WriteLine("3. Cihaz Aç");
            Console.WriteLine("4. Cihaz Kapat");
            Console.WriteLine("5. Cihaz Ayarla");
            Console.WriteLine("6. Senaryo Çalıştır");
            Console.WriteLine("7. İşlem Geçmişini Göster");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine() ?? "";

            if (secim == "0")
            {
                break;
            }
            else if (secim == "1")
            {
                yonetici.CihazlariListele();
            }
            else if (secim == "2")
            {
                Console.Write("Kimlik: ");
                if (!int.TryParse(Console.ReadLine(), out int kimlik))
                {
                    Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                    continue;
                }

                if (yonetici.CihazBul(kimlik) != null)
                {
                    Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten var!");
                    continue;
                }

                Console.Write("Ad: ");
                string ad = Console.ReadLine() ?? "";

                Console.Write("Tür (1: Lamba, 2: Klima, 3: GuvenlikSistemi): ");
                if (!int.TryParse(Console.ReadLine(), out int turSecim) || turSecim < 1 || turSecim > 3)
                {
                    Console.WriteLine("Hata: Geçersiz cihaz türü!");
                    continue;
                }

                Cihaz yeniCihaz = turSecim switch
                {
                    1 => new Lamba(kimlik, ad),
                    2 => new Klima(kimlik, ad),
                    _ => new GuvenlikSistemi(kimlik, ad)
                };

                yonetici.CihazEkle(yeniCihaz);
            }
            else if (secim == "3")
            {
                Console.Write("Cihaz Kimliği: ");
                if (!int.TryParse(Console.ReadLine(), out int kimlik))
                {
                    Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                    continue;
                }
                yonetici.CihazAc(kimlik);
            }
            else if (secim == "4")
            {
                Console.Write("Cihaz Kimliği: ");
                if (!int.TryParse(Console.ReadLine(), out int kimlik))
                {
                    Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                    continue;
                }
                yonetici.CihazKapat(kimlik);
            }
            else if (secim == "5")
            {
                Console.Write("Cihaz Kimliği: ");
                if (!int.TryParse(Console.ReadLine(), out int kimlik))
                {
                    Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                    continue;
                }
                yonetici.CihazAyarla(kimlik);
            }
            else if (secim == "6")
            {
                yonetici.SenaryoCalistir();
            }
            else if (secim == "7")
            {
                yonetici.IslemGecmisiniGoster();
            }
            else
            {
                Console.WriteLine("Geçersiz seçim!");
            }
        }
    }
}