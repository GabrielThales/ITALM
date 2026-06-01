namespace ITALM.GestaoHardware.Domain.Policies
{
    using ITALM.GestaoHardware.Domain.ValueObjects;

    // [DDD - Policy / SOLID - OCP / Strategy Pattern]
    public interface IPoliticaObsolescencia
    {
        bool Avaliar(DetalhesAquisicao aquisicao);
    }

}