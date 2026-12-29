using System.Xml.Serialization;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Total
{
    /// <summary>
    /// Totalização do IBS e da CBS do Simples Nacional (NT 2026.005)
    /// </summary>
    public class gTribSNTotal
    {
        private decimal _vIBSSN;
        private decimal _vCBSSN;

        /// <summary>
        /// Valor total do IBS SN
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal vIBSSN
        {
            get { return _vIBSSN.Arredondar(2); }
            set { _vIBSSN = value.Arredondar(2); }
        }

        /// <summary>
        /// Valor total da CBS SN
        /// </summary>
        [XmlElement(Order = 2)]
        public decimal vCBSSN
        {
            get { return _vCBSSN.Arredondar(2); }
            set { _vCBSSN = value.Arredondar(2); }
        }
    }
}
