using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Entities
{
    // [DDD - Entidade Local / Context Boundary]
    // Objetivo: Representar o Usuário APENAS com os dados relevantes para logística e alocação física.
    public class UsuarioParaHardware
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Departamento { get; private set; }

        public UsuarioParaHardware(Guid id, string nome, string departamento)
        {
            if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(departamento)) throw new ArgumentException("Departamento é obrigatório.");

            Id = id;
            Nome = nome;
            Departamento = departamento;
        }
    }
}
