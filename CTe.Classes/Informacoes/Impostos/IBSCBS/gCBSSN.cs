using DFe.Classes;
using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Impostos.IBSCBS
{
    /// <summary>
    /// Tributação SN da CBS (NT 2026.005)
    /// </summary>
    public class gCBSSN
    {
        private decimal _pCBSSN;
        private decimal _vCBSSN;

        /// <summary>
        /// Alíquota da CBS SN
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal pCBSSN
        {
            get => _pCBSSN.Arredondar(4);
            set => _pCBSSN = value.Arredondar(4);
        }

        /// <summary>
        /// Valor da CBS SN
        /// </summary>
        [XmlElement(Order = 2)]
        public decimal vCBSSN
        {
            get => _vCBSSN.Arredondar(2);
            set => _vCBSSN = value.Arredondar(2);
        }
    }
}
