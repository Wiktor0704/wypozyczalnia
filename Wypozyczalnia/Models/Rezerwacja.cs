namespace Wypozyczalnia.Models;

public class Rezerwacja : Encja
{
    public int KlientId { get; set; }
    public int SprzetId { get; set; }
    public DateTime DataOd { get; set; }
    public DateTime DataDo { get; set; }
    public StatusRezerwacji Status { get; set; }
    public decimal Kaucja { get; set; }
    public decimal Oplata { get; set; }
    public decimal Potracenie { get; set; }

    public int LiczbaDni => (DataDo.Date - DataOd.Date).Days + 1;
    public bool Koliduje(DateTime od, DateTime doDnia) =>
        Status is StatusRezerwacji.Zarezerwowana or StatusRezerwacji.Wydana
        && od <= DataDo && doDnia >= DataOd;
    public override string Opis => $"Rezerwacja #{Id}";
}