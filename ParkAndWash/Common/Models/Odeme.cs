namespace ParkAndWash.Common.Models;

public class Odeme
{
    public int Kimlik { get; set; }
    public int AracKimligi { get; set; }
    public int KullaniciKimligi { get; set; }
    public decimal OtoparkUcreti { get; set; }
    public decimal YikamaUcreti { get; set; }
    public decimal Indirim { get; set; }
    public decimal ToplamUcret { get; set; }
    public DateTime Tarih { get; set; }
}
