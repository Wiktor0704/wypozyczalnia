using Microsoft.Data.Sqlite;
using Wypozyczalnia.Services;

namespace Wypozyczalnia.Forms;

public abstract class ZakladkaBazowa : UserControl
{
    protected readonly WypozyczalniaSerwis Serwis;
    protected int WybraneId;
    private readonly DataGridView _tabela = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly FlowLayoutPanel _panel = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new(8) };

    protected ZakladkaBazowa(WypozyczalniaSerwis serwis)
    {
        Serwis = serwis;
        Dock = DockStyle.Fill;
        Controls.Add(_tabela);
        Controls.Add(_panel);
        _tabela.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            WybraneId = (int)_tabela.Rows[e.RowIndex].Cells["Id"].Value;
            Wypelnij(WybraneId);
        };
    }

    public void Odswiez()
    {
        WybraneId = 0;
        _tabela.DataSource = PobierzWiersze();
        _tabela.ClearSelection();
    }

    protected abstract object PobierzWiersze();
    protected abstract void Wypelnij(int id);

    protected T Pole<T>(string etykieta, T kontrolka) where T : Control
    {
        var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true };
        p.Controls.Add(new Label { Text = etykieta, AutoSize = true });
        kontrolka.Width = 160;
        p.Controls.Add(kontrolka);
        _panel.Controls.Add(p);
        return kontrolka;
    }

    protected static ComboBox Lista(params object[] elementy)
    {
        var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        c.Items.AddRange(elementy);
        if (elementy.Length > 0) c.SelectedIndex = 0;
        return c;
    }

    protected static NumericUpDown Kwota() => new() { Maximum = 100000, DecimalPlaces = 2 };

    protected void Przycisk(string tekst, Action akcja)
    {
        var b = new Button { Text = tekst, AutoSize = true, Margin = new(4, 22, 4, 4) };
        b.Click += (_, _) =>
        {
            try { akcja(); Odswiez(); }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            { MessageBox.Show("Nie można usunąć – istnieją powiązane rezerwacje."); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Uwaga"); }
        };
        _panel.Controls.Add(b);
    }

    protected static bool Potwierdz() =>
        MessageBox.Show("Usunąć wybrany rekord?", "Potwierdzenie", MessageBoxButtons.YesNo) == DialogResult.Yes;
}