namespace ParkAndWash.Common.Models;

public enum KullaniciRolu
{
    Musteri,
    Calisan
}

public class Kullanici
{
    public int Kimlik { get; set; }
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string KullaniciAdi { get; set; } = "";
    public string Sifre { get; set; } = "";
    public KullaniciRolu Rol { get; set; }
}
