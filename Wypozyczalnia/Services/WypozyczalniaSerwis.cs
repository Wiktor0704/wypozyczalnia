using Wypozyczalnia.Data;
using Wypozyczalnia.Models;

namespace Wypozyczalnia.Services;

public class WypozyczalniaSerwis
{
    public SprzetRepozytorium Sprzet { get; }
    public KlientRepozytorium Klienci { get; }
    public RezerwacjaRepozytorium Rezerwacje { get; }

    public WypozyczalniaSerwis(Baza baza)
    {
        baza.Inicjalizuj();
        Sprzet = new(baza);
        Klienci = new(baza);
        Rezerwacje = new(baza);
    }

    // id == 0: nowa rezerwacja, inaczej zmiana istniejącej
    public Rezerwacja Rezerwuj(int id, Klient? klient, Sprzet? sprzet, DateTime od, DateTime doDnia)
    {
        if (klient == null || sprzet == null) throw new InvalidOperationException("Wybierz klienta i sprzęt.");
        var r = id == 0 ? new Rezerwacja() : Rezerwacje.Znajdz(id);
        if (r.Status != StatusRezerwacji.Zarezerwowana)
            throw new InvalidOperationException("Można zmieniać tylko rezerwacje niewydane.");
        od = od.Date; doDnia = doDnia.Date;
        if (od < DateTime.Today || doDnia < od) throw new InvalidOperationException("Nieprawidłowy termin.");
        if (sprzet.Stan is StanTechniczny.Uszkodzony or StanTechniczny.WSerwisie)
            throw new InvalidOperationException("Sprzęt jest niedostępny (stan techniczny).");
        if (Rezerwacje.Pobierz().Any(x => x.Id != id && x.SprzetId == sprzet.Id && x.Koliduje(od, doDnia)))
            throw new InvalidOperationException("Sprzęt jest już zarezerwowany w tym terminie.");

        r.KlientId = klient.Id; r.SprzetId = sprzet.Id; r.DataOd = od; r.DataDo = doDnia;
        r.Kaucja = sprzet.ObliczKaucje();             // polimorfizm
        r.Oplata = r.LiczbaDni * sprzet.CenaZaDzien;
        Rezerwacje.Zapisz(r);
        return r;
    }

    public Rezerwacja Wydaj(int id)
    {
        var r = Wymagaj(id, StatusRezerwacji.Zarezerwowana);
        if (DateTime.Today < r.DataOd || DateTime.Today > r.DataDo)
            throw new InvalidOperationException("Dzisiejsza data jest poza terminem rezerwacji.");
        if (Sprzet.Znajdz(r.SprzetId).Stan != StanTechniczny.Sprawny)
            throw new InvalidOperationException("Sprzęt nie jest sprawny – wykonaj przegląd.");
        if (Rezerwacje.Pobierz().Any(x => x.SprzetId == r.SprzetId && x.Status == StatusRezerwacji.Wydana))
            throw new InvalidOperationException("Sprzęt nie został jeszcze zwrócony.");
        r.Status = StatusRezerwacji.Wydana;
        Rezerwacje.Zapisz(r);
        return r;
    }

    public string Zwroc(int id, StanTechniczny stan, decimal szkody)
    {
        var r = Wymagaj(id, StatusRezerwacji.Wydana);
        var s = Sprzet.Znajdz(r.SprzetId);
        int spoznienie = Math.Max(0, (DateTime.Today - r.DataDo).Days);
        decimal kara = spoznienie * s.CenaZaDzien * 1.5m;
        r.Potracenie = kara + szkody;
        r.Status = StatusRezerwacji.Zwrocona;
        s.ZarejestrujZwrot(stan);
        Rezerwacje.Zapisz(r);
        Sprzet.Zapisz(s);
        return $"Opłata za wypożyczenie: {r.Oplata:0.00} zł\nDni spóźnienia: {spoznienie} (kara {kara:0.00} zł)\n" +
               $"Szkody: {szkody:0.00} zł\nZwrot kaucji: {Math.Max(0, r.Kaucja - r.Potracenie):0.00} zł\n" +
               $"Dopłata klienta: {Math.Max(0, r.Potracenie - r.Kaucja):0.00} zł";
    }

    public void Anuluj(int id)
    {
        var r = Wymagaj(id, StatusRezerwacji.Zarezerwowana);
        r.Status = StatusRezerwacji.Anulowana;
        Rezerwacje.Zapisz(r);
    }

    public void UsunRezerwacje(int id)
    {
        if (Rezerwacje.Znajdz(id).Status == StatusRezerwacji.Wydana)
            throw new InvalidOperationException("Nie można usunąć trwającego wypożyczenia.");
        Rezerwacje.Usun(id);
    }

    private Rezerwacja Wymagaj(int id, StatusRezerwacji status)
    {
        var r = Rezerwacje.Znajdz(id);
        return r.Status == status ? r
            : throw new InvalidOperationException($"Operacja wymaga statusu: {status}.");
    }
}