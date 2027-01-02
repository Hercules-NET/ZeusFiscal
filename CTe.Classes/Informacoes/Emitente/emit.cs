namespace CTe.Classes.Informacoes.Emitente
{
    public class emit
    {
        /// <summary>
        /// CNPJ do emitente. Informar CNPJ ou CPF. Se null ou vazio, não aparece no xml
        /// </summary>
        public string CNPJ { get; set; }

        /// <summary>
        /// CPF do emitente. Informar CNPJ ou CPF. Se null ou vazio, não aparece no xml
        /// </summary>
        public string CPF { get; set; }

        public string IE { get; set; }

        /// <summary>
        /// Versão 3.00 - Não é obrigatório
        /// </summary>
        public string IEST { get; set; }

        public string xNome { get; set; }

        public string xFant { get; set; }

        public enderEmit enderEmit { get; set; }


        /// <summary>
        /// Versão 4.00 é Obrigatório
        /// </summary>
        public CRT? CRT { get; set; }

        /// <summary>
        /// Se null, não aparece no xml
        /// </summary>
        public bool CRTSpecified { get { return CRT.HasValue; } }

        /// <summary>
        /// Inscrição do emitente na SUFRAMA. Se null, não aparece no xml
        /// </summary>
        public string ISUFEmit { get; set; }

        /// <summary>
        /// Tipo de Regime de Apuração do IBS e da CBS (NT 2026.005)
        /// <para>1 - Contribuinte do Simples Nacional (CRT=1 ou 2) com opção pelo regime regular do IBS e da CBS;</para>
        /// <para>2 - Contribuinte do Regime Normal (CRT=3) com opção pendente pelo CRT=1, sem regime regular do IBS e da CBS;</para>
        /// <para>3 - Contribuinte do Regime Normal (CRT=3) com opção pendente pelo CRT=2, sem regime regular do IBS e da CBS;</para>
        /// <para>4 - Contribuinte do Regime Normal (CRT=3) com opção pendente pelo Simples Nacional (CRT=1 ou 2), com regime regular do IBS e da CBS.</para>
        /// Se null, não aparece no xml
        /// </summary>
        public int? tpRegimeIBSCBS { get; set; }

        public bool ShouldSerializeCNPJ()
        {
            return !string.IsNullOrEmpty(CNPJ);
        }

        public bool ShouldSerializeCPF()
        {
            return !string.IsNullOrEmpty(CPF);
        }

        public bool ShouldSerializetpRegimeIBSCBS()
        {
            return tpRegimeIBSCBS != null;
        }
    }
}