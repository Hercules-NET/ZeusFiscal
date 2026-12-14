using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using DFe.Utils;
using NFe.Classes.Servicos.ConsultaCadastro;

namespace NFe.Utils.ConsultaCadastro
{
    public static class ExtretConsCad
    {
        private const string NamespaceNFe = "http://www.portalfiscal.inf.br/nfe";
        private const string NamespaceWsdlCadConsultaCadastro4 = "http://www.portalfiscal.inf.br/nfe/wsdl/CadConsultaCadastro4";

        // A SEFAZ-MG devolve a raiz do retConsCad no namespace do WSDL do CadConsultaCadastro4 e apenas o conteúdo (infCons) no namespace da NF-e.
        // Instância única: o construtor do XmlSerializer que recebe XmlRootAttribute gera um novo assembly a cada chamada.
        private static readonly Lazy<XmlSerializer> SerializadorRaizNoNamespaceDoWsdl = new Lazy<XmlSerializer>(() =>
            new XmlSerializer(typeof(retConsCad), null, Type.EmptyTypes,
                new XmlRootAttribute(nameof(retConsCad)) { Namespace = NamespaceWsdlCadConsultaCadastro4 }, NamespaceNFe));

        /// <summary>
        ///     Coverte uma string XML no formato NFe para um objeto retConsCad
        ///     <para>Aceita também a raiz no namespace do WSDL do CadConsultaCadastro4, como devolve a SEFAZ-MG</para>
        /// </summary>
        /// <param name="retConsCad"></param>
        /// <param name="xmlString"></param>
        /// <returns>Retorna um objeto do tipo retConsCad</returns>
        public static retConsCad CarregarDeXmlString(this retConsCad retConsCad, string xmlString)
        {
            if (xmlString != null && xmlString.Contains(NamespaceWsdlCadConsultaCadastro4))
            {
                var serializador = SerializadorRaizNoNamespaceDoWsdl.Value;

                using (var leitor = XmlReader.Create(new StringReader(xmlString)))
                {
                    if (serializador.CanDeserialize(leitor))
                        return (retConsCad)serializador.Deserialize(leitor);
                }
            }

            return FuncoesXml.XmlStringParaClasse<retConsCad>(xmlString);
        }

        /// <summary>
        ///     Converte o objeto retConsCad para uma string no formato XML
        /// </summary>
        /// <param name="retConsCad"></param>
        /// <returns>Retorna uma string no formato XML com os dados do objeto retConsCad</returns>
        public static string ObterXmlString(this retConsCad retConsCad)
        {
            return FuncoesXml.ClasseParaXmlString(retConsCad);
        }
    }
}