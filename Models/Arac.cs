namespace AracKiralama.Models;

public class Arac
{
    public int Id { get; set; }
    public string Plaka { get; set; }
    public string Marka { get; set; }
    public string Model { get; set; }
    public int Yil { get; set; }
    public decimal GunlukUcret { get; set; }
    public int Kilometre { get; set; }
    public int SonBakimKm { get; set; }
    public string Durum { get; set; }
}
