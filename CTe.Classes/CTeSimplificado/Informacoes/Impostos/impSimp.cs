using CTe.Classes.Informacoes.Impostos;
using CTe.Classes.Informacoes.Impostos.Tributacao;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Impostos
{
    /// <summary>
    /// Informações relativas aos impostos do CT-e Simplificado
    /// </summary>
    public class impSimp
    {
        private decimal? _vTotTrib;

        /// <summary>
        /// Informações relativas ao ICMS
        /// </summary>
        public ICMS ICMS { get; set; }

        /// <summary>
        /// Valor total dos tributos. Se null, não aparece no xml
        /// </summary>
        public decimal? vTotTrib
        {
            get { return _vTotTrib.Arredondar(2); }
            set { _vTotTrib = value.Arredondar(2); }
        }

        public bool vTotTribSpecified { get { return vTotTrib.HasValue; } }

        /// <summary>
        /// Informações adicionais de interesse do Fisco
        /// </summary>
        public string infAdFisco { get; set; }

        /// <summary>
        /// ICMS de partilha com a UF de término do serviço de transporte na operação interestadual.
        /// O campo pICMSInterPart não existe no schema 4.00 e não deve ser preenchido
        /// </summary>
        public ICMSUFFim ICMSUFFim { get; set; }
    }
}
