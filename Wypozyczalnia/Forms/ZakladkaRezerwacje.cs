using Wypozyczalnia.Models;
using Wypozyczalnia.Services;

namespace Wypozyczalnia.Forms;

public class ZakladkaRezerwacje : ZakladkaBazowa
{
    private readonly ComboBox _klient, _sprzet, _stan;
    private readonly DateTimePicker _od, _do;
    private readonly NumericUpDown _szkody;

    public ZakladkaRezerwacje(WypozyczalniaSerwis s) : base(s)
    {
        _klient = Pole("Klient", Lista());
        _sprzet = Pole("Sprzęt", Lista());
        _od = Pole("Od", new DateTimePicker { Format = DateTimePickerFormat.Short });
        _do = Pole("Do", new DateTimePicker { Format = DateTimePickerFormat.Short });
        Przycisk("Rezerwuj", () => Rezerwuj(0));
        Przycisk("Zmień", () => Rezerwuj(Serwis.Rezerwacje.Znajdz(WybraneId).Id));
        Przycisk("Wydaj (pobierz kaucję)", () =>
            MessageBox.Show($"Pobierz kaucję: {Serwis.Wydaj(WybraneId).Kaucja:0.00} zł"));
        _stan = Pole("Stan po zwrocie", Lista(StanTechniczny.Sprawny, StanTechniczny.WymagaPrzegladu, StanTechniczny.Uszkodzony));
        _szkody = Pole("Koszt szkód (zł)", Kwota());
        Przycisk("Przyjmij zwrot", () =>
            MessageBox.Show(Serwis.Zwroc(WybraneId, (StanTechniczny)_stan.SelectedItem!, _szkody.Value), "Rozliczenie"));
        Przycisk("Anuluj", () => Serwis.Anuluj(WybraneId));
        Przycisk("Usuń", () => { Serwis.Rezerwacje.Znajdz(WybraneId); if (Potwierdz()) Serwis.UsunRezerwacje(WybraneId); });
    }

    private void Rezerwuj(int id) =>
        Serwis.Rezerwuj(id, _klient.SelectedItem as Klient, _sprzet.SelectedItem as Sprzet, _od.Value, _do.Value);

    protected override object PobierzWiersze()
    {
        var klienci = Serwis.Klienci.Pobierz();
        var sprzet = Serwis.Sprzet.Pobierz();
        Zaladuj(_klient, klienci);
        Zaladuj(_sprzet, sprzet);
        return Serwis.Rezerwacje.Pobierz().Select(r => new
        {
            r.Id,
            Klient = klienci.First(k => k.Id == r.KlientId).Opis,
            Sprzet = sprzet.First(x => x.Id == r.SprzetId).Opis,
            Od = r.DataOd.ToShortDateString(),
            Do = r.DataDo.ToShortDateString(),
            Status = r.Status == StatusRezerwacji.Wydana && r.DataDo < DateTime.Today ? "PO TERMINIE" : r.Status.ToString(),
            r.Oplata,
            r.Kaucja,
            Potracenie = r.Potracenie
        }).ToList();
    }

    private static void Zaladuj(ComboBox c, IEnumerable<Encja> dane)
    {
        var wybrany = (c.SelectedItem as Encja)?.Id;
        c.Items.Clear();
        c.Items.AddRange(dane.Cast<object>().ToArray());
        Wybierz(c, wybrany ?? 0);
    }

    private static void Wybierz(ComboBox c, int id) =>
        c.SelectedItem = c.Items.Cast<Encja>().FirstOrDefault(e => e.Id == id);

    protected override void Wypelnij(int id)
    {
        var r = Serwis.Rezerwacje.Znajdz(id);
        Wybierz(_klient, r.KlientId);
        Wybierz(_sprzet, r.SprzetId);
        (_od.Value, _do.Value) = (r.DataOd, r.DataDo);
    }
}