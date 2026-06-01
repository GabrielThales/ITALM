using ITALM.GestaoHardware.Domain.Entities;
using ITALM.GestaoHardware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Factories
{
    // [SOLID - OCP / GRASP - Creator]
    public static class ComputadorFactory
    {
        public static Notebook CriarNotebookProprio(string patrimonio, DateTime dataCompra, string fabricante, string modeloNome,
                                                    string processador, int ramGB, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataCompra, alugado: false);
            var modelo = new ModeloHardware(fabricante, modeloNome);
            var especificacoes = new EspecificacoesComputador(processador, ramGB, armazGB);

            return new Notebook(Guid.NewGuid(), patrimonio, aquisicao, modelo, especificacoes);
        }

        public static Desktop CriarDesktopProprio(string patrimonio, DateTime dataCompra, string fabricante, string modeloNome,
                                                  string processador, int ramGB, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataCompra, alugado: false);
            var modelo = new ModeloHardware(fabricante, modeloNome);
            var especificacoes = new EspecificacoesComputador(processador, ramGB, armazGB);

            return new Desktop(Guid.NewGuid(), patrimonio, aquisicao, modelo, especificacoes);
        }

        public static Notebook CriarNotebookAlugado(string patrimonio, DateTime dataCompra, string fabricante, string modeloNome,
                                            string processador, int ramGB, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataCompra, alugado: true);
            var modelo = new ModeloHardware(fabricante, modeloNome);
            var especificacoes = new EspecificacoesComputador(processador, ramGB, armazGB);

            return new Notebook(Guid.NewGuid(), patrimonio, aquisicao, modelo, especificacoes);
        }

        public static Desktop CriarDesktopAlugado(string patrimonio, DateTime dataCompra, string fabricante, string modeloNome,
                                                  string processador, int ramGB, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataCompra, alugado: true);
            var modelo = new ModeloHardware(fabricante, modeloNome);
            var especificacoes = new EspecificacoesComputador(processador, ramGB, armazGB);

            return new Desktop(Guid.NewGuid(), patrimonio, aquisicao, modelo, especificacoes);
        }
    }
}
