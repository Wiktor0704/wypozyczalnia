using Microsoft.Data.Sqlite;

namespace Wypozyczalnia.Data;

public class Baza
{
    private readonly string _polaczenie =
        $"Data Source={Path.Combine(AppContext.BaseDirectory, "wypozyczalnia.db")};Foreign Keys=True";

    public SqliteConnection Otworz()
    {
        var c = new SqliteConnection(_polaczenie);
        c.Open();
        return c;
    }

    public void Inicjalizuj()
    {
        using var c = Otworz();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Sprzet(Id INTEGER PRIMARY KEY AUTOINCREMENT, Typ TEXT NOT NULL, Nazwa TEXT NOT NULL,
  Cena REAL, Wartosc REAL, Parametr TEXT, Stan INTEGER, Licznik INTEGER);
CREATE TABLE IF NOT EXISTS Klienci(Id INTEGER PRIMARY KEY AUTOINCREMENT, Imie TEXT, Nazwisko TEXT, Telefon TEXT);
CREATE TABLE IF NOT EXISTS Rezerwacje(Id INTEGER PRIMARY KEY AUTOINCREMENT,
  KlientId INTEGER NOT NULL REFERENCES Klienci(Id), SprzetId INTEGER NOT NULL REFERENCES Sprzet(Id),
  DataOd TEXT, DataDo TEXT, Status INTEGER, Kaucja REAL, Oplata REAL, Potracenie REAL);";
        cmd.ExecuteNonQuery();
    }
}