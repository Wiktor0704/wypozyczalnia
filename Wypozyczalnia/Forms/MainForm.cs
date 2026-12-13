using Wypozyczalnia.Data;
using Wypozyczalnia.Services;

namespace Wypozyczalnia.Forms;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Menedżer wypożyczalni sprzętu sportowego";
        Size = new Size(1200, 700);
        StartPosition = FormStartPosition.CenterScreen;

        var serwis = new WypozyczalniaSerwis(new Baza());
        var zakladki = new TabControl { Dock = DockStyle.Fill };
        Dodaj(zakladki, "Sprzęt", new ZakladkaSprzet(serwis));
        Dodaj(zakladki, "Klienci", new ZakladkaKlienci(serwis));
        Dodaj(zakladki, "Rezerwacje i zwroty", new ZakladkaRezerwacje(serwis));
        zakladki.SelectedIndexChanged += (_, _) => ((ZakladkaBazowa)zakladki.SelectedTab!.Controls[0]).Odswiez();
        Controls.Add(zakladki);
        Load += (_, _) => ((ZakladkaBazowa)zakladki.SelectedTab!.Controls[0]).Odswiez();
    }

    private static void Dodaj(TabControl t, string tytul, ZakladkaBazowa z)
    {
        var strona = new TabPage(tytul);
        strona.Controls.Add(z);
        t.TabPages.Add(strona);
    }
}