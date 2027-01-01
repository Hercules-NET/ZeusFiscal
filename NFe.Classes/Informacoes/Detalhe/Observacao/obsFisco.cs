using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Observacao
{
    // Nome de tipo próprio: o grupo Z (Observacoes.obsFisco) já usa "obsFisco" no mesmo namespace XML
    [XmlType(TypeName = "obsFiscoItem")]
    public class obsFisco
    {
        /// <summary>
        ///     VA06 - Identificação do campo
        /// </summary>
        [XmlAttribute]
        public string xCampo { get; set; }

        /// <summary>
        ///     VA07 - Conteúdo do campo
        /// </summary>
        public string xTexto { get; set; }
    }
}
