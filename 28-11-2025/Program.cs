using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

// Ozel Hata yonetimi

public class KuantumCokusuException : Exception
{
    public KuantumCokusuException(string id) : base($"DIKKAT! {id} ID'li nesnede uyari! Patlama gerceklesiyor") { }
}

// Arayuz

public interface IKritik
{
    void AcilDurumSogutmasi();
}

// Soyut Sinif

public abstract class KuantumNesnesi
{
    
    public string ID { get; set; }
    private double _stabilite;

    // Kapsulleme
    public double Stabilite
    {
        get { return _stabilite; }
        set {
            if (value > 100) { _stabilite = 100; }
            else { _stabilite = value; }

            // Stabilite 0 veya altina duserse hata firlat
            if(_stabilite <= 0)
            {
                throw new KuantumCokusuException(ID);
            }
        
        }
    }

    public int TehlikeSeviyesi { get; set; }

    public KuantumNesnesi(string id, double stabilite, int tehlike)
    {
        ID = id;
        // Baslangicta direkt field'a atiyoruz ki constructor'da patlamasin (veya kontrollu olsun)
        _stabilite = stabilite;
        TehlikeSeviyesi = tehlike; 
    }

    public abstract void AnalizEt();

    public string DurumBilgisi()
    {
        return $"ID : {ID} | Stabilite : %{Stabilite:F2} | Tehlike {TehlikeSeviyesi}";
    }
}


// Nesne Cesitleri

public class VeriPaketi : KuantumNesnesi
{
    public VeriPaketi(string id) : base(id, 100, 1)
    {
        
    }

    public override void AnalizEt()
    {
        Stabilite -= 5;
        Console.WriteLine("Veri icerigi okundu");

    }
}

public class KaranlikMadde : KuantumNesnesi, IKritik
{
    public KaranlikMadde(string id) : base(id, 100, 5) { }

    public override void AnalizEt()
    {
        Stabilite -= 15;
    }

    public void AcilDurumSogutmasi()
    {
        Stabilite += 50; // Setter 100'e zaten sabitler
        Console.WriteLine($"{ID} sogutuldu..");
    }
}

public class AntiMadde : KuantumNesnesi, IKritik
{
    public AntiMadde(string id) : base(id, 100, 10) { }

    public override void AnalizEt()
    {
        Stabilite -= 25;;
        Console.WriteLine("Evrenin dokusu titriyor. . .");
    }

    public void AcilDurumSogutmasi()
    {
        Stabilite += 50;
        Console.WriteLine($"{ID} sogutuldu.");
    }
}


// Ana Program

class Program
{
    static void Main(string[] args)
    {
        List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
        Random rnd = new Random();
        try
        {
            while (true)
            {
                Console.WriteLine("\n--- KUANTUM AMBARI KONTROL PANELİ ---");
                Console.WriteLine("1. Yeni Nesne Ekle");
                Console.WriteLine("2. Tüm Envanteri Listele");
                Console.WriteLine("3. Nesneyi Analiz Et");
                Console.WriteLine("4. Acil Durum Soğutması Yap");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    int tur = rnd.Next(1, 4);
                    string yeniId = Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
                    if (tur == 1)
                    {
                        envanter.Add(new VeriPaketi("VP-" + yeniId));
                    }
                    else if (tur == 2)
                    {
                        envanter.Add(new KaranlikMadde("KM-" + yeniId));
                    }
                    else
                    {
                        envanter.Add(new AntiMadde("AM-" + yeniId));
                        Console.WriteLine("Yeni madde ambara eklendi.");
                    }
                }
                else if (secim == "2")
                {
                    foreach (var item in envanter)
                    {
                        Console.WriteLine(item.DurumBilgisi());
                    }
                }
                else if (secim == "3")
                {
                    Console.Write("Analiz edilecek ID: ");
                    string id = Console.ReadLine();
                    var nesne = envanter.Find(x => x.ID == id);
                    if (nesne != null)
                    {
                        nesne.AnalizEt();
                    }
                    else
                    {
                        Console.WriteLine("Madde bulunumadi");
                    }
                }
                else if (secim == "4")
                {
                    Console.Write("Sogutulacak ID : ");
                    string id = Console.ReadLine();
                    var nesne = envanter.Find(x => x.ID == id);
                    if (nesne != null)
                    {
                        // Type Check kontrolu
                        if (nesne is IKritik kritikNesne)
                        {
                            kritikNesne.AcilDurumSogutmasi();
                        }
                        else
                        {
                            Console.WriteLine("HATA : Bu madde sogutulamaz!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Madde bulunamadi!");
                    }
                }
                else if (secim == "5")
                {
                    break;
                }

            }
        }

        catch (KuantumCokusuException ex)
        {
            Console.Clear();
            Console.WriteLine("\n**************************************");
            Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
            Console.WriteLine(ex.Message);
            Console.WriteLine("**************************************");
        }
    }

}