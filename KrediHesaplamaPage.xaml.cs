
using System.Globalization;

namespace Odev2CeydaYumrutas;

public partial class KrediHesaplamaPage : ContentPage
{
    public KrediHesaplamaPage()
    {
        InitializeComponent();
    }


    private void OnHesaplaClicked(object? sender, EventArgs e)
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");

        if (string.IsNullOrWhiteSpace(KrediTutariEntry.Text))
        {
            SonucLabel.Text = "Lütfen kredi tutarını giriniz.";
            return;
        }

        if (!decimal.TryParse(KrediTutariEntry.Text,
            NumberStyles.Number, culture, out decimal tutar))
        {
            SonucLabel.Text = "Kredi tutarını sayısal giriniz.";
            return;
        }

        if (tutar <= 0)
        {
            SonucLabel.Text = "Kredi tutarı sıfırdan büyük olmalıdır.";
            return;
        }

        if (string.IsNullOrWhiteSpace(FaizOraniEntry.Text))
        {
            SonucLabel.Text = "Lütfen faiz oranını giriniz.";
            return;
        }

        string faizMetni = FaizOraniEntry.Text.Trim().Replace('.', ',');

        if (!decimal.TryParse(faizMetni,
            NumberStyles.Number, culture, out decimal faiz))
        {
            SonucLabel.Text = "Faiz oranını sayısal giriniz.";
            return;
        }

        if (faiz < 0)
        {
            SonucLabel.Text = "Faiz oranı negatif olamaz.";
            return;
        }

        if (string.IsNullOrWhiteSpace(VadeEntry.Text))
        {
            SonucLabel.Text = "Lütfen vade bilgisini giriniz.";
            return;
        }

        if (!int.TryParse(VadeEntry.Text, out int vade))
        {
            SonucLabel.Text = "Vade tam sayı olmalıdır.";
            return;
        }

        if (vade <= 0)
        {
            SonucLabel.Text = "Vade en az 1 ay olmalıdır.";
            return;
        }

        decimal aylikFaiz = faiz / 100m;
        decimal taksit;

        if (aylikFaiz == 0)
        {
            taksit = tutar / vade;
        }
        else
        {
            double r = (double)aylikFaiz;
            double n = vade;

            taksit = tutar * (decimal)(
                r * Math.Pow(1 + r, n) /
                (Math.Pow(1 + r, n) - 1));
        }

        decimal toplam = taksit * vade;
        decimal toplamFaiz = toplam - tutar;

       

        SonucLabel.Text =
            $"Aylık Taksit: {taksit:N2} TL\n" +
            $"Toplam Faiz: {toplamFaiz:N2} TL\n" +
            $"Toplam Ödeme: {toplam:N2} TL";
    }
}

