namespace Wypozyczalnia.Models;

public class Narty : Sprzet
{
    public override string Typ => "Narty";
    protected override decimal ProcentKaucji => 0.30m;
    protected override int LimitDoPrzegladu => 10;
}