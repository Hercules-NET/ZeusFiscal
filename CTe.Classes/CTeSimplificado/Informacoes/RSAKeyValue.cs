namespace CTe.CTeSimplificado.Informacoes
{
    /// <summary>
    /// Chave pública padrão RSA
    /// </summary>
    public class RSAKeyValue
    {
        /// <summary>
        /// Módulo da chave, em base64
        /// </summary>
        public string Modulus { get; set; }

        /// <summary>
        /// Expoente da chave, em base64
        /// </summary>
        public string Exponent { get; set; }
    }
}
