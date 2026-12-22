using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.infCTeNormal.infDocumentos;
using DFe.Utils;

namespace CTe.CTeSimplificado.Informacoes.Detalhe
{
    /// <summary>
    /// Informações da NF-e transportada no item
    /// </summary>
    public class infNFeSimp
    {
        /// <summary>
        /// Chave de acesso da NF-e
        /// </summary>
        [XmlElement(Order = 1)]
        public string chNFe { get; set; }

        /// <summary>
        /// PIN atribuído pela SUFRAMA para a operação
        /// </summary>
        [XmlElement(Order = 2)]
        public string PIN { get; set; }

        /// <summary>
        /// Data prevista de entrega
        /// </summary>
        [XmlIgnore]
        public DateTime? dPrev { get; set; }

        /// <summary>
        /// Proxy para dPrev no formato AAAA-MM-DD
        /// </summary>
        [XmlElement(ElementName = "dPrev", Order = 3)]
        public string ProxydPrev
        {
            get
            {
                if (dPrev == null) return null;

                return dPrev.Value.ParaDataString();
            }
            set { dPrev = DateTime.Parse(value); }
        }

        /// <summary>
        /// Informações das unidades de carga. Não informar junto com infUnidTransp
        /// </summary>
        [XmlElement("infUnidCarga", Order = 4)]
        public List<infUnidCarga> infUnidCarga { get; set; }

        /// <summary>
        /// Informações das unidades de transporte. Não informar junto com infUnidCarga
        /// </summary>
        [XmlElement("infUnidTransp", Order = 5)]
        public List<infUnidTransp> infUnidTransp { get; set; }
    }
}
