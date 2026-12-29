using System.Xml.Serialization;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Total
{
    /// <summary>
    /// Totalização do IBS
    /// </summary>
    public class gIBSTotal
    {
        private decimal _vIBS;

        /// <summary>
        /// Totalização do IBS de competência da UF
        /// </summary>
        [XmlElement(Order = 1)]
        public gIBSUFTotal gIBSUF { get; set; }

        /// <summary>
        /// Totalização do IBS de competência municipal
        /// </summary>
        [XmlElement(Order = 2)]
        public gIBSMunTotal gIBSMun { get; set; }

        /// <summary>
        /// Valor total do IBS
        /// </summary>
        [XmlElement(Order = 3)]
        public decimal vIBS
        {
            get { return _vIBS.Arredondar(2); }
            set { _vIBS = value.Arredondar(2); }
        }
    }
}
