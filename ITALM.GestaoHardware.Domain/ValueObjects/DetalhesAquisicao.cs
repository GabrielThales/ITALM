using System;

namespace ITALM.GestaoHardware.Domain.ValueObjects
{
    // [DDD - Value Object]
    public class DetalhesAquisicao
    {
        public DateTime DataCompraOuLocacao { get; private set; }
        public bool Alugado { get; private set; }
        public DateTime? DataDevolucao { get; private set; }

        internal DetalhesAquisicao(DateTime dataInicial, bool alugado, DateTime? dataDevolucao = null)
        {
            if (dataInicial > DateTime.Now)
                throw new ArgumentException("A data de início não pode ser no futuro.");

            if (alugado && !dataDevolucao.HasValue)
                throw new ArgumentException("Equipamentos alugados exigem uma data de devolução.");

            if (alugado && dataDevolucao.Value <= dataInicial)
                throw new ArgumentException("A data de devolução deve ser posterior à data de locação.");

            DataCompraOuLocacao = dataInicial;
            Alugado = alugado;
            DataDevolucao = dataDevolucao;
        }

        public int CalcularIdadeEmAnos()
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - DataCompraOuLocacao.Year;
            if (DataCompraOuLocacao.Date > hoje.AddYears(-idade)) idade--;
            return idade;
        }
    }
}