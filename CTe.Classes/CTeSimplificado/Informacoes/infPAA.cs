namespace CTe.CTeSimplificado.Informacoes
{
    /// <summary>
    /// Grupo de informação do Provedor de Assinatura e Autorização
    /// </summary>
    public class infPAA
    {
        /// <summary>
        /// CNPJ do Provedor de Assinatura e Autorização
        /// </summary>
        public string CNPJPAA { get; set; }

        /// <summary>
        /// Assinatura RSA do emitente para DF-e gerados por PAA
        /// </summary>
        public PAASignature PAASignature { get; set; }
    }
}
