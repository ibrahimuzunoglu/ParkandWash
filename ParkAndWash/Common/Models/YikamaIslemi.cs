namespace ParkAndWash.Common.Models;

public enum YikamaPaketi
{
    DisYikama,
    IcDisYikama,
    DetayliTemizlik
}

public enum YikamaDurumu
{
    Bekliyor,
    Yikaniyor,
    Tamamlandi
}

public class YikamaIslemi
{
    public int Kimlik { get; set; }
    public int AracKimligi { get; set; }
    public YikamaPaketi Paket { get; set; }
    public bool CilaVarMi { get; set; }
    public bool JantTemizligiVarMi { get; set; }
    public decimal Ucret { get; set; }
    public YikamaDurumu Durum { get; set; }
    public int? AlanNumarasi { get; set; }
    public DateTime TalepZamani { get; set; }
}
