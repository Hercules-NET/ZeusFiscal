using CTe.Classes.Informacoes.Emitente;

namespace CTe.Utils.CTe
{
    public static class ExtEmit
    {
        /// <summary>
        ///     Obtém o CNPJ do emitente ou, se não informado, o CPF
        /// </summary>
        /// <param name="emitente"></param>
        /// <returns></returns>
        public static string ObterCnpjOuCpf(this emit emitente)
        {
            return string.IsNullOrEmpty(emitente.CNPJ) ? emitente.CPF : emitente.CNPJ;
        }
    }
}
