namespace tran;

public sealed class Taxi : Transporte
{
    private const decimal TarifaBase = 35.00m;
    private const decimal TarifaPorKilometro = 8.75m;

    public override decimal CalcularTarifa(decimal distanciaKm)
    {
        return TarifaBase + (distanciaKm * TarifaPorKilometro);
    }
}
