using System;

namespace ITALM.Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Departamento { get; private set; }

        public Usuario(Guid id, string nome, string departamento)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório.");

            Id = id;
            Nome = nome;
            Departamento = departamento;
        }
    }
}