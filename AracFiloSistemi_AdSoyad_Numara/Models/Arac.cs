
namespace AracFiloSistemi.Models
{
    public class Arac
    {
        public int Id { get; set; }
        public string? Plaka { get; set; }
        public string? Marka { get; set; }
        public string? Model { get; set; }
        public int Yil { get; set; }
        public int GunlukFiyat { get; set; }
        public bool KiradaMi { get; set; }
        public string? GorselUrl { get; set; } // Araç resmi linki eklenecek
    }
}