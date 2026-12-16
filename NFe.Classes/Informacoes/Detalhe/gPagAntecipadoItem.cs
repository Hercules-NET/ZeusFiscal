using System.Collections.Generic;
using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe
{
    public class gPagAntecipadoItem
    {
        [XmlElement("gRefNFe")]
        public List<gRefNFe> gRefNFe { get; set; }
    }

    public class gRefNFe
    {
        public string refNFe { get; set; }
    }
}
