public abstract class Kisi
{
    public string AdSoyad { get; set; }
    public string Telefon { get; set; }

    // Polymorphism için bir metot
    public virtual string BilgiVer()
    {
        return $"{AdSoyad} - Tel: {Telefon}";
    }
}