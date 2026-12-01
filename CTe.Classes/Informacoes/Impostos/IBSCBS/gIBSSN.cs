using DFe.Classes;
using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Impostos.IBSCBS
{
    /// <summary>
    /// Tributação SN do IBS (NT 2026.005)
    /// </summary>
    public class gIBSSN
    {
        private decimal _pIBSSN;
        private decimal _vIBSSN;

        /// <summary>
        /// Alíquota do IBS SN
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal pIBSSN
        {
            get => _pIBSSN.Arredondar(4);
            set => _pIBSSN = value.Arredondar(4);
        }

        /// <summary>
        /// Valor do IBS SN
        /// </summary>
        [XmlElement(Order = 2)]
        public decimal vIBSSN
        {
            get => _vIBSSN.Arredondar(2);
            set => _vIBSSN = value.Arredondar(2);
        }
    }
}
