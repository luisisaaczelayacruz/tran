namespace tran;

public sealed class Bus : Transporte
{
    private const decimal TarifaPorKilometro = 2.50m;

    public override decimal CalcularTarifa(decimal distanciaKm)
    {
        return distanciaKm * TarifaPorKilometro;
    }
}
