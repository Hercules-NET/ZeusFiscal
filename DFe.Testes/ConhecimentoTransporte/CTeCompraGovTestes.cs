using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Identificacao;
using CTe.Classes.Informacoes.Tipos;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DFe.Testes.ConhecimentoTransporte
{
    /// <summary>
    /// gCompraGov do CT-e contra o tipo TCompraGovReduzido do schema (tpOperGov obrigatório e refDFeAnt de 0 a 99)
    /// </summary>
    [TestClass]
    public class CTeCompraGovTestes
    {
        private const string NamespaceCTe = "http://www.portalfiscal.inf.br/cte";
        private const string Chave1 = "35261212345678000195570010000000011000000015";
        private const string Chave2 = "35261212345678000195570010000000021000000020";

        [TestMethod]
        [DataRow(TipoOperGov.Fornecimento, 0, "1")]
        [DataRow(TipoOperGov.RecebimentoPagamento, 1, "2")]
        [DataRow(TipoOperGov.FornecimentoPagamentoJaRealizado, 2, "3")]
        [DataRow(TipoOperGov.RecebimentoPagamentoFornecimentoPosterior, 0, "4")]
        public void GCompraGov_CadaTipoDeOperacao_ValidaNoSchema(TipoOperGov operacao, int chaves, string codigo)
        {
            var xml = Serializar(new gCompraGov
            {
                tpEnteGov = TipoEnteGov.Uniao,
                pRedutor = 39.7m,
                tpOperGov = operacao,
                refDFeAnt = new List<string> { Chave1, Chave2 }.Take(chaves).ToList()
            });

            Assert.AreEqual(string.Empty, ValidarNoSchema(xml));
            CollectionAssert.AreEqual(
                new[] { "tpEnteGov", "pRedutor", "tpOperGov" }.Concat(Enumerable.Repeat("refDFeAnt", chaves)).ToArray(),
                XElement.Parse(xml).Elements().Select(e => e.Name.LocalName).ToArray());
            Assert.AreEqual(codigo, XElement.Parse(xml).Element(XName.Get("tpOperGov", NamespaceCTe)).Value);
        }

        [TestMethod]
        [DataRow(TipoEnteGov.Uniao, "1")]
        [DataRow(TipoEnteGov.Estado, "2")]
        [DataRow(TipoEnteGov.DistritoFederal, "3")]
        [DataRow(TipoEnteGov.Municipio, "4")]
        [DataRow(TipoEnteGov.ConsorcioPublico, "5")]
        [DataRow(TipoEnteGov.ComiteGestorIbs, "6")]
        public void GCompraGov_CadaEnte_ValidaNoSchema(TipoEnteGov ente, string codigo)
        {
            var xml = Serializar(new gCompraGov { tpEnteGov = ente, pRedutor = 0m, tpOperGov = TipoOperGov.Fornecimento });

            Assert.AreEqual(string.Empty, ValidarNoSchema(xml));
            Assert.AreEqual(codigo, XElement.Parse(xml).Element(XName.Get("tpEnteGov", NamespaceCTe)).Value);
        }

        [TestMethod]
        public void GCompraGov_Desserializar_LeOperacaoEChaves()
        {
            var xml = Serializar(new gCompraGov
            {
                tpEnteGov = TipoEnteGov.Municipio,
                pRedutor = 10m,
                tpOperGov = TipoOperGov.FornecimentoPagamentoJaRealizado,
                refDFeAnt = new List<string> { Chave1, Chave2 }
            });

            gCompraGov lido;
            using (var leitor = new StringReader(xml))
            {
                lido = (gCompraGov)new XmlSerializer(typeof(gCompraGov), NamespaceCTe).Deserialize(leitor);
            }

            Assert.AreEqual(TipoOperGov.FornecimentoPagamentoJaRealizado, lido.tpOperGov);
            CollectionAssert.AreEqual(new[] { Chave1, Chave2 }, lido.refDFeAnt);
        }

        private static string Serializar(gCompraGov grupo)
        {
            using (var escritor = new StringWriter())
            {
                new XmlSerializer(typeof(gCompraGov), NamespaceCTe).Serialize(escritor, grupo);
                return escritor.ToString();
            }
        }

        private static string ValidarNoSchema(string xml)
        {
            var pastaSchemas = LocalizarPastaSchemasCTe();
            var schemaEnvelope =
                "<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"" + NamespaceCTe + "\" " +
                "targetNamespace=\"" + NamespaceCTe + "\" elementFormDefault=\"qualified\">" +
                "<xs:include schemaLocation=\"cteTiposBasico_v4.00.xsd\"/>" +
                "<xs:element name=\"gCompraGov\" type=\"TCompraGovReduzido\"/>" +
                "</xs:schema>";

            var schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            using (var leitorSchema = XmlReader.Create(new StringReader(schemaEnvelope), new XmlReaderSettings(),
                new Uri(pastaSchemas + Path.DirectorySeparatorChar).AbsoluteUri))
            {
                schemas.Add(NamespaceCTe, leitorSchema);
            }

            var erros = new StringBuilder();
            var configuracao = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = schemas,
                ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings
            };
            configuracao.ValidationEventHandler += (sender, args) => erros.AppendLine(args.Message);

            using (var leitor = XmlReader.Create(new StringReader(xml), configuracao))
            {
                while (leitor.Read())
                {
                }
            }

            return erros.ToString();
        }

        private static string LocalizarPastaSchemasCTe()
        {
            var pasta = new DirectoryInfo(AppContext.BaseDirectory);
            while (pasta != null)
            {
                var candidata = Path.Combine(pasta.FullName, "CTe.AppTeste", "schemas");
                if (Directory.Exists(candidata))
                    return candidata;

                pasta = pasta.Parent;
            }

            throw new DirectoryNotFoundException("Pasta CTe.AppTeste/schemas não encontrada a partir de " + AppContext.BaseDirectory);
        }
    }
}
