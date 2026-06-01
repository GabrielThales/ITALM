using System;

namespace ITALM.GestaoHardware.Domain.ValueObjects
{
    // [DDD - Value Object / GRASP - Alta Coesão]
    public class EspecificacoesComputador
    {
        public string Processador { get; private set; }
        public int MemoriaRamGB { get; private set; }
        public int ArmazenamentoGB { get; private set; }

        internal EspecificacoesComputador(string processador, int memoriaRamGB, int armazenamentoGB)
        {
            if (string.IsNullOrWhiteSpace(processador)) throw new ArgumentException("O processador deve ser informado.");
            if (memoriaRamGB <= 0) throw new ArgumentException("A memória RAM deve ser maior que zero.");
            if (armazenamentoGB <= 0) throw new ArgumentException("O armazenamento deve ser maior que zero.");

            Processador = processador;
            MemoriaRamGB = memoriaRamGB;
            ArmazenamentoGB = armazenamentoGB;
        }
    }
}