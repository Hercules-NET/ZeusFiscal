using System.Collections.Generic;
using System.Xml.Serialization;

namespace CTe.CTeSimplificado.Informacoes.Identificacao
{
    /// <summary>
    /// Grupo de antecipação de pagamento, informado para abater as parcelas já antecipadas
    /// </summary>
    public class gPagAntecipado
    {
        /// <summary>
        /// Chaves de acesso dos DF-e de antecipação de pagamento, emitidos com tpPagAnt = 1 (1 a 99)
        /// </summary>
        [XmlElement("chDFePagAnt")]
        public List<string> chDFePagAnt { get; set; }
    }
}
