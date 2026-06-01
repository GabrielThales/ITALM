using ITALM.GestaoHardware.Domain.Policies;
using ITALM.GestaoHardware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Entities
{
    // --- MONITOR ---
    public class Monitor : Hardware
    {
        public double TamanhoPolegadas { get; private set; }

        internal Monitor(Guid id, string patrimonio, DetalhesAquisicao aquisicao,
                         ModeloHardware modelo, double polegadas)
            : base(id, patrimonio, aquisicao, modelo)
        {
            TamanhoPolegadas = polegadas;
        }

        public override bool EstaObsoleto() => new PoliticaObsolescenciaMonitor().Avaliar(this.Aquisicao);
    }
}
