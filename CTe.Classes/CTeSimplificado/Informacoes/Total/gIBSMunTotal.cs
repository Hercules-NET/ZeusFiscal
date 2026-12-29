using System.Xml.Serialization;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Total
{
    /// <summary>
    /// Totalização do IBS de competência municipal
    /// </summary>
    public class gIBSMunTotal
    {
        private decimal _vDif;
        private decimal _vDevTrib;
        private decimal _vIBSMun;

        /// <summary>
        /// Total do diferimento
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal vDif
        {
            get { return _vDif.Arredondar(2); }
            set { _vDif = value.Arredondar(2); }
        }

        /// <summary>
        /// Total de devoluções de tributos
        /// </summary>
        [XmlElement(Order = 2)]
        public decimal vDevTrib
        {
            get { return _vDevTrib.Arredondar(2); }
            set { _vDevTrib = value.Arredondar(2); }
        }

        /// <summary>
        /// Valor total do IBS municipal
        /// </summary>
        [XmlElement(Order = 3)]
        public decimal vIBSMun
        {
            get { return _vIBSMun.Arredondar(2); }
            set { _vIBSMun = value.Arredondar(2); }
        }
    }
}
