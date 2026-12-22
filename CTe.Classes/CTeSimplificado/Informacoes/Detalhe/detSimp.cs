using System.Collections.Generic;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Impostos.Tributacao;
using CTe.Classes.Informacoes.Valores;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Detalhe
{
    /// <summary>
    /// Detalhamento de cada entrega / prestação do CT-e Simplificado.
    /// Cada item leva NF-e (infNFe) ou documentos anteriores (infDocAnt), nunca os dois
    /// </summary>
    public class detSimp
    {
        private decimal _vPrest;
        private decimal? _vPrestLiq;
        private decimal _vRec;

        /// <summary>
        /// Número do item (1 a 990), sem repetição no documento
        /// </summary>
        [XmlAttribute]
        public int nItem { get; set; }

        /// <summary>
        /// Código do município de início da prestação
        /// </summary>
        [XmlElement(Order = 1)]
        public long cMunIni { get; set; }

        /// <summary>
        /// Nome do município de início da prestação
        /// </summary>
        [XmlElement(Order = 2)]
        public string xMunIni { get; set; }

        /// <summary>
        /// Código do município de término da prestação
        /// </summary>
        [XmlElement(Order = 3)]
        public long cMunFim { get; set; }

        /// <summary>
        /// Nome do município de término da prestação
        /// </summary>
        [XmlElement(Order = 4)]
        public string xMunFim { get; set; }

        /// <summary>
        /// Valor da prestação do serviço
        /// </summary>
        [XmlElement(Order = 5)]
        public decimal vPrest
        {
            get { return _vPrest.Arredondar(2); }
            set { _vPrest = value.Arredondar(2); }
        }

        /// <summary>
        /// Valor líquido da prestação, sem tributos. Se null, não aparece no xml
        /// </summary>
        [XmlElement(Order = 6)]
        public decimal? vPrestLiq
        {
            get { return _vPrestLiq.Arredondar(2); }
            set { _vPrestLiq = value.Arredondar(2); }
        }

        /// <summary>
        /// Valor a receber
        /// </summary>
        [XmlElement(Order = 7)]
        public decimal vRec
        {
            get { return _vRec.Arredondar(2); }
            set { _vRec = value.Arredondar(2); }
        }

        /// <summary>
        /// Componentes do valor da prestação
        /// </summary>
        [XmlElement("Comp", Order = 8)]
        public List<Comp> Comp { get; set; }

        /// <summary>
        /// Informações do IBS e da CBS do item
        /// </summary>
        [XmlElement(Order = 9)]
        public IBSCBS IBSCBS { get; set; }

        /// <summary>
        /// Informações das NF-e. Não informar junto com infDocAnt
        /// </summary>
        [XmlElement("infNFe", Order = 10)]
        public List<infNFeSimp> infNFe { get; set; }

        /// <summary>
        /// Documentos anteriores. Não informar junto com infNFe
        /// </summary>
        [XmlElement("infDocAnt", Order = 11)]
        public List<infDocAntSimp> infDocAnt { get; set; }

        public bool ShouldSerializevPrestLiq()
        {
            return vPrestLiq.HasValue;
        }
    }
}
