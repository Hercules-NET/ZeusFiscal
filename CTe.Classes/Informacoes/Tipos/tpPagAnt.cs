using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Tipos
{
    /// <summary>
    ///     Tipo de pagamento antecipado
    ///     <para>1 - Pagamento antecipado</para>
    ///     <para>3 - Fornecimento com pagamento realizado anteriormente</para>
    /// </summary>
    public enum tpPagAnt
    {
        [XmlEnum("1")]
        PagamentoAntecipado = 1,
        [XmlEnum("3")]
        FornecimentoPagamentoJaRealizado = 3
    }
}
