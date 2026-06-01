using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoSoftware.Domain.ValueObjects
{
    public class DetalhesContrato
    {
        public DateTime DataInicio { get; private set; }
        public DateTime? DataExpiracao { get; private set; }
        public bool EhAssinatura => DataExpiracao.HasValue;

        internal DetalhesContrato(DateTime dataInicio, DateTime? dataExpiracao = null)
        {
            if (dataExpiracao.HasValue && dataExpiracao.Value <= dataInicio)
                throw new ArgumentException("A data de expiração deve ser posterior à data de início.");

            DataInicio = dataInicio;
            DataExpiracao = dataExpiracao;
        }
    }
}
