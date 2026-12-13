using System.Globalization;
using Microsoft.Data.Sqlite;
using Wypozyczalnia.Models;

namespace Wypozyczalnia.Data;

public abstract class Repozytorium<T> where T : Encja
{
    private readonly Baza _baza;
    protected Repozytorium(Baza baza) => _baza = baza;

    protected abstract string Tabela { get; }
    protected abstract Dictionary<string, object> NaPola(T e);
    protected abstract T Mapuj(SqliteDataReader r);

    protected static int Int(SqliteDataReader r, string k) => Convert.ToInt32(r[k]);
    protected static decimal Dec(SqliteDataReader r, string k) => Convert.ToDecimal(r[k], CultureInfo.InvariantCulture);
    protected static string Txt(SqliteDataReader r, string k) => Convert.ToString(r[k]) ?? "";

    public List<T> Pobierz()
    {
        using var c = _baza.Otworz();
        using var cmd = c.CreateCommand();
        cmd.CommandText = $"SELECT * FROM {Tabela} ORDER BY Id";
        using var r = cmd.ExecuteReader();
        var lista = new List<T>();
        while (r.Read())
        {
            var e = Mapuj(r);
            e.Id = Int(r, "Id");
            lista.Add(e);
        }
        return lista;
    }

    public T Znajdz(int id) => Pobierz().FirstOrDefault(e => e.Id == id)
        ?? throw new InvalidOperationException("Najpierw wybierz rekord z listy.");

    // Id == 0 -> INSERT, w przeciwnym razie UPDATE
    public void Zapisz(T e)
    {
        var pola = NaPola(e);
        using var c = _baza.Otworz();
        using var cmd = c.CreateCommand();
        cmd.CommandText = e.Id == 0
            ? $"INSERT INTO {Tabela}({string.Join(",", pola.Keys)}) VALUES({string.Join(",", pola.Keys.Select(k => "$" + k))}); SELECT last_insert_rowid();"
            : $"UPDATE {Tabela} SET {string.Join(",", pola.Keys.Select(k => $"{k}=${k}"))} WHERE Id=$Id; SELECT $Id;";
        foreach (var p in pola) cmd.Parameters.AddWithValue("$" + p.Key, p.Value);
        if (e.Id != 0) cmd.Parameters.AddWithValue("$Id", e.Id);
        e.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Usun(int id)
    {
        using var c = _baza.Otworz();
        using var cmd = c.CreateCommand();
        cmd.CommandText = $"DELETE FROM {Tabela} WHERE Id=$Id";
        cmd.Parameters.AddWithValue("$Id", id);
        cmd.ExecuteNonQuery();
    }
}