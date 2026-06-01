namespace ITALM.GestaoHardware.Domain.Policies;

using ITALM.GestaoHardware.Domain.Policies;
using ITALM.GestaoHardware.Domain.ValueObjects;

public class PoliticaObsolescenciaNotebook : IPoliticaObsolescencia
{
    public bool Avaliar(DetalhesAquisicao aquisicao) => aquisicao.CalcularIdadeEmAnos() >= 5;
}