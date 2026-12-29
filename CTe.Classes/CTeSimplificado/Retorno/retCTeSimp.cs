using System.Xml.Serialization;
using CTe.Classes.Protocolo;
using CTe.Classes.Servicos;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;

namespace CTe.CTeSimplificado.Retorno
{
    /// <summary>
    /// Retorno do pedido de autorização do CT-e Simplificado, tipo TRetCTeSimp do cteTiposBasico_v4.00.xsd
    /// </summary>
    [XmlRoot(Namespace = "http://www.portalfiscal.inf.br/cte")]
    public class retCTeSimp : RetornoBase
    {
        /// <summary>
        /// Versão do leiaute
        /// </summary>
        [XmlAttribute]
        public string versao { get; set; }

        /// <summary>
        /// Identificação do ambiente: 1 - Produção / 2 - Homologação
        /// </summary>
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>
        /// Código da UF que atendeu a solicitação
        /// </summary>
        public Estado cUF { get; set; }

        /// <summary>
        /// Versão do aplicativo que processou o CT-e
        /// </summary>
        public string verAplic { get; set; }

        /// <summary>
        /// Código do status da resposta
        /// </summary>
        public int cStat { get; set; }

        /// <summary>
        /// Descrição literal do status da resposta
        /// </summary>
        public string xMotivo { get; set; }

        /// <summary>
        /// Resposta ao processamento do CT-e
        /// </summary>
        public protCTe protCTe { get; set; }

        public static retCTeSimp LoadXml(string xml)
        {
            var retorno = FuncoesXml.XmlStringParaClasse<retCTeSimp>(xml);
            retorno.RetornoXmlString = xml;
            return retorno;
        }

        public static retCTeSimp LoadXml(string xml, CTeSimp cteSimp)
        {
            var retorno = LoadXml(xml);
            retorno.EnvioXmlString = FuncoesXml.ClasseParaXmlString(cteSimp);
            return retorno;
        }
    }
}
