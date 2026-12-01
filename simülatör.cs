using System;
using System.Collections.Generic;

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

class Program
{
    static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambası"),
            new Klima(2, "Oturma Odası Kliması"),
            new GuvenlikSistemi(3, "Giriş Kamerası")
        };

        while (true)
        {
            Console.WriteLine("\n1. Cihazları Listele");
            Console.WriteLine("2. Yeni Cihaz Ekle");
            Console.WriteLine("3. Cihaz Aç");
            Console.WriteLine("4. Cihaz Kapat");
            Console.WriteLine("5. Cihaz Ayarla");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine() ?? "";

            if (secim == "0")
            {
                break;
            }
            else if (secim == "1")
            {
                foreach (Cihaz c in cihazlar)
                {
                    c.BilgileriGoster();
                }
            }
            else if (secim == "2")
            {
                Console.Write("Kimlik: ");
                if (!int.TryParse(Console.ReadLine(), out int kimlik))
                {
                    Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                    continue;
                }

                bool varMi = false;
                foreach (Cihaz c in cihazlar)
                {
                    if (c.Kimlik == kimlik)
                    {
                        varMi = true;
                        break;
                    }
                }

                if (varMi)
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

                if (turSecim == 1)
                    cihazlar.Add(new Lamba(kimlik, ad));
                else if (turSecim == 2)
                    cihazlar.Add(new Klima(kimlik, ad));
                else
                    cihazlar.Add(new GuvenlikSistemi(kimlik, ad));

                Console.WriteLine("Cihaz eklendi.");
            }
            else if (secim == "3" || secim == "4")
            {
                Console.Write("Cihaz Kimliği: ");
                if (!int.TryParse(Console.ReadLine(), out int kimlik))
                {
                    Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                    continue;
                }

                Cihaz? bulunan = null;
                foreach (Cihaz c in cihazlar)
                {
                    if (c.Kimlik == kimlik)
                    {
                        bulunan = c;
                        break;
                    }
                }

                if (bulunan == null)
                {
                    Console.WriteLine("Hata: Bu kimliğe sahip cihaz bulunamadı!");
                }
                else
                {
                    if (secim == "3")
                    {
                        bulunan.Ac();
                        Console.WriteLine("Cihaz açıldı.");
                    }
                    else
                    {
                        bulunan.Kapat();
                        Console.WriteLine("Cihaz kapatıldı.");
                    }
                }
            }
            else if (secim == "5")
            {
                Console.Write("Cihaz Kimliği: ");
                if (!int.TryParse(Console.ReadLine(), out int kimlik))
                {
                    Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                    continue;
                }

                Cihaz? bulunan = null;
                foreach (Cihaz c in cihazlar)
                {
                    if (c.Kimlik == kimlik)
                    {
                        bulunan = c;
                        break;
                    }
                }

                if (bulunan == null)
                {
                    Console.WriteLine("Hata: Bu kimliğe sahip cihaz bulunamadı!");
                }
                else if (bulunan is IAyarlanabilir ayarlanabilirCihaz)
                {
                    if (!bulunan.AcikMi)
                    {
                        Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz! Önce cihazı açınız.");
                    }
                    else
                    {
                        ayarlanabilirCihaz.Ayarla();
                    }
                }
                else
                {
                    Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir!");
                }
            }
            else
            {
                Console.WriteLine("Geçersiz seçim!");
            }
        }
    }
}

