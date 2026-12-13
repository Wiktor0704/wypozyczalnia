using Wypozyczalnia.Models;
using Wypozyczalnia.Services;

namespace Wypozyczalnia.Forms;

public class ZakladkaKlienci : ZakladkaBazowa
{
    private readonly TextBox _imie, _nazwisko, _telefon;

    public ZakladkaKlienci(WypozyczalniaSerwis s) : base(s)
    {
        _imie = Pole("Imię", new TextBox());
        _nazwisko = Pole("Nazwisko", new TextBox());
        _telefon = Pole("Telefon", new TextBox());
        Przycisk("Dodaj", () => Zapisz(0));
        Przycisk("Zapisz zmiany", () => Zapisz(Serwis.Klienci.Znajdz(WybraneId).Id));
        Przycisk("Usuń", () => { Serwis.Klienci.Znajdz(WybraneId); if (Potwierdz()) Serwis.Klienci.Usun(WybraneId); });
    }

    private void Zapisz(int id) => Serwis.Klienci.Zapisz(new Klient
    { Id = id, Imie = _imie.Text, Nazwisko = _nazwisko.Text, Telefon = _telefon.Text });

    protected override object PobierzWiersze() => Serwis.Klienci.Pobierz()
        .Select(k => new { k.Id, k.Imie, k.Nazwisko, k.Telefon }).ToList();

    protected override void Wypelnij(int id)
    {
        var k = Serwis.Klienci.Znajdz(id);
        (_imie.Text, _nazwisko.Text, _telefon.Text) = (k.Imie, k.Nazwisko, k.Telefon);
    }
}