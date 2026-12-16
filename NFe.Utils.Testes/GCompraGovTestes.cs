using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Identificacao;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using Xunit;

namespace NFe.Utils.Testes
{
    public class GCompraGovTestes
    {
        private const string NamespaceNFe = "http://www.portalfiscal.inf.br/nfe";
        private const string Chave1 = "35261212345678000195550010000000011000000015";
        private const string Chave2 = "35261212345678000195550010000000021000000020";
        private static readonly XmlSerializer Serializer = new XmlSerializer(
            typeof(gCompraGov), new XmlRootAttribute("gCompraGov") { Namespace = NamespaceNFe });

        [Fact]
        public void Serializar_ComRefDFeAnt_EmiteAsChavesNoFimDoGrupo()
        {
            // NT 2025.002 v1.36, BB05: o refDFeAnt (0 a 99) vem depois do tpOperGov.
            var xml = Serializar(new gCompraGov
            {
                tpEnteGov = TipoEnteGov.Uniao,
                pRedutor = 39.7m,
                tpOperGov = TipoOperGov.FornecimentoPagamentoJaRealizado,
                refDFeAnt = new List<string> { Chave1, Chave2 }
            });

            Assert.Equal(new[] { "tpEnteGov", "pRedutor", "tpOperGov", "refDFeAnt", "refDFeAnt" },
                xml.Elements().Select(element => element.Name.LocalName));
            Assert.Equal("3", (string)xml.Element(XName.Get("tpOperGov", NamespaceNFe)));
            Assert.Equal(new[] { Chave1, Chave2 },
                xml.Elements(XName.Get("refDFeAnt", NamespaceNFe)).Select(element => element.Value));
        }

        [Fact]
        public void Serializar_SemRefDFeAnt_MantemOGrupoAnterior()
        {
            var xml = Serializar(new gCompraGov
            {
                tpEnteGov = TipoEnteGov.Municipio,
                pRedutor = 0m,
                tpOperGov = TipoOperGov.Fornecimento
            });

            Assert.Equal(new[] { "tpEnteGov", "pRedutor", "tpOperGov" },
                xml.Elements().Select(element => element.Name.LocalName));
        }

        [Theory]
        [InlineData(TipoEnteGov.ConsorcioPublico, "5")]
        [InlineData(TipoEnteGov.ComiteGestorIbs, "6")]
        public void Serializar_EntesNovos_UsamOCodigoDoLeiaute(TipoEnteGov ente, string codigo)
        {
            var xml = Serializar(new gCompraGov { tpEnteGov = ente, pRedutor = 0m, tpOperGov = TipoOperGov.Fornecimento });

            Assert.Equal(codigo, (string)xml.Element(XName.Get("tpEnteGov", NamespaceNFe)));
        }

        [Fact]
        public void Desserializar_ComRefDFeAnt_LeAsChaves()
        {
            var xml = XElement.Parse("<gCompraGov xmlns='http://www.portalfiscal.inf.br/nfe'>" +
                "<tpEnteGov>1</tpEnteGov><pRedutor>39.7000</pRedutor><tpOperGov>2</tpOperGov>" +
                "<refDFeAnt>" + Chave1 + "</refDFeAnt></gCompraGov>");

            var grupo = Desserializar(xml);

            Assert.Equal(TipoOperGov.RecebimentoPagamento, grupo.tpOperGov);
            Assert.Equal(new[] { Chave1 }, grupo.refDFeAnt);
        }

        private static XElement Serializar(gCompraGov grupo)
        {
            using (var writer = new StringWriter())
            {
                Serializer.Serialize(writer, grupo);
                return XElement.Parse(writer.ToString());
            }
        }

        private static gCompraGov Desserializar(XElement xml)
        {
            using (var reader = xml.CreateReader())
                return (gCompraGov)Serializer.Deserialize(reader);
        }
    }
}
