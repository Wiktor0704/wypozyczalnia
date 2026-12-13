namespace Wypozyczalnia.Models;

public class Rower : Sprzet
{
    public override string Typ => "Rower";
    protected override decimal ProcentKaucji => 0.25m;
    protected override int LimitDoPrzegladu => 15;
}