using ITALM.GestaoSoftware.Domain.Entities;
using ITALM.GestaoSoftware.Domain.ExternalServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoSoftware.Domain.Services
{
    // [DDD - Domain Service]
    public class ServicoAlocacaoLicenca
    {
        private readonly IIntegracaoRhParaSoftwareAcl _rhAcl;

        public ServicoAlocacaoLicenca(IIntegracaoRhParaSoftwareAcl rhAcl)
        {
            _rhAcl = rhAcl;
        }

        public void AlocarLicencaParaUsuario(Licenca licenca, Guid usuarioId)
        {
            // Orquestração: Busca o usuário no RH através da ACL
            var usuario = _rhAcl.ObterDadosUsuario(usuarioId);

            if (usuario == null)
                throw new InvalidOperationException("Usuário não encontrado no sistema de RH.");

            // Se o usuário existe, tenta alocar o assento na licença
            licenca.AlocarAssento(usuario.Id);
        }
    }
}
