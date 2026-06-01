using ITALM.GestaoSoftware.Domain.Entities;
using ITALM.GestaoSoftware.Domain.ExternalServices;
using ITALM.GestaoSoftware.Domain.Factories;
using ITALM.GestaoSoftware.Domain.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using Xunit;

namespace ITALM.Testes
{
    public class LicencaTestes
    {
        // [TDD - Teste Negativo / Regra de Negócio]
        // Objetivo: Garantir que a entidade protege a sua invariante de limite de assentos.
        [Fact]
        public void AlocarAssento_DeveLancarExcecao_QuandoExcederLimiteDeAssentos()
        {
            // Arrange (Preparação)
            // Criamos uma licença restrita a apenas 1 assento
            var licencaOffice = LicencaFactory.CriarLicencaAssinatura(
                "Office 365", 1, DateTime.Now, DateTime.Now.AddYears(1));

            var usuario1 = Guid.NewGuid();
            var usuario2 = Guid.NewGuid();

            // Alocamos o primeiro assento (vai funcionar)
            licencaOffice.AlocarAssento(usuario1);

            // Act & Assert (Ação e Verificação do Teste Negativo)
            var excecao = Assert.Throws<InvalidOperationException>(() =>
                licencaOffice.AlocarAssento(usuario2)
            );

            Assert.Equal("Todos os assentos desta licença já estão em uso.", excecao.Message);
        }

        // [TDD - Teste Negativo / Proteção de Estado]
        [Fact]
        public void AlocarAssento_DeveLancarExcecao_QuandoUsuarioJaEstiverAlocado()
        {
            // Arrange
            var licencaOffice = LicencaFactory.CriarLicencaAssinatura(
                "Office 365", 10, DateTime.Now, DateTime.Now.AddYears(1));

            var usuario = Guid.NewGuid();
            licencaOffice.AlocarAssento(usuario);

            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() =>
                licencaOffice.AlocarAssento(usuario)
            );

            Assert.Equal("Este usuário já possui um assento nesta licença.", excecao.Message);
        }

        // [TDD - Uso de Mocks / Isolamento]
        // Objetivo: Testar o Serviço de Domínio simulando o comportamento do sistema de RH externo.
        [Fact]
        public void ServicoAlocacao_DeveAlocarComSucesso_QuandoUsuarioExistirNoRH()
        {
            // Arrange
            var licenca = LicencaFactory.CriarLicencaPerpetua(
                "Windows 11", "XYZ-123", 5, DateTime.Now);

            var usuarioId = Guid.NewGuid();
            var usuarioFalso = new UsuarioParaLicenca(usuarioId, "João", "joao@empresa.com");

            // Criando o MOCK da Camada Anti-Corrupção (ACL)
            var mockRhAcl = new Mock<IIntegracaoRhParaSoftwareAcl>();

            // Configurando o Stub: Quando chamarem ObterDadosUsuario, retorne o usuário falso
            mockRhAcl.Setup(acl => acl.ObterDadosUsuario(usuarioId)).Returns(usuarioFalso);

            var servico = new ServicoAlocacaoLicenca(mockRhAcl.Object);

            // Act
            servico.AlocarLicencaParaUsuario(licenca, usuarioId);

            // Assert
            Assert.Contains(usuarioId, licenca.UsuariosAlocados);
            Assert.Single(licenca.UsuariosAlocados); // Garante que tem exatamente 1 na lista

            // Verifica se o Mock realmente foi chamado exatamente 1 vez
            mockRhAcl.Verify(acl => acl.ObterDadosUsuario(usuarioId), Times.Once);
        }
    }
}
