using ITALM.GestaoHardware.Domain.Enums;
using ITALM.GestaoHardware.Domain.ValueObjects;
using ITALM.GestaoHardware.Domain.Policies;
using System;

namespace ITALM.GestaoHardware.Domain.Entities
{
    // [OO - Abstração / DDD - Aggregate Root]
    public abstract class Hardware
    {
        public Guid Id { get; protected set; }
        public string NumeroPatrimonio { get; protected set; }
        public DetalhesAquisicao Aquisicao { get; protected set; }
        public ModeloHardware Modelo { get; protected set; }
        public StatusHardware Status { get; protected set; }
        public Guid? UsuarioAlocadoId { get; protected set; }

        protected Hardware(Guid id, string numeroPatrimonio, DetalhesAquisicao aquisicao, ModeloHardware modelo)
        {
            Id = id;
            NumeroPatrimonio = numeroPatrimonio;
            Aquisicao = aquisicao;
            Modelo = modelo;
            Status = StatusHardware.Disponivel;
        }

        // [OO - Polimorfismo]
        public abstract bool EstaObsoleto();

        public void Alocar(Guid usuarioId)
        {
            if (usuarioId == Guid.Empty) throw new ArgumentException("ID de usuário inválido.");

            if (Status == StatusHardware.Obsoleto || Status == StatusHardware.Descartado)
                throw new InvalidOperationException("Ativos obsoletos ou descartados não podem ser alocados.");

            if (Status == StatusHardware.EmManutencao)
                throw new InvalidOperationException("O ativo está em manutenção.");

            if (Status == StatusHardware.EmUso)
                throw new InvalidOperationException("O ativo já está em uso.");

            UsuarioAlocadoId = usuarioId;
            Status = StatusHardware.EmUso;
        }

        public void Devolver()
        {
            if (Status != StatusHardware.EmUso)
                throw new InvalidOperationException("Apenas ativos em uso podem ser devolvidos.");

            UsuarioAlocadoId = null;
            Status = EstaObsoleto() ? StatusHardware.Obsoleto : StatusHardware.Disponivel;
        }

        public void EnviarParaManutencao()
        {
            if (Status == StatusHardware.Obsoleto || Status == StatusHardware.Descartado)
                throw new InvalidOperationException("Ativos obsoletos não justificam manutenção.");

            Status = StatusHardware.EmManutencao;
        }
    }
}