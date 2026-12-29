using CTe.Classes.Informacoes.Impostos.ICMS.Tipos;
using DFe.Classes;

namespace CTe.Classes.Informacoes.Impostos.ICMS
{
    /// <summary>
    /// Grupo utilizado exclusivamente na determinação da BC do IBS e da CBS em cenários de pagamento antecipado:
    /// tpPagAnt = 1 (pagamento antecipado) ou tpOperGov = 4 (recebimento do pagamento com fornecimento posterior)
    /// </summary>
    public class gICMSPrevistoPagtoAntecip : ICMSBasico
    {
        private decimal _vIcmsPrevisto;

        /// <summary>
        /// Valor do ICMS a incidir no momento do fornecimento futuro. Informar 0 quando não houver ICMS devido
        /// </summary>
        public decimal vICMSPrevisto
        {
            get { return _vIcmsPrevisto.Arredondar(2); }
            set { _vIcmsPrevisto = value.Arredondar(2); }
        }
    }
}
