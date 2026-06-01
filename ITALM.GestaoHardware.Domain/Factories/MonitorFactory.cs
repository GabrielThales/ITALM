using ITALM.GestaoHardware.Domain.ValueObjects;
using System.Collections.Generic;
using System.Text;
using ITALM.GestaoHardware.Domain.Entities;

namespace ITALM.GestaoHardware.Domain.Factories
{
    public static class MonitorFactory
    {
        public static ITALM.GestaoHardware.Domain.Entities.Monitor CriarMonitorProprio(string patrimonio, DateTime dataCompra, string fabricante, string modeloNome, double polegadas)
        {
            var aquisicao = new DetalhesAquisicao(dataCompra, alugado: false);
            var modelo = new ModeloHardware(fabricante, modeloNome);

            return new ITALM.GestaoHardware.Domain.Entities.Monitor(Guid.NewGuid(), patrimonio, aquisicao, modelo, polegadas);
        }

        public static ITALM.GestaoHardware.Domain.Entities.Monitor CriarMonitorAlugado(string patrimonio, DateTime dataCompra, string fabricante, string modeloNome, double polegadas)
        {
            var aquisicao = new DetalhesAquisicao(dataCompra, alugado: true);
            var modelo = new ModeloHardware(fabricante, modeloNome);

            return new ITALM.GestaoHardware.Domain.Entities.Monitor(Guid.NewGuid(), patrimonio, aquisicao, modelo, polegadas);
        }
    }
}
