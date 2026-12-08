using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Detalhe.Tributacao;
using Xunit;

namespace NFe.Utils.Testes
{
    public class GTransfCredTestes
    {
        private const string NamespaceNFe = "http://www.portalfiscal.inf.br/nfe";
        private static readonly XmlSerializer Serializer = new XmlSerializer(
            typeof(gTransfCred), new XmlRootAttribute("gTransfCred") { Namespace = NamespaceNFe });

        [Fact]
        public void Serializar_ComCompetApur_EmiteAntesDosValores()
        {
            // NT 2025.002 v1.60, UB106a: o competApur abre o grupo, antes do vIBS e do vCBS.
            var xml = Serializar(new gTransfCred { competApur = "2026-11", vIBS = 10.5m, vCBS = 20.25m });

            Assert.Equal(new[] { "competApur", "vIBS", "vCBS" },
                xml.Elements().Select(element => element.Name.LocalName));
            Assert.Equal("2026-11", (string)xml.Element(XName.Get("competApur", NamespaceNFe)));
        }

        [Fact]
        public void Serializar_SemCompetApur_MantemOGrupoAnterior()
        {
            var xml = Serializar(new gTransfCred { vIBS = 10.5m, vCBS = 20.25m });

            Assert.Equal(new[] { "vIBS", "vCBS" },
                xml.Elements().Select(element => element.Name.LocalName));
        }

        [Fact]
        public void Desserializar_ComCompetApur_LeOPeriodo()
        {
            var xml = XElement.Parse("<gTransfCred xmlns='http://www.portalfiscal.inf.br/nfe'>" +
                "<competApur>2026-11</competApur><vIBS>10.50</vIBS><vCBS>20.25</vCBS></gTransfCred>");

            var grupo = Desserializar(xml);

            Assert.Equal("2026-11", grupo.competApur);
            Assert.Equal(10.5m, grupo.vIBS);
            Assert.Equal(20.25m, grupo.vCBS);
        }

        [Fact]
        public void Desserializar_SemCompetApur_DeixaNulo()
        {
            var xml = XElement.Parse("<gTransfCred xmlns='http://www.portalfiscal.inf.br/nfe'>" +
                "<vIBS>10.50</vIBS><vCBS>20.25</vCBS></gTransfCred>");

            Assert.Null(Desserializar(xml).competApur);
        }

        private static XElement Serializar(gTransfCred grupo)
        {
            using (var writer = new StringWriter())
            {
                Serializer.Serialize(writer, grupo);
                return XElement.Parse(writer.ToString());
            }
        }

        private static gTransfCred Desserializar(XElement xml)
        {
            using (var reader = xml.CreateReader())
                return (gTransfCred)Serializer.Deserialize(reader);
        }
    }
}
