using ITALM.GestaoHardware.Domain.Policies;
using ITALM.GestaoHardware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Entities
{
    // --- DESKTOP ---
    public class Desktop : Hardware
    {
        public EspecificacoesComputador Especificacoes { get; private set; }

        internal Desktop(Guid id, string patrimonio, DetalhesAquisicao aquisicao,
                         ModeloHardware modelo, EspecificacoesComputador especificacoes)
            : base(id, patrimonio, aquisicao, modelo)
        {
            Especificacoes = especificacoes ?? throw new ArgumentNullException(nameof(especificacoes));
        }

        public override bool EstaObsoleto() => new PoliticaObsolescenciaDesktop().Avaliar(this.Aquisicao);
    }
}
