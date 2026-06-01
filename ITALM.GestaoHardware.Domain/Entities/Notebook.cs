using ITALM.GestaoHardware.Domain.Policies;
using ITALM.GestaoHardware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Entities
{
    // --- NOTEBOOK ---
    public class Notebook : Hardware
    {
        public EspecificacoesComputador Especificacoes { get; private set; }

        internal Notebook(Guid id, string patrimonio, DetalhesAquisicao aquisicao,
                          ModeloHardware modelo, EspecificacoesComputador especificacoes)
            : base(id, patrimonio, aquisicao, modelo)
        {
            Especificacoes = especificacoes ?? throw new ArgumentNullException(nameof(especificacoes));
        }

        public override bool EstaObsoleto() => new PoliticaObsolescenciaNotebook().Avaliar(this.Aquisicao);
    }
}
