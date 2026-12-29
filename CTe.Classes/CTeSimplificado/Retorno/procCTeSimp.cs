using System;
using System.Xml.Serialization;
using CTe.Classes.Protocolo;
using CTe.Classes.Servicos.Tipos;
using DFe.Utils;

namespace CTe.CTeSimplificado.Retorno
{
    /// <summary>
    /// CT-e Simplificado processado, elemento cteSimpProc do procCTeSimp_v4.00.xsd
    /// </summary>
    [XmlRoot(Namespace = "http://www.portalfiscal.inf.br/cte",
        ElementName = "cteSimpProc")]
    public class procCTeSimp
    {
        public procCTeSimp()
        {
            versao = versao.ve400;
        }

        /// <summary>
        /// Versão do leiaute
        /// </summary>
        [XmlAttribute]
        public versao versao { get; set; }

        /// <summary>
        /// IP do transmissor do documento fiscal para o ambiente autorizador
        /// </summary>
        [XmlAttribute]
        public string ipTransmissor { get; set; }

        /// <summary>
        /// Porta de origem utilizada na conexão (de 0 a 65535)
        /// </summary>
        [XmlAttribute]
        public string nPortaCon { get; set; }

        /// <summary>
        /// Data e hora da conexão de origem
        /// </summary>
        [XmlIgnore]
        public DateTimeOffset? dhConexao { get; set; }

        /// <summary>
        /// Proxy para dhConexao no formato AAAA-MM-DDTHH:MM:SS TZD
        /// </summary>
        [XmlAttribute(AttributeName = "dhConexao")]
        public string ProxydhConexao
        {
            get
            {
                if (dhConexao == null) return null;

                return dhConexao.Value.ParaDataHoraStringUtc();
            }
            set { dhConexao = DateTimeOffset.Parse(value); }
        }

        /// <summary>
        /// CT-e Simplificado
        /// </summary>
        public CTeSimp CTeSimp { get; set; }

        /// <summary>
        /// Protocolo de autorização
        /// </summary>
        public protCTe protCTe { get; set; }

        public static procCTeSimp LoadXmlString(string xml)
        {
            return FuncoesXml.XmlStringParaClasse<procCTeSimp>(xml);
        }

        public static procCTeSimp LoadXmlArquivo(string caminhoArquivoXml)
        {
            return FuncoesXml.ArquivoXmlParaClasse<procCTeSimp>(caminhoArquivoXml);
        }
    }
}
