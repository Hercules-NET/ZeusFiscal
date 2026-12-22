using System.Xml.Serialization;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Total
{
    /// <summary>
    /// Totalização da CBS
    /// </summary>
    public class gCBSTotal
    {
        private decimal _vDif;
        private decimal _vDevTrib;
        private decimal _vCBS;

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
        /// Valor total da CBS
        /// </summary>
        [XmlElement(Order = 3)]
        public decimal vCBS
        {
            get { return _vCBS.Arredondar(2); }
            set { _vCBS = value.Arredondar(2); }
        }
    }
}
