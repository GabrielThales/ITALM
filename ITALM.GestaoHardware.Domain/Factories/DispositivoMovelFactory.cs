using ITALM.GestaoHardware.Domain.Entities;
using ITALM.GestaoHardware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoHardware.Domain.Factories
{
    public static class DispositivoMovelFactory
    {
        public static Smartphone CriarSmartphoneAlugado(string identificacao, DateTime dataLocacao, DateTime dataDevolucao,
                                                        string fabricante, string modeloNome, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataLocacao, alugado: true, dataDevolucao);
            var modelo = new ModeloHardware(fabricante, modeloNome);

            return new Smartphone(Guid.NewGuid(), identificacao, aquisicao, modelo, armazGB);
        }

        public static Smartphone CriarSmartphoneProprio(string identificacao, DateTime dataLocacao, DateTime dataDevolucao,
                                                string fabricante, string modeloNome, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataLocacao, alugado: false, dataDevolucao);
            var modelo = new ModeloHardware(fabricante, modeloNome);

            return new Smartphone(Guid.NewGuid(), identificacao, aquisicao, modelo, armazGB);
        }

        public static Tablet CriarTabletAlugado(string identificacao, DateTime dataLocacao, DateTime dataDevolucao,
                                                string fabricante, string modeloNome, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataLocacao, alugado: true, dataDevolucao);
            var modelo = new ModeloHardware(fabricante, modeloNome);

            return new Tablet(Guid.NewGuid(), identificacao, aquisicao, modelo, armazGB);
        }

        public static Tablet CriarTabletProprio(string identificacao, DateTime dataLocacao, DateTime dataDevolucao,
                                                string fabricante, string modeloNome, int armazGB)
        {
            var aquisicao = new DetalhesAquisicao(dataLocacao, alugado: false, dataDevolucao);
            var modelo = new ModeloHardware(fabricante, modeloNome);

            return new Tablet(Guid.NewGuid(), identificacao, aquisicao, modelo, armazGB);
        }
    }
}
