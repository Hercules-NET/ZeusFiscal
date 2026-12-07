using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Detalhe.DeclaracaoImportacao;
using Xunit;

namespace NFe.Utils.Testes
{
    public class AdiTestes
    {
        private const string NamespaceNFe = "http://www.portalfiscal.inf.br/nfe";
        private static readonly XmlSerializer Serializer = new XmlSerializer(
            typeof(adi), new XmlRootAttribute("adi") { Namespace = NamespaceNFe });

        [Fact]
        public void Serializar_ComNumeroDaAdicao_EmiteNAdicaoAntesDoSequencial()
        {
            var xml = Serializar(new adi { nAdicao = 1, nSeqAdic = 2, cFabricante = "FAB01" });

            Assert.Equal(new[] { "nAdicao", "nSeqAdic", "cFabricante" },
                xml.Elements().Select(element => element.Name.LocalName));
            Assert.Equal(1, (int)xml.Element(XName.Get("nAdicao", NamespaceNFe)));
        }

        [Fact]
        public void Serializar_DuimpSemNumeroDaAdicao_NaoEmiteNAdicao()
        {
            // NT 2023.004, campo I26: no caso de DUImp o nAdicao não deverá ser preenchido.
            var xml = Serializar(new adi { nSeqAdic = 1, cFabricante = "FAB01" });

            Assert.Null(xml.Element(XName.Get("nAdicao", NamespaceNFe)));
            Assert.Equal(new[] { "nSeqAdic", "cFabricante" },
                xml.Elements().Select(element => element.Name.LocalName));
        }

        [Fact]
        public void Desserializar_SemNAdicao_DeixaNulo()
        {
            var xml = XElement.Parse("<adi xmlns='http://www.portalfiscal.inf.br/nfe'>" +
                "<nSeqAdic>1</nSeqAdic><cFabricante>FAB01</cFabricante></adi>");

            var adicao = Desserializar(xml);

            Assert.Null(adicao.nAdicao);
            Assert.Equal(1, adicao.nSeqAdic);
        }

        [Fact]
        public void Desserializar_ComNAdicao_LeONumero()
        {
            var xml = XElement.Parse("<adi xmlns='http://www.portalfiscal.inf.br/nfe'>" +
                "<nAdicao>3</nAdicao><nSeqAdic>1</nSeqAdic><cFabricante>FAB01</cFabricante></adi>");

            Assert.Equal(3, Desserializar(xml).nAdicao);
        }

        private static XElement Serializar(adi adicao)
        {
            using (var writer = new StringWriter())
            {
                Serializer.Serialize(writer, adicao);
                return XElement.Parse(writer.ToString());
            }
        }

        private static adi Desserializar(XElement xml)
        {
            using (var reader = xml.CreateReader())
                return (adi)Serializer.Deserialize(reader);
        }
    }
}
