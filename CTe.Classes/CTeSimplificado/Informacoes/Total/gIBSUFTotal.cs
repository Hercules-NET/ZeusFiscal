using System.Xml.Serialization;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Total
{
    /// <summary>
    /// Totalização do IBS de competência da UF
    /// </summary>
    public class gIBSUFTotal
    {
        private decimal _vDif;
        private decimal _vDevTrib;
        private decimal _vIBSUF;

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
        /// Valor total do IBS estadual
        /// </summary>
        [XmlElement(Order = 3)]
        public decimal vIBSUF
        {
            get { return _vIBSUF.Arredondar(2); }
            set { _vIBSUF = value.Arredondar(2); }
        }
    }
}
