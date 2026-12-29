namespace CTe.CTeSimplificado.Informacoes
{
    /// <summary>
    /// Assinatura RSA do emitente para DF-e gerados por PAA
    /// </summary>
    public class PAASignature
    {
        /// <summary>
        /// Assinatura digital padrão RSA do atributo Id do DF-e, em base64
        /// </summary>
        public string SignatureValue { get; set; }

        /// <summary>
        /// Chave pública no padrão XML RSA Key
        /// </summary>
        public RSAKeyValue RSAKeyValue { get; set; }
    }
}
