using System.Xml.Serialization;
using CTe.Classes.Informacoes;
using CTe.CTeSimplificado.Informacoes;
using DFe.Classes.Assinatura;
using DFe.Utils;

namespace CTe.CTeSimplificado
{
    /// <summary>
    /// CT-e Simplificado (modelo 57), tipo TCTeSimp do cteTiposBasico_v4.00.xsd
    /// </summary>
    [XmlRoot(ElementName = "CTeSimp", Namespace = "http://www.portalfiscal.inf.br/cte")]
    public class CTeSimp
    {
        /// <summary>
        /// Informações do CT-e
        /// </summary>
        [XmlElement(ElementName = "infCte", Namespace = "http://www.portalfiscal.inf.br/cte")]
        public infCteSimp infCte { get; set; }

        /// <summary>
        /// Informações suplementares do CT-e (QR Code)
        /// </summary>
        public infCTeSupl infCTeSupl { get; set; }

        /// <summary>
        /// Assinatura do grupo infCte
        /// </summary>
        [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public Signature Signature { get; set; }

        public static CTeSimp LoadXmlString(string xml)
        {
            return FuncoesXml.XmlStringParaClasse<CTeSimp>(xml);
        }

        public static CTeSimp LoadXmlArquivo(string caminhoArquivoXml)
        {
            return FuncoesXml.ArquivoXmlParaClasse<CTeSimp>(caminhoArquivoXml);
        }
    }
}
