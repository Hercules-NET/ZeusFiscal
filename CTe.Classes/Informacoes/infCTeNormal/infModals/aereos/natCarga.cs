using System.Collections.Generic;
using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.infCTeNormal.infModals.aereos
{
    public class natCarga
    {
        public string xDime { get; set; }

        [XmlElement("cInfManu")]
        public List<string> cInfManu { get; set; }

        /// <summary>
        /// Versão 2.00
        /// </summary>
        [XmlElement("cIMP")]
        public List<string> cIMP { get; set; }
    }
}