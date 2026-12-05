
namespace Odev2CeydaYumrutas;

public partial class RenkSeciciPage : ContentPage
{
    private readonly Random rastgele = new Random();

    public RenkSeciciPage()
    {
        InitializeComponent();
        RenkGuncelle();
    }

    // Slider değerleri değişince rengi günceller.
    private void OnColorSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        RenkGuncelle();
    }

    // RGB değerlerinden renk oluşturur.
    private void RenkGuncelle()
    {
        int red = (int)RedSlider.Value;
        int green = (int)GreenSlider.Value;
        int blue = (int)BlueSlider.Value;

        RedLabel.Text = red.ToString();
        GreenLabel.Text = green.ToString();
        BlueLabel.Text = blue.ToString();

        Color secilenRenk = Color.FromRgb(red, green, blue);

        // Sayfanın arka planını ve önizlemeyi değiştirir.
        BackgroundColor = secilenRenk;
        RenkOnizleme.BackgroundColor = secilenRenk;

        // Rengi HEX formatına dönüştürür.
        string renkKodu = $"#{red:X2}{green:X2}{blue:X2}";
        HexLabel.Text = renkKodu;
    }

    // Renk kodunu panoya kopyalar.
    private async void OnCopyClicked(object? sender, EventArgs e)
    {
        string renkKodu = HexLabel.Text;

        await Clipboard.SetTextAsync(renkKodu);
        await DisplayAlert("Kopyalandı", renkKodu, "OK");
    }

    // Rastgele RGB rengi oluşturur.
    private void OnRandomColorClicked(object? sender, EventArgs e)
    {
        RedSlider.Value = rastgele.Next(0, 256);
        GreenSlider.Value = rastgele.Next(0, 256);
        BlueSlider.Value = rastgele.Next(0, 256);

        RenkGuncelle();
    }
}
