namespace Odev2CeydaYumrutas;

public partial class VkiHesaplamaPage : ContentPage
{
    public VkiHesaplamaPage()
    {
        InitializeComponent();
        VkiHesapla();
    }

    private void OnSliderValueChanged(object? sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    private void VkiHesapla()
    {
        double kilo = KiloSlider.Value;
        double boy = BoySlider.Value / 100;

        double vki = kilo / (boy * boy);

        KiloLabel.Text = $"{kilo:F0} kg";
        BoyLabel.Text = $"{BoySlider.Value:F0} cm";
        VkiSonucLabel.Text = vki.ToString("F2");
        if (vki < 16)
            VkiDurumLabel.Text = "İleri Düzeyde Zayıf";
        else if (vki < 17)
            VkiDurumLabel.Text = "Orta Düzeyde Zayıf";
        else if (vki < 18.5)
            VkiDurumLabel.Text = "Hafif Düzeyde Zayıf";
        else if (vki < 25)
            VkiDurumLabel.Text = "Normal Kilolu";
        else if (vki < 30)
            VkiDurumLabel.Text = "Hafif Şişman / Fazla Kilolu";
        else if (vki < 35)
            VkiDurumLabel.Text = "1. Derecede Obez";
        else if (vki < 40)
            VkiDurumLabel.Text = "2. Derecede Obez";
        else
            VkiDurumLabel.Text = "3. Derecede Obez / Morbid Obez";
    }
}