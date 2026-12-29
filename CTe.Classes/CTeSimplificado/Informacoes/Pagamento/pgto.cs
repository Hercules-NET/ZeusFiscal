using System.Xml.Serialization;

namespace CTe.CTeSimplificado.Informacoes.Pagamento
{
    /// <summary>
    /// Dados do pagamento, tipo TPagamentoRTC do DFeTiposBasicos_v1.00.xsd
    /// </summary>
    public class pgto
    {
        /// <summary>
        /// Número sequencial do pagamento
        /// </summary>
        [XmlAttribute]
        public int nPag { get; set; }

        /// <summary>
        /// Identificação da transação financeira conforme o meio de pagamento
        /// </summary>
        [XmlAttribute]
        public string idTransacao { get; set; }

        /// <summary>
        /// Código do meio de pagamento, com 2 dígitos (ver IT DFe 2026.001)
        /// </summary>
        public string tpMeioPgto { get; set; }

        /// <summary>
        /// CNPJ do recebedor do pagamento
        /// </summary>
        public string CNPJReceb { get; set; }

        /// <summary>
        /// CNPJ base da instituição financeira ou de pagamento
        /// </summary>
        public string CNPJBasePSP { get; set; }
    }
}
