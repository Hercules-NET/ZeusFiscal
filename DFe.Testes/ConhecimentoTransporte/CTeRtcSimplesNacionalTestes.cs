using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Emitente;
using CTe.Classes.Informacoes.Impostos.IBSCBS;
using CTe.Classes.Informacoes.Impostos.Tributacao;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Informacoes.Valores;
using CTe.CTeOSDocumento.CTe.Classes.Informacoes.Emitente;
using CTe.CTeOSDocumento.CTe.Classes.Informacoes.Valores;
using DFe.Classes.Entidades;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DFe.Testes.ConhecimentoTransporte
{
    /// <summary>
    /// Campos do CT-e e do CT-e OS das NT 2026.004 v1.01 (vTPrestLiq) e NT 2026.005 v1.00 (tpRegimeIBSCBS e gTribSN)
    /// </summary>
    [TestClass]
    public class CTeRtcSimplesNacionalTestes
    {
        private const string NamespaceCTe = "http://www.portalfiscal.inf.br/cte";

        [TestMethod]
        public void IBSCBS_ComGTribSN_SerializaDepoisDoGIBSCBSNaOrdemDoSchema()
        {
            var ibsCbs = CriarIbsCbs(comGIbsCbs: true, comGTribSN: true);

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(ibsCbs));

            CollectionAssert.AreEqual(
                new[] { "CST", "cClassTrib", "gIBSCBS", "gTribSN" },
                xml.Elements().Select(e => e.Name.LocalName).ToArray());

            var gTribSN = xml.Element("gTribSN");
            CollectionAssert.AreEqual(new[] { "gIBSSN", "gCBSSN" }, gTribSN.Elements().Select(e => e.Name.LocalName).ToArray());
            Assert.AreEqual("1.2345", gTribSN.Element("gIBSSN").Element("pIBSSN").Value);
            Assert.AreEqual("12.35", gTribSN.Element("gIBSSN").Element("vIBSSN").Value);
            Assert.AreEqual("0.5000", gTribSN.Element("gCBSSN").Element("pCBSSN").Value);
            Assert.AreEqual("5.00", gTribSN.Element("gCBSSN").Element("vCBSSN").Value);
        }

        [TestMethod]
        public void IBSCBS_SemGTribSN_NaoSerializaOGrupo()
        {
            var ibsCbs = CriarIbsCbs(comGIbsCbs: true, comGTribSN: false);

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(ibsCbs));

            Assert.IsNull(xml.Element("gTribSN"));
        }

        [TestMethod]
        public void IBSCBS_ComGTribSN_ValidaNoSchemaTTribCTe()
        {
            AssertValidoTTribCTe(CriarIbsCbs(comGIbsCbs: true, comGTribSN: true));
            AssertValidoTTribCTe(CriarIbsCbs(comGIbsCbs: false, comGTribSN: true));
        }

        [TestMethod]
        public void IBSCBS_ApenasGCBSSN_ValidaNoSchemaTTribCTe()
        {
            var ibsCbs = CriarIbsCbs(comGIbsCbs: false, comGTribSN: true);
            ibsCbs.gTribSN.gIBSSN = null;

            AssertValidoTTribCTe(ibsCbs);
        }

        [TestMethod]
        public void IBSCBS_AliquotaSNForaDoTamanho_RejeitadaNoSchemaTTribCTe()
        {
            var ibsCbs = CriarIbsCbs(comGIbsCbs: false, comGTribSN: true);
            ibsCbs.gTribSN.gIBSSN.pIBSSN = 1234.5m;

            string xml;
            var erros = ValidarTTribCTe(ibsCbs, out xml);

            StringAssert.Contains(erros, "pIBSSN", xml);
        }

        [TestMethod]
        public void IBSCBS_RoundTrip_PreservaGTribSN()
        {
            var xml = FuncoesXml.ClasseParaXmlString(CriarIbsCbs(comGIbsCbs: false, comGTribSN: true));

            var ibsCbs = FuncoesXml.XmlStringParaClasse<IBSCBS>(xml);

            Assert.AreEqual(1.2345m, ibsCbs.gTribSN.gIBSSN.pIBSSN);
            Assert.AreEqual(12.35m, ibsCbs.gTribSN.gIBSSN.vIBSSN);
            Assert.AreEqual(0.5m, ibsCbs.gTribSN.gCBSSN.pCBSSN);
            Assert.AreEqual(5m, ibsCbs.gTribSN.gCBSSN.vCBSSN);
        }

        [TestMethod]
        public void Emit_ComTpRegimeIBSCBS_SerializaDepoisDoCRT()
        {
            var emitente = new emit
            {
                CNPJ = "11222333000181",
                IE = "123456789",
                xNome = "EMITENTE TESTE",
                enderEmit = CriarEnderEmit(),
                CRT = CRT.RegimeNormal,
                tpRegimeIBSCBS = 2
            };

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(emitente));

            var nomes = xml.Elements().Select(e => e.Name.LocalName).ToArray();
            Assert.AreEqual("tpRegimeIBSCBS", nomes.Last());
            Assert.AreEqual("CRT", nomes[nomes.Length - 2]);
            Assert.AreEqual("2", xml.Element("tpRegimeIBSCBS").Value);
        }

        [TestMethod]
        public void Emit_SemTpRegimeIBSCBS_NaoSerializaATag()
        {
            var emitente = new emit
            {
                CNPJ = "11222333000181",
                IE = "123456789",
                xNome = "EMITENTE TESTE",
                enderEmit = CriarEnderEmit(),
                CRT = CRT.SimplesNacional
            };

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(emitente));

            Assert.IsNull(xml.Element("tpRegimeIBSCBS"));
        }

        [TestMethod]
        public void EmitOs_ComTpRegimeIBSCBS_SerializaDepoisDoCRT()
        {
            var emitente = new emitOs
            {
                CNPJ = "11222333000181",
                IE = "123456789",
                xNome = "EMITENTE TESTE",
                enderEmit = CriarEnderEmit(),
                CRT = CRT.SimplesNacional,
                tpRegimeIBSCBS = 1
            };

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(emitente));

            var nomes = xml.Elements().Select(e => e.Name.LocalName).ToArray();
            Assert.AreEqual("tpRegimeIBSCBS", nomes.Last());
            Assert.AreEqual("CRT", nomes[nomes.Length - 2]);
            Assert.AreEqual("1", xml.Element("tpRegimeIBSCBS").Value);
        }

        [TestMethod]
        public void VPrest_ComVTPrestLiq_SerializaEntreVTPrestEVRec()
        {
            var valores = new vPrest { vTPrest = 1000m, vTPrestLiq = 880m, vRec = 1000m };

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(valores));

            CollectionAssert.AreEqual(
                new[] { "vTPrest", "vTPrestLiq", "vRec" },
                xml.Elements().Select(e => e.Name.LocalName).ToArray());
            Assert.AreEqual("880.00", xml.Element("vTPrestLiq").Value);
        }

        [TestMethod]
        public void VPrest_SemVTPrestLiq_NaoSerializaATag()
        {
            var valores = new vPrest { vTPrest = 1000m, vRec = 1000m };

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(valores));

            CollectionAssert.AreEqual(
                new[] { "vTPrest", "vRec" },
                xml.Elements().Select(e => e.Name.LocalName).ToArray());
        }

        [TestMethod]
        public void VPrestOs_ComVTPrestLiq_SerializaEntreVTPrestEVRec()
        {
            var valores = new vPrestOs { vTPrest = 1000m, vTPrestLiq = 880m, vRec = 1000m };

            var xml = XElement.Parse(FuncoesXml.ClasseParaXmlString(valores));

            CollectionAssert.AreEqual(
                new[] { "vTPrest", "vTPrestLiq", "vRec" },
                xml.Elements().Select(e => e.Name.LocalName).ToArray());
        }

        private static IBSCBS CriarIbsCbs(bool comGIbsCbs, bool comGTribSN)
        {
            var ibsCbs = new IBSCBS { CST = CSTIBSCBS.cst000 };
            ibsCbs.SetcClassTrib(1);

            if (comGIbsCbs)
            {
                ibsCbs.gIBSCBS = new gIBSCBS
                {
                    vBC = 1000m,
                    gIBSUF = new gIBSUF { pIBSUF = 0.1m, vIBSUF = 1m },
                    gIBSMun = new gIBSMun { pIBSMun = 0m, vIBSMun = 0m },
                    vIBS = 1m,
                    gCBS = new gCBS { pCBS = 0.9m, vCBS = 9m }
                };
            }

            if (comGTribSN)
            {
                ibsCbs.gTribSN = new gTribSN
                {
                    gIBSSN = new gIBSSN { pIBSSN = 1.2345m, vIBSSN = 12.3456m },
                    gCBSSN = new gCBSSN { pCBSSN = 0.5m, vCBSSN = 5m }
                };
            }

            return ibsCbs;
        }

        private static enderEmit CriarEnderEmit()
        {
            return new enderEmit
            {
                xLgr = "RUA TESTE",
                nro = "1",
                xBairro = "CENTRO",
                cMun = 3550308,
                xMun = "SAO PAULO",
                CEP = 1001000,
                UF = Estado.SP
            };
        }

        /// <summary>
        /// Valida o grupo IBSCBS contra o tipo TTribCTe do cteTiposBasico_v4.00.xsd versionado em CTe.AppTeste/schemas
        /// </summary>
        private static void AssertValidoTTribCTe(IBSCBS ibsCbs)
        {
            string xml;
            var erros = ValidarTTribCTe(ibsCbs, out xml);

            Assert.AreEqual(string.Empty, erros, xml);
        }

        private static string ValidarTTribCTe(IBSCBS ibsCbs, out string xml)
        {
            var pastaSchemas = LocalizarPastaSchemasCTe();
            var schemaTiposBasico = new Uri(Path.Combine(pastaSchemas, "cteTiposBasico_v4.00.xsd")).AbsoluteUri;

            var schemaEnvelope =
                "<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"" + NamespaceCTe + "\" " +
                "targetNamespace=\"" + NamespaceCTe + "\" elementFormDefault=\"qualified\">" +
                "<xs:include schemaLocation=\"" + schemaTiposBasico + "\"/>" +
                "<xs:element name=\"IBSCBS\" type=\"TTribCTe\"/>" +
                "</xs:schema>";

            var schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            using (var leitorSchema = XmlReader.Create(new StringReader(schemaEnvelope), new XmlReaderSettings(), new Uri(pastaSchemas + Path.DirectorySeparatorChar).AbsoluteUri))
            {
                schemas.Add(NamespaceCTe, leitorSchema);
            }

            var serializador = new XmlSerializer(typeof(IBSCBS), NamespaceCTe);
            using (var escritor = new StringWriter())
            {
                serializador.Serialize(escritor, ibsCbs);
                xml = escritor.ToString();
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
