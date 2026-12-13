namespace Wypozyczalnia.Models;

public class SprzetWodny : Sprzet
{
    public override string Typ => "Sprzęt wodny";
    protected override decimal ProcentKaucji => 0.40m;
    protected override int LimitDoPrzegladu => 8;
    // sprzęt wodny: kaucja minimum 200 zł
    public override decimal ObliczKaucje() => Math.Max(200m, base.ObliczKaucje());
}