using System.Collections.Generic;
using System.Xml.Serialization;

namespace CTe.CTeSimplificado.Informacoes.Pagamento
{
    /// <summary>
    /// Grupo de informações da vinculação com a transação de pagamento
    /// </summary>
    public class pgtoVinc
    {
        /// <summary>
        /// Dados de cada pagamento previsto (1 a 99)
        /// </summary>
        [XmlElement("pgto")]
        public List<pgto> pgto { get; set; }
    }
}
