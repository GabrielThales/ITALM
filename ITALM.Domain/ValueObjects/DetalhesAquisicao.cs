namespace ITALM.Domain.ValueObjects
{
    public class DetalhesAquisicao
    {
        public DateTime DataCompra { get; private set; }
        public bool Alugado { get; private set; }

        public DetalhesAquisicao(DateTime dataCompra, bool alugado = false)
        {
            if (dataCompra > DateTime.Now)
                throw new ArgumentException("A data de compra não pode ser no futuro.");

            DataCompra = dataCompra;
            Alugado = alugado;
        }

        public int CalcularIdadeEmAnos()
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - DataCompra.Year;

            if (DataCompra.Date > hoje.AddYears(-idade)) idade--;

            return idade;
        }
    }
}