using Wypozyczalnia.Models;
using Wypozyczalnia.Services;

namespace Wypozyczalnia.Forms;

public class ZakladkaSprzet : ZakladkaBazowa
{
    private readonly ComboBox _typ, _stan;
    private readonly TextBox _nazwa, _parametr;
    private readonly NumericUpDown _cena, _wartosc;
    private readonly CheckBox _uwaga;

    public ZakladkaSprzet(WypozyczalniaSerwis s) : base(s)
    {
        _typ = Pole("Typ", Lista("Narty", "Rower", "Sprzęt wodny"));
        _nazwa = Pole("Nazwa", new TextBox());
        _parametr = Pole("Rozmiar / długość", new TextBox());
        _cena = Pole("Cena za dzień (zł)", Kwota());
        _wartosc = Pole("Wartość (zł)", Kwota());
        _stan = Pole("Stan techniczny", Lista(Enum.GetValues<StanTechniczny>().Cast<object>().ToArray()));
        _uwaga = Pole("Filtr", new CheckBox { Text = "Tylko niesprawne" });
        _uwaga.CheckedChanged += (_, _) => Odswiez();

        Przycisk("Dodaj", () => Zapisz(Sprzet.Utworz(_typ.Text)));
        Przycisk("Zapisz zmiany", () =>
        {
            var stary = Serwis.Sprzet.Znajdz(WybraneId);
            var nowy = Sprzet.Utworz(_typ.Text);
            nowy.Id = stary.Id;
            nowy.UstawLicznik(stary.LiczbaWypozyczen);
            Zapisz(nowy);
        });
        Przycisk("Przegląd wykonany", () =>
        {
            var x = Serwis.Sprzet.Znajdz(WybraneId);
            x.WykonajPrzeglad();
            Serwis.Sprzet.Zapisz(x);
        });
        Przycisk("Usuń", () => { Serwis.Sprzet.Znajdz(WybraneId); if (Potwierdz()) Serwis.Sprzet.Usun(WybraneId); });
    }

    private void Zapisz(Sprzet x)
    {
        x.Nazwa = _nazwa.Text;
        x.Parametr = _parametr.Text;
        x.CenaZaDzien = _cena.Value;
        x.Wartosc = _wartosc.Value;
        x.Stan = (StanTechniczny)_stan.SelectedItem!;
        Serwis.Sprzet.Zapisz(x);
    }

    protected override object PobierzWiersze() => Serwis.Sprzet.Pobierz()
        .Where(x => !_uwaga.Checked || x.Stan != StanTechniczny.Sprawny)
        .Select(x => new {
            x.Id,
            x.Typ,
            x.Nazwa,
            x.Parametr,
            Cena = x.CenaZaDzien,
            x.Wartosc,
            Kaucja = x.ObliczKaucje(),
            x.Stan,
            Wypozyczenia = x.LiczbaWypozyczen
        }).ToList();

    protected override void Wypelnij(int id)
    {
        var x = Serwis.Sprzet.Znajdz(id);
        _typ.SelectedItem = x.Typ;
        _nazwa.Text = x.Nazwa;
        _parametr.Text = x.Parametr;
        _cena.Value = x.CenaZaDzien;
        _wartosc.Value = x.Wartosc;
        _stan.SelectedItem = x.Stan;
    }
}