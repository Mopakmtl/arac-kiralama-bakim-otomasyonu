namespace AracKiralama.Models;

public class Kiralama
{
    public int Id { get; set; }
    public int AracId { get; set; }
    public int KullaniciId { get; set; }
    public DateTime AlisTarihi { get; set; }
    public DateTime IadeTarihi { get; set; }
    public int AlisKilometre { get; set; }
    public int IadeKilometre { get; set; }
    public decimal ToplamUcret { get; set; }

    public Arac Arac { get; set; }
    public Kullanici Kullanici { get; set; }
}
