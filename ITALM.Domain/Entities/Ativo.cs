namespace ITALM.Domain.Entities
{
    using ITALM.Domain.Enums;
    using ITALM.Domain.ValueObjects;
    using System;

    public abstract class Ativo
    {
        public Guid Id { get; protected set; }
        public string NumeroPatrimonio { get; protected set; }
        public DetalhesAquisicao Aquisicao { get; protected set; }
        public StatusAtivo Status { get; protected set; }

        // [DDD - Limite de Agregação / GRASP - Baixo Acoplamento]
        // Justificativa: Referenciamos o Usuário apenas por sua Identidade (ID) 
        // em vez de carregar o objeto inteiro. Isso diminui o acoplamento,
        // respeita o limite transacional do agregado e evita carregamento de dados desnecessários.
        public Guid? UsuarioAlocadoId { get; protected set; }

        protected Ativo(Guid id, string numeroPatrimonio, DetalhesAquisicao aquisicao)
        {
            Id = id;
            NumeroPatrimonio = numeroPatrimonio ?? throw new ArgumentNullException(nameof(numeroPatrimonio));
            Aquisicao = aquisicao;
            Status = StatusAtivo.Disponivel;
        }

        public abstract bool EstaObsoleto();

        public void Alocar(Guid usuarioId)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("Um ID de usuário válido deve ser fornecido.");

            if (Status == StatusAtivo.Obsoleto || Status == StatusAtivo.Descartado)
                throw new InvalidOperationException("Ativos obsoletos ou descartados não podem ser alocados.");

            if (Status == StatusAtivo.EmManutencao)
                throw new InvalidOperationException("O ativo está em manutenção e não pode ser alocado.");

            if (Status == StatusAtivo.EmUso)
                throw new InvalidOperationException("O ativo já está em uso.");

            UsuarioAlocadoId = usuarioId;
            Status = StatusAtivo.EmUso;
        }

        public void Devolver()
        {
            if (Status != StatusAtivo.EmUso)
                throw new InvalidOperationException("Apenas ativos em uso podem ser devolvidos.");

            UsuarioAlocadoId = null;
            Status = EstaObsoleto() ? StatusAtivo.Obsoleto : StatusAtivo.Disponivel;
        }
    }
}