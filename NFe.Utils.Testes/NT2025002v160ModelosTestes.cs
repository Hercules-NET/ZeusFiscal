using System.Globalization;
using System.IO;
using System.Xml.Linq;
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Detalhe;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using NFe.Classes.Informacoes.Total;
using Xunit;

namespace NFe.Utils.Testes
{
    public class NT2025002v160ModelosTestes
    {
        [Fact]
        public void NotaDebitoRetornoRecusaParcialSerializaCodigo09()
        {
            var xml = Serializar(TipoNFeDebito.tdRetornoRecusaParcialEntrega);

            Assert.Equal("09", XElement.Parse(xml).Value);
            Assert.Equal(TipoNFeDebito.tdRetornoRecusaParcialEntrega,
                Desserializar<TipoNFeDebito>(xml));
        }

        [Theory]
        [InlineData(indBemMovelUsado.BemMovelUsado, "1")]
        [InlineData(indBemMovelUsado.VendaBensCapitalUsados, "2")]
        [InlineData(indBemMovelUsado.RevendaBensCapital, "3")]
        public void IndicadorBemMovelSerializaValoresDaNt(indBemMovelUsado indicador, string codigo)
        {
            var xml = Serializar(new prod { indBemMovelUsado = indicador });

            Assert.Equal(codigo, XElement.Parse(xml).Element("indBemMovelUsado")?.Value);
            Assert.Equal(indicador, Desserializar<prod>(xml).indBemMovelUsado);
        }

        [Fact]
        public void BaseTotalObrigatoriaNoXsdEhEmitidaMesmoQuandoNaoInformada()
        {
            var xml = Serializar(new IBSCBSTot());

            Assert.Equal("0.00", XElement.Parse(xml).Element("vBCIBSCBS")?.Value);
            Assert.Equal(xml, Serializar(Desserializar<IBSCBSTot>(xml)));
        }

        [Theory]
        [InlineData("0", "0.00")]
        [InlineData("123.456", "123.46")]
        public void BaseTotalInformadaPreservaZeroEArredondamento(string valor, string esperado)
        {
            var xml = Serializar(new IBSCBSTot
            {
                vBCIBSCBS = decimal.Parse(valor, CultureInfo.InvariantCulture)
            });

            Assert.Equal(esperado, XElement.Parse(xml).Element("vBCIBSCBS")?.Value);
            Assert.Equal(decimal.Parse(esperado, CultureInfo.InvariantCulture),
                Desserializar<IBSCBSTot>(xml).vBCIBSCBS);
        }

        private static string Serializar<T>(T value)
        {
            var serializer = new XmlSerializer(typeof(T));
            using (var writer = new StringWriter(CultureInfo.InvariantCulture))
            {
                serializer.Serialize(writer, value);
                return writer.ToString();
            }
        }

        private static T Desserializar<T>(string xml)
        {
            var serializer = new XmlSerializer(typeof(T));
            using (var reader = new StringReader(xml))
                return (T)serializer.Deserialize(reader);
        }
    }
}
