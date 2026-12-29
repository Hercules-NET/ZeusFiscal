using System.Collections.Generic;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Tipos;

namespace CTe.CTeSimplificado.Informacoes.Detalhe
{
    /// <summary>
    /// Documento anterior (CT-e) da prestação do item
    /// </summary>
    public class infDocAntSimp
    {
        /// <summary>
        /// Chave de acesso do CT-e
        /// </summary>
        [XmlElement(Order = 1)]
        public string chCTe { get; set; }

        /// <summary>
        /// Indica se a prestação é total ou parcial em relação às notas do documento anterior
        /// </summary>
        [XmlElement(Order = 2)]
        public tpPrest tpPrest { get; set; }

        /// <summary>
        /// NF-e que acobertam a carga transportada. Informar quando tpPrest = Parcial
        /// </summary>
        [XmlElement("infNFeTranspParcial", Order = 3)]
        public List<infNFeTranspParcial> infNFeTranspParcial { get; set; }
    }
}
