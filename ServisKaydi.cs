using System;

namespace TeknikServisTakipSistemi
{
    public class ServisKaydi
    {
        public string KayitNo { get; set; }
        public string MusteriAdi { get; set; }
        public Cihaz ArizaliCihaz { get; set; }
        public string ArizaOzeti { get; set; }
        public string Durum { get; set; }
        public string GelisTarihi { get; set; }
    }
}