using System.Xml.Serialization;
using CTe.Classes.Informacoes.Impostos.IBSCBS;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Total
{
    /// <summary>
    /// Totais do IBS e da CBS, tipo TIBSCBSTot do DFeTiposBasicos_v1.00.xsd
    /// </summary>
    public class IBSCBSTot
    {
        private decimal _vBCIBSCBS;

        /// <summary>
        /// Total da base de cálculo do IBS e da CBS
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal vBCIBSCBS
        {
            get { return _vBCIBSCBS.Arredondar(2); }
            set { _vBCIBSCBS = value.Arredondar(2); }
        }

        /// <summary>
        /// Totalização do IBS
        /// </summary>
        [XmlElement(Order = 2)]
        public gIBSTotal gIBS { get; set; }

        /// <summary>
        /// Totalização da CBS
        /// </summary>
        [XmlElement(Order = 3)]
        public gCBSTotal gCBS { get; set; }

        /// <summary>
        /// Totalização do IBS e da CBS do Simples Nacional
        /// </summary>
        [XmlElement(Order = 4)]
        public gTribSNTotal gTribSN { get; set; }

        /// <summary>
        /// Totalização do estorno de crédito
        /// </summary>
        [XmlElement(Order = 5)]
        public gEstornoCred gEstornoCred { get; set; }
    }
}
