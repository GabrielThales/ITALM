using ITALM.GestaoSoftware.Domain.Enums;
using ITALM.GestaoSoftware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoSoftware.Domain.Entities
{
    public class Licenca
    {
        public Guid Id { get; private set; }
        public string NomeSoftware { get; private set; }
        public string ChaveAtivacao { get; private set; }
        public int QuantidadeAssentos { get; private set; }
        public DetalhesContrato Contrato { get; private set; }
        public StatusLicenca Status { get; private set; }

        // [OO - Encapsulamento]
        // A lista é privada. O mundo externo só pode ver a versão Somente Leitura (IReadOnlyCollection).
        // Isso impede que usem 'licenca.UsuariosAlocados.Add()' burlando as regras de negócio.
        private readonly List<Guid> _usuariosAlocados;
        public IReadOnlyCollection<Guid> UsuariosAlocados => _usuariosAlocados.AsReadOnly();

        internal Licenca(Guid id, string nomeSoftware, string chaveAtivacao, int quantidadeAssentos, DetalhesContrato contrato)
        {
            if (quantidadeAssentos <= 0) throw new ArgumentException("A licença deve ter pelo menos um assento.");

            Id = id;
            NomeSoftware = nomeSoftware;
            ChaveAtivacao = chaveAtivacao;
            QuantidadeAssentos = quantidadeAssentos;
            Contrato = contrato;
            Status = StatusLicenca.Ativa;
            _usuariosAlocados = new List<Guid>();
        }

        // [SOLID - Single Responsibility Principle]
        public void AlocarAssento(Guid usuarioId)
        {
            if (Status != StatusLicenca.Ativa)
                throw new InvalidOperationException("Não é possível alocar assentos em uma licença inativa ou expirada.");

            if (_usuariosAlocados.Count >= QuantidadeAssentos)
                throw new InvalidOperationException("Todos os assentos desta licença já estão em uso.");

            if (_usuariosAlocados.Contains(usuarioId))
                throw new InvalidOperationException("Este usuário já possui um assento nesta licença.");

            _usuariosAlocados.Add(usuarioId);
        }

        public void RevogarAssento(Guid usuarioId)
        {
            if (!_usuariosAlocados.Contains(usuarioId))
                throw new InvalidOperationException("O usuário não está alocado nesta licença.");

            _usuariosAlocados.Remove(usuarioId);
        }

        public void VerificarExpiracao()
        {
            if (Contrato.EhAssinatura && Contrato.DataExpiracao < DateTime.Now)
            {
                Status = StatusLicenca.Expirada;
            }
        }
    }
}
