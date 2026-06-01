using ITALM.GestaoSoftware.Domain.Entities;
using ITALM.GestaoSoftware.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ITALM.GestaoSoftware.Domain.Factories
{
    public static class LicencaFactory
    {
        public static Licenca CriarLicencaPerpetua(string nomeSoftware, string chave, int assentos, DateTime dataCompra)
        {
            var contrato = new DetalhesContrato(dataCompra);
            return new Licenca(Guid.NewGuid(), nomeSoftware, chave, assentos, contrato);
        }

        public static Licenca CriarLicencaAssinatura(string nomeSoftware, int assentos, DateTime dataInicio, DateTime dataExpiracao)
        {
            // Assinaturas Cloud (SaaS) muitas vezes não possuem chave de ativação, o acesso é via portal
            var contrato = new DetalhesContrato(dataInicio, dataExpiracao);
            return new Licenca(Guid.NewGuid(), nomeSoftware, "SaaS-NoKey", assentos, contrato);
        }
    }
}
