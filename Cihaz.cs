using System;

namespace TeknikServisTakipSistemi
{
    public enum CihazTuru
    {
        Laptop,
        Telefon,
        Tablet,
        MasaüstüKasa,
        Kulaklık
    }

    public class Cihaz
    {
        public CihazTuru Tur { get; set; }
        public string Marka { get; set; }
        public bool GarantiVarMi { get; set; }


        public override string ToString()
        {
            string garantiMetni = GarantiVarMi ? "Garantili" : "Garantisiz";
            return $"[{Tur}] {Marka} - {garantiMetni}";
        }
    }
}