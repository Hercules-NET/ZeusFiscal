using CTe.Classes.Informacoes.Identificacao;
using CTe.Classes.Informacoes.Tipos;

namespace CTe.CTeSimplificado.Informacoes.Tomador
{
    /// <summary>
    /// Identificação do tomador do serviço no CT-e Simplificado
    /// </summary>
    public class tomaSimp
    {
        /// <summary>
        /// Papel do tomador do serviço
        /// </summary>
        public toma toma { get; set; }

        /// <summary>
        /// Indicador da condição do tomador perante o ICMS
        /// </summary>
        public indIEToma indIEToma { get; set; }

        /// <summary>
        /// CNPJ do tomador. Informar CNPJ ou CPF. Se null, ou vazio com o CPF informado, não aparece no xml.
        /// Tomador do exterior: CNPJ com zeros (o schema também aceita vazio)
        /// </summary>
        public string CNPJ { get; set; }

        /// <summary>
        /// CPF do tomador. Informar CNPJ ou CPF. Se null ou vazio, não aparece no xml
        /// </summary>
        public string CPF { get; set; }

        /// <summary>
        /// Inscrição estadual do tomador ou ISENTO. Não informar se o tomador não for contribuinte do ICMS
        /// </summary>
        public string IE { get; set; }

        /// <summary>
        /// Razão social ou nome
        /// </summary>
        public string xNome { get; set; }

        /// <summary>
        /// Inscrição na SUFRAMA
        /// </summary>
        public string ISUF { get; set; }

        /// <summary>
        /// Telefone
        /// </summary>
        public string fone { get; set; }

        /// <summary>
        /// Dados do endereço
        /// </summary>
        public enderToma enderToma { get; set; }

        /// <summary>
        /// Endereço de email
        /// </summary>
        public string email { get; set; }

        public bool ShouldSerializeCNPJ()
        {
            return !string.IsNullOrEmpty(CNPJ) || string.IsNullOrEmpty(CPF);
        }

        public bool ShouldSerializeCPF()
        {
            return !string.IsNullOrEmpty(CPF);
        }
    }
}
