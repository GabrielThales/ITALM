using ITALM.GestaoHardware.Domain.Entities;
using ITALM.GestaoHardware.Domain.ExternalServices;
using ITALM.GestaoSoftware.Domain.Entities;
using ITALM.GestaoSoftware.Domain.ExternalServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.Infrastructure.AntiCorruptionLayer
{
    // Classe "suja" que simula o retorno da API real do sistema de RH (ex: SAP, TOTVS)
    public class FuncionarioTotvsDTO
    {
        public Guid CodigoIdentificador { get; set; }
        public string NomeCompleto { get; set; }
        public string Email { get; set; }
        public decimal SalarioBruto { get; set; } // O domínio de Licença e de hardware não faz ideia que isso existe
        public string Departamento { get; set; }
    }

    // A implementação da ACL traduz o mundo externo para o modelo limpo do domínio
    public class IntegracaoRhParaSoftwareAcl : IIntegracaoRhParaSoftwareAcl, IIntegracaoRhParaHardwareAcl
    {
        public UsuarioParaLicenca ObterDadosUsuario(Guid usuarioId)
        {
            // 1. Simulação da chamada HTTP para a API externa
            var dtoExterno = SimulacaoChamadaApiExterna(usuarioId);

            // 2. Tradução (Mapeamento) para a entidade rica e focada do domínio
            return new UsuarioParaLicenca(
                id: dtoExterno.CodigoIdentificador,
                nome: dtoExterno.NomeCompleto,
                emailCorporativo: dtoExterno.Email
            );
        }

        UsuarioParaHardware IIntegracaoRhParaHardwareAcl.ObterDadosUsuario(Guid usuarioId)
        {
            // 1. Simulação da chamada HTTP para a API externa
            var dtoExterno = SimulacaoChamadaApiExterna(usuarioId);

            // 2. Tradução (Mapeamento) para a entidade rica e focada do domínio
            return new UsuarioParaHardware(
                id: dtoExterno.CodigoIdentificador,
                nome: dtoExterno.NomeCompleto,
                departamento: dtoExterno.Departamento
            );
        }

        private FuncionarioTotvsDTO SimulacaoChamadaApiExterna(Guid id)
        {
            return new FuncionarioTotvsDTO
            {
                CodigoIdentificador = id,
                NomeCompleto = "João da Silva",
                Email = "joao.silva@empresa.com",
                SalarioBruto = 5000m,
                Departamento = "TI"
            };
        }
    }
}
