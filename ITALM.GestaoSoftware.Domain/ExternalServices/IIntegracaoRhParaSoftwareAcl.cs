using ITALM.GestaoSoftware.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoSoftware.Domain.ExternalServices
{
    // [DDD - Anti-Corruption Layer (ACL) / SOLID - Dependency Inversion]
    // O domínio dita as regras: "Preciso de um usuário que tenha um E-mail Corporativo".
    public interface IIntegracaoRhParaSoftwareAcl
    {
        UsuarioParaLicenca ObterDadosUsuario(Guid usuarioId);
    }
}
