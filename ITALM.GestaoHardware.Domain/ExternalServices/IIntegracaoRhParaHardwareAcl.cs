using ITALM.GestaoHardware.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.ExternalServices
{
    // [DDD - Anti-Corruption Layer (ACL) / SOLID - Dependency Inversion]
    // Objetivo: Isolar o domínio de Hardware das mudanças da API de Recursos Humanos.
    public interface IIntegracaoRhParaHardwareAcl
    {
        UsuarioParaHardware ObterDadosUsuario(Guid usuarioId);
    }
}
