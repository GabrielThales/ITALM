using System;

namespace ITALM.GestaoHardware.Domain.ValueObjects
{
    // [DDD - Value Object]
    public class ModeloHardware
    {
        public string Fabricante { get; private set; }
        public string NomeModelo { get; private set; }

        internal ModeloHardware(string fabricante, string nomeModelo)
        {
            if (string.IsNullOrWhiteSpace(fabricante)) throw new ArgumentException("Fabricante é obrigatório.");
            if (string.IsNullOrWhiteSpace(nomeModelo)) throw new ArgumentException("Nome do modelo é obrigatório.");

            Fabricante = fabricante;
            NomeModelo = nomeModelo;
        }
    }
}