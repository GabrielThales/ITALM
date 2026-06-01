using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoSoftware.Domain.Entities
{
    // [DDD - Entidade Local / Context Boundary]
    // Objetivo: Representar o Usuário APENAS com os dados que importam para o contexto de Software.
    // Note que não há "Departamento" ou "Endereço", mas exige "EmailCorporativo".
    public class UsuarioParaLicenca
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string EmailCorporativo { get; private set; }

        public UsuarioParaLicenca(Guid id, string nome, string emailCorporativo)
        {
            Id = id;
            Nome = nome;
            EmailCorporativo = emailCorporativo;
        }
    }
}
