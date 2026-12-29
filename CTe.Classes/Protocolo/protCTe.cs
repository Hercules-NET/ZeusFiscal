using System.Xml.Serialization;
using CTe.Classes.Servicos.Tipos;
using DFe.Classes.Assinatura;

namespace CTe.Classes.Protocolo
{
    public class protCTe
    {
        public protCTe()
        {
            infProt = new infProt();
        }

        /// <summary>
        ///     PR02 - Versão do leiaute das informações de Protocolo.
        /// </summary>
        [XmlAttribute]
        public versao versao { get; set; }

        /// <summary>
        ///     PR03 - Informações do Protocolo de resposta. TAG a ser assinada
        /// </summary>
        public infProt infProt { get; set; }

        /// <summary>
        ///     Mensagem do Fisco
        /// </summary>
        public infFisco infFisco { get; set; }

        /// <summary>
        ///     Assinatura XML do grupo identificado pelo atributo Id de infProt.
        ///     A decisão de assinar a mensagem fica a critério da UF interessada.
        /// </summary>
        [XmlElement(Namespace = "http://www.w3.org/2000/09/xmldsig#")]
        public Signature Signature { get; set; }
    }
}