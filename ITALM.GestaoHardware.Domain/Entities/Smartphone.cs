using ITALM.GestaoHardware.Domain.Policies;
using ITALM.GestaoHardware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Entities
{
    // --- SMARTPHONE ---
    public class Smartphone : Hardware
    {
        public int ArmazenamentoGB { get; private set; }

        internal Smartphone(Guid id, string patrimonio, DetalhesAquisicao aquisicao, ModeloHardware modelo, int armazenamentoGB)
            : base(id, patrimonio, aquisicao, modelo) { ArmazenamentoGB = armazenamentoGB; }

        public override bool EstaObsoleto() => new PoliticaObsolescenciaSmartphone().Avaliar(this.Aquisicao);
    }
}
