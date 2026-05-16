public class Personel : Kisi
{
    public string KullaniciAdi { get; set; }

    private string _sifre;

    public string Sifre
    {
        get { return _sifre; }
        set
        {
            // Kapsülleme (Encapsulation)
            if (string.IsNullOrWhiteSpace(value) || value.Length < 6)
            {
                throw new Exception("Personel şifresi en az 6 karakter uzunluğunda olmalıdır!");
            }
            _sifre = value;
        }
    }
    public string UzmanlikAlani { get; set; }

    // Polymorphism override
    public override string BilgiVer()
    {
        return $"[Personel] {AdSoyad} - Uzmanlık: {UzmanlikAlani}";
    }
}