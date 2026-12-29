using CTe.Classes.Simplificado.Informacoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CTe.Classes.Simplificado
{
    /// <summary>
    /// Tipo Conhecimento de Transporte Eletrônico (Modelo 57) - Modelo Simplificado
    /// </summary>
    [Obsolete("Não segue o leiaute do CT-e Simplificado (cteSimp_v4.00.xsd). Use CTe.CTeSimplificado.CTeSimp.")]
    [XmlRoot("CTeSimp", Namespace = "http://www.portalfiscal.inf.br/cte")]
    public class cteSimp
    {
        /// <summary>
        /// Informações do CT-e
        /// </summary>
        [XmlElement("infCte")]
        public infCte infCte { get; set; }

        /// <summary>
        /// Versão do leiaute
        /// </summary>
        [XmlAttribute("versao")]
        public string versao { get; set; }

        /// <summary>
        /// Identificador da tag a ser assinada
        /// </summary>
        [XmlAttribute("Id")]
        public string id { get; set; }
    }
}
