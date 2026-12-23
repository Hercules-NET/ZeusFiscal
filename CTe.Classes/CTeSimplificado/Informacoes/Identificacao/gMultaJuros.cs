namespace CTe.CTeSimplificado.Informacoes.Identificacao
{
    /// <summary>
    /// Grupo de informações de multa e juros.
    /// A regra 1082 da NT 2026.004 v1.02 exige que o CT-e de multa e juros seja do tipo Normal: embora o grupo exista no
    /// schema do CT-e Simplificado, a tendência é que o documento seja rejeitado
    /// </summary>
    public class gMultaJuros
    {
        /// <summary>
        /// Chave de acesso do CT-e referenciado para cobrar multa e juros
        /// </summary>
        public string chCTeRef { get; set; }
    }
}
