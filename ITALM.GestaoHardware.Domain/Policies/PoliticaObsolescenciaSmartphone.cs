using ITALM.GestaoHardware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Policies
{
    public class PoliticaObsolescenciaSmartphone : IPoliticaObsolescencia
    {
        public bool Avaliar(DetalhesAquisicao aquisicao) => aquisicao.CalcularIdadeEmAnos() >= 3;
    }
}
