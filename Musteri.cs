public class Musteri : Kisi
{
    public string Email { get; set; }
    public string Adres { get; set; }

    // Polymorphism override
    public override string BilgiVer()
    {
        return $"[Müşteri] {AdSoyad} - Adres: {Adres}";
    }
}