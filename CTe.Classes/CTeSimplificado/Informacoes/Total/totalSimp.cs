using System.Xml.Serialization;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Total
{
    /// <summary>
    /// Valores totais do CT-e Simplificado
    /// </summary>
    public class totalSimp
    {
        private decimal _vTPrest;
        private decimal? _vTPrestLiq;
        private decimal _vTRec;
        private decimal? _vTotDFe;

        /// <summary>
        /// Valor total da prestação do serviço
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal vTPrest
        {
            get { return _vTPrest.Arredondar(2); }
            set { _vTPrest = value.Arredondar(2); }
        }

        /// <summary>
        /// Valor total líquido da prestação do serviço, sem tributos. Se null, não aparece no xml
        /// </summary>
        [XmlElement(Order = 2)]
        public decimal? vTPrestLiq
        {
            get { return _vTPrestLiq.Arredondar(2); }
            set { _vTPrestLiq = value.Arredondar(2); }
        }

        /// <summary>
        /// Valor total a receber
        /// </summary>
        [XmlElement(Order = 3)]
        public decimal vTRec
        {
            get { return _vTRec.Arredondar(2); }
            set { _vTRec = value.Arredondar(2); }
        }

        /// <summary>
        /// Totais do IBS e da CBS
        /// </summary>
        [XmlElement(Order = 4)]
        public IBSCBSTot IBSCBSTot { get; set; }

        /// <summary>
        /// Valor total do documento fiscal (vTPrest + IBS + CBS). Em 2026 o IBS e a CBS não são somados.
        /// Se null, não aparece no xml
        /// </summary>
        [XmlElement(Order = 5)]
        public decimal? vTotDFe
        {
            get { return _vTotDFe.Arredondar(2); }
            set { _vTotDFe = value.Arredondar(2); }
        }

        public bool ShouldSerializevTPrestLiq()
        {
            return vTPrestLiq.HasValue;
        }

        public bool ShouldSerializevTotDFe()
        {
            return vTotDFe.HasValue;
        }
    }
}
