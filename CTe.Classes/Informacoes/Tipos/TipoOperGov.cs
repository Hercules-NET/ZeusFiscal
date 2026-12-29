using System.ComponentModel;
using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Tipos
{
    /// <summary>
    ///     Tipo da operação com ente governamental
    /// </summary>
    public enum TipoOperGov
    {
        [Description("Fornecimento com pagamento posterior")]
        [XmlEnum("1")]
        Fornecimento = 1,

        [Description("Recebimento do pagamento com fornecimento já realizado")]
        [XmlEnum("2")]
        RecebimentoPagamento = 2,

        [Description("Fornecimento com pagamento já realizado")]
        [XmlEnum("3")]
        FornecimentoPagamentoJaRealizado = 3,

        [Description("Recebimento do pagamento com fornecimento posterior")]
        [XmlEnum("4")]
        RecebimentoPagamentoFornecimentoPosterior = 4
    }
}
