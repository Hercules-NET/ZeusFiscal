using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Impostos.IBSCBS
{
    /// <summary>
    /// Grupo de informações da tributação do IBS e da CBS do Simples Nacional (NT 2026.005)
    /// </summary>
    public class gTribSN
    {
        /// <summary>
        /// Tributação SN do IBS
        /// </summary>
        [XmlElement(Order = 1)]
        public gIBSSN gIBSSN { get; set; }

        /// <summary>
        /// Tributação SN da CBS
        /// </summary>
        [XmlElement(Order = 2)]
        public gCBSSN gCBSSN { get; set; }
    }
}
