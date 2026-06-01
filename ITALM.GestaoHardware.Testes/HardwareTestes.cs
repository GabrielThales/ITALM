using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using ITALM.GestaoHardware.Domain.Entities;
using ITALM.GestaoHardware.Domain.Factories;
using ITALM.GestaoHardware.Domain.ValueObjects;
using ITALM.GestaoHardware.Domain.Policies;
using ITALM.GestaoHardware.Domain.Enums;

namespace ITALM.GestaoHardware.Testes
{
    public class HardwareTestes
    {
        // [TDD - Auto-verificação e Isolamento]
        // Objetivo: Garantir que a regra de negócio de transição de estado da Entidade funcione.
        [Fact]
        public void Alocar_DeveAlterarStatusParaEmUso_QuandoAtivoEstiverDisponivel()
        {
            // Arrange (Preparação)
            var notebook = ComputadorFactory.CriarNotebookProprio(
                "PAT-001", DateTime.Now.AddMonths(-5), "Dell", "Latitude", "i5", 16, 512);

            var usuarioId = Guid.NewGuid();

            // Act (Ação)
            notebook.Alocar(usuarioId);

            // Assert (Verificação)
            Assert.Equal(StatusHardware.EmUso, notebook.Status);
            Assert.Equal(usuarioId, notebook.UsuarioAlocadoId);
        }

        // [TDD - Teste Negativo / Cobertura de Cenários Relevantes]
        // Objetivo: Validar que o sistema impede ações inválidas e protege o estado do agregado.
        [Fact]
        public void Alocar_DeveLancarExcecao_QuandoAtivoEstiverEmManutencao()
        {
            // Arrange
            var notebook = ComputadorFactory.CriarNotebookProprio(
                "PAT-002", DateTime.Now.AddYears(-1), "Lenovo", "ThinkPad", "i7", 32, 1024);

            notebook.EnviarParaManutencao(); // Mudamos o status propositalmente

            var usuarioId = Guid.NewGuid();

            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => notebook.Alocar(usuarioId));
            Assert.Equal("O ativo está em manutenção.", excecao.Message);
        }

        [Fact]
        public void Devolver_DeveLancarExcecao_QuandoAtivoNaoEstiverEmUso()
        {
            // Arrange
            var monitor = MonitorFactory.CriarMonitorProprio(
                "PAT-003", DateTime.Now, "LG", "UltraWide", 29.0);

            // O monitor acabou de ser criado, seu status é 'Disponível'.

            // Act & Assert
            var excecao = Assert.Throws<InvalidOperationException>(() => monitor.Devolver());
            Assert.Equal("Apenas ativos em uso podem ser devolvidos.", excecao.Message);
        }
    }
}
