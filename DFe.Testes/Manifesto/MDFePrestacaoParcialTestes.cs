using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using DFe.Classes.Assinatura;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using MDFe.Classes.Flags;
using MDFe.Classes.Informacoes;
using MDFe.Utils.Configuracoes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MDFeEletronico = MDFe.Classes.Informacoes.MDFe;
using VersaoServico = MDFe.Utils.Flags.VersaoServico;

namespace DFe.Testes.Manifesto
{
    /// <summary>
    /// Prestação parcial do CT-e Simplificado no MDF-e (NT 2024.002): indPrestacaoParcial e infNFePrestParcial em infCTe
    /// </summary>
    [TestClass]
    public class MDFePrestacaoParcialTestes
    {
        private const string ChaveMDFe = "35261211222333000181580010000000011100000010";
        private const string ChaveCTe1 = "35261211222333000181570010000000011100000017";
        private const string ChaveCTe2 = "35261211222333000181570010000000021100000022";
        private const string ChaveNFe1 = "35261211222333000181550010000000011100000010";
        private const string ChaveNFe2 = "35261211222333000181550010000000021100000025";
        private const string ChaveNFe3 = "35261211222333000181550010000000031100000030";
        private const string Base64Ficticio = "AAAAAAAAAAAAAAAAAAAAAAAAAAA=";

        /// <summary>
        /// XML gerado pela biblioteca antes de existirem os campos da prestação parcial.
        /// Só dhEmi é variável, porque leva o fuso da máquina
        /// </summary>
        private const string XmlSemPrestacaoParcial =
            "<MDFe xmlns=\"http://www.portalfiscal.inf.br/mdfe\"><infMDFe versao=\"3.00\" Id=\"MDFe35261211222333000181580010000000011100000010\">" +
            "<ide><cUF>35</cUF><tpAmb>2</tpAmb><tpEmit>1</tpEmit><mod>58</mod><serie>1</serie><nMDF>1</nMDF><cMDF>10000001</cMDF><cDV>0</cDV><modal>1</modal><dhEmi>{dhEmi}</dhEmi><tpEmis>1</tpEmis><procEmi>0</procEmi><verProc>1.0</verProc><UFIni>SP</UFIni><UFFim>PR</UFFim>" +
            "<infMunCarrega><cMunCarrega>3550308</cMunCarrega><xMunCarrega>SAO PAULO</xMunCarrega></infMunCarrega></ide>" +
            "<emit><CNPJ>11222333000181</CNPJ><IE>123456789</IE><xNome>EMITENTE TESTE</xNome>" +
            "<enderEmit><xLgr>RUA TESTE</xLgr><nro>100</nro><xBairro>CENTRO</xBairro><cMun>3550308</cMun><xMun>SAO PAULO</xMun><CEP>01001000</CEP><UF>SP</UF></enderEmit></emit>" +
            "<infModal versaoModal=\"3.00\"><rodo><infANTT><RNTRC>12345678</RNTRC></infANTT>" +
            "<veicTracao><placa>ABC1D23</placa><tara>8000</tara><condutor><xNome>CONDUTOR TESTE</xNome><CPF>11144477735</CPF></condutor><tpRod>01</tpRod><tpCar>02</tpCar><UF>SP</UF></veicTracao></rodo></infModal>" +
            "<infDoc><infMunDescarga><cMunDescarga>4106902</cMunDescarga><xMunDescarga>CURITIBA</xMunDescarga>" +
            "<infCTe><chCTe>35261211222333000181570010000000011100000017</chCTe></infCTe>" +
            "<infCTe><chCTe>35261211222333000181570010000000021100000022</chCTe>" +
            "<SegCodBarra>123456789012345678901234567890123456</SegCodBarra><indReentrega>1</indReentrega>" +
            "<infUnidTransp><tpUnidTransp>1</tpUnidTransp><idUnidTransp>ABC1D23</idUnidTransp></infUnidTransp>" +
            "<peri><nONU>1203</nONU><qTotProd>10</qTotProd></peri>" +
            "<infEntregaParcial><qtdTotal>10.0000</qtdTotal><qtdParcial>5.0000</qtdParcial></infEntregaParcial></infCTe>" +
            "<infNFe><chNFe>35261211222333000181550010000000031100000030</chNFe></infNFe></infMunDescarga></infDoc>" +
            "<tot><qCTe>2</qCTe><qNFe>1</qNFe><vCarga>1000.00</vCarga><cUnid>01</cUnid><qCarga>500.0000</qCarga></tot></infMDFe>" +
            "<infMDFeSupl><qrCodMDFe>https://dfe-portal.svrs.rs.gov.br/mdfe/qrCode?chMDFe=35261211222333000181580010000000011100000010&amp;tpAmb=2</qrCodMDFe></infMDFeSupl>" +
            "<Signature xmlns=\"http://www.w3.org/2000/09/xmldsig#\"><SignedInfo><CanonicalizationMethod Algorithm=\"http://www.w3.org/TR/2001/REC-xml-c14n-20010315\" />" +
            "<SignatureMethod Algorithm=\"http://www.w3.org/2000/09/xmldsig#rsa-sha1\" />" +
            "<Reference URI=\"#MDFe35261211222333000181580010000000011100000010\"><Transforms>" +
            "<Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\" />" +
            "<Transform Algorithm=\"http://www.w3.org/TR/2001/REC-xml-c14n-20010315\" /></Transforms>" +
            "<DigestMethod Algorithm=\"http://www.w3.org/2000/09/xmldsig#sha1\" /><DigestValue>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</DigestValue></Reference></SignedInfo>" +
            "<SignatureValue>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</SignatureValue><KeyInfo><X509Data><X509Certificate>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</X509Certificate></X509Data></KeyInfo></Signature></MDFe>";

        private static readonly XNamespace Ns = "http://www.portalfiscal.inf.br/mdfe";
        private static readonly Lazy<XmlSchemaSet> Schemas = new Lazy<XmlSchemaSet>(CarregarSchemas);

        private static VersaoServico _versaoAnterior;

        [ClassInitialize]
        public static void Inicializar(TestContext contexto)
        {
            // O formato de dhEmi depende da versão da configuração global
            _versaoAnterior = MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout;
            MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout = VersaoServico.Versao300;
        }

        [ClassCleanup]
        public static void Finalizar()
        {
            MDFeConfiguracao.Instancia.VersaoWebService.VersaoLayout = _versaoAnterior;
        }

        [TestMethod]
        public void MDFe_SemPrestacaoParcial_GeraOMesmoXmlDeAntes()
        {
            var mdfe = CriarMDFe();

            var xml = FuncoesXml.ClasseParaXmlString(mdfe);

            Assert.AreEqual(XmlSemPrestacaoParcial.Replace("{dhEmi}", mdfe.InfMDFe.Ide.ProxyDhEmi), xml);
            AssertValido(xml);
        }

        [TestMethod]
        public void MDFe_ListaDePrestacaoParcialVazia_GeraOMesmoXmlDeAntes()
        {
            var mdfe = CriarMDFe();
            foreach (var infCTe in mdfe.InfMDFe.InfDoc.InfMunDescarga.Single().InfCTe)
                infCTe.infNFePrestParcial = new List<infNFePrestParcial>();

            Assert.AreEqual(FuncoesXml.ClasseParaXmlString(CriarMDFe()), FuncoesXml.ClasseParaXmlString(mdfe));
        }

        [TestMethod]
        public void MDFe_ComPrestacaoParcial_ValidaNoSchema()
        {
            var mdfe = CriarMDFe();
            InformarPrestacaoParcial(CTeSimples(mdfe), ChaveNFe1, ChaveNFe2);

            var xml = FuncoesXml.ClasseParaXmlString(mdfe);

            AssertValido(xml);
            var infCTe = XElement.Parse(xml).Descendants(Ns + "infCTe").First();
            CollectionAssert.AreEqual(
                new[] { "chCTe", "indPrestacaoParcial", "infNFePrestParcial", "infNFePrestParcial" },
                NomesDosFilhos(infCTe));
            Assert.AreEqual("1", infCTe.Element(Ns + "indPrestacaoParcial").Value);
            CollectionAssert.AreEqual(
                new[] { ChaveNFe1, ChaveNFe2 },
                infCTe.Elements(Ns + "infNFePrestParcial").Select(e => e.Elements().Single()).Select(e =>
                {
                    Assert.AreEqual(Ns + "chNFe", e.Name);
                    return e.Value;
                }).ToArray());
        }

        [TestMethod]
        public void MDFe_ComTodosOsGruposDoCTe_SerializaNaOrdemDoSchema()
        {
            var mdfe = CriarMDFe();
            InformarPrestacaoParcial(CTeCompleto(mdfe), ChaveNFe1);

            var xml = FuncoesXml.ClasseParaXmlString(mdfe);

            AssertValido(xml);
            CollectionAssert.AreEqual(
                new[]
                {
                    "chCTe", "SegCodBarra", "indReentrega", "infUnidTransp", "peri", "infEntregaParcial",
                    "indPrestacaoParcial", "infNFePrestParcial"
                },
                NomesDosFilhos(XElement.Parse(xml).Descendants(Ns + "infCTe").Last()));
        }

        [TestMethod]
        public void MDFe_ComPrestacaoParcial_LeERegravaSemPerda()
        {
            var mdfe = CriarMDFe();
            InformarPrestacaoParcial(CTeSimples(mdfe), ChaveNFe1, ChaveNFe2);
            var xml = FuncoesXml.ClasseParaXmlString(mdfe);

            var lido = MDFeEletronico.LoadXmlString(xml);

            var infCTe = CTeSimples(lido);
            Assert.AreEqual((byte)1, infCTe.indPrestacaoParcial);
            CollectionAssert.AreEqual(new[] { ChaveNFe1, ChaveNFe2 }, infCTe.infNFePrestParcial.Select(n => n.chNFe).ToArray());
            Assert.IsNull(CTeCompleto(lido).indPrestacaoParcial);
            Assert.AreEqual(0, CTeCompleto(lido).infNFePrestParcial.Count);
            Assert.AreEqual(xml, FuncoesXml.ClasseParaXmlString(lido));
        }

        [TestMethod]
        public void MDFe_XmlDeAntes_LeERegravaSemPerda()
        {
            var xml = XmlSemPrestacaoParcial.Replace("{dhEmi}", CriarMDFe().InfMDFe.Ide.ProxyDhEmi);

            var lido = MDFeEletronico.LoadXmlString(xml);

            Assert.IsNull(CTeSimples(lido).indPrestacaoParcial);
            Assert.AreEqual(xml, FuncoesXml.ClasseParaXmlString(lido));
        }

        [TestMethod]
        public void MDFe_IndicadorSemNFe_RejeitadoNoSchema()
        {
            var mdfe = CriarMDFe();
            CTeSimples(mdfe).indPrestacaoParcial = 1;

            StringAssert.Contains(Validar(FuncoesXml.ClasseParaXmlString(mdfe)), "infNFePrestParcial");
        }

        [TestMethod]
        public void MDFe_NFeSemIndicador_RejeitadaNoSchema()
        {
            var mdfe = CriarMDFe();
            InformarPrestacaoParcial(CTeSimples(mdfe), ChaveNFe1);
            CTeSimples(mdfe).indPrestacaoParcial = null;

            StringAssert.Contains(Validar(FuncoesXml.ClasseParaXmlString(mdfe)), "indPrestacaoParcial");
        }

        [TestMethod]
        public void MDFe_IndicadorDiferenteDeUm_RejeitadoNoSchema()
        {
            var mdfe = CriarMDFe();
            InformarPrestacaoParcial(CTeSimples(mdfe), ChaveNFe1);
            CTeSimples(mdfe).indPrestacaoParcial = 0;

            StringAssert.Contains(Validar(FuncoesXml.ClasseParaXmlString(mdfe)), "indPrestacaoParcial");
        }

        private static MDFeInfCTe CTeSimples(MDFeEletronico mdfe)
        {
            return mdfe.InfMDFe.InfDoc.InfMunDescarga.Single().InfCTe.First();
        }

        private static MDFeInfCTe CTeCompleto(MDFeEletronico mdfe)
        {
            return mdfe.InfMDFe.InfDoc.InfMunDescarga.Single().InfCTe.Last();
        }

        private static void InformarPrestacaoParcial(MDFeInfCTe infCTe, params string[] chavesNFe)
        {
            infCTe.indPrestacaoParcial = 1;
            infCTe.infNFePrestParcial = chavesNFe.Select(c => new infNFePrestParcial { chNFe = c }).ToList();
        }

        /// <summary>
        /// MDF-e rodoviário com um CT-e só com a chave, um CT-e com todos os grupos opcionais que já existiam e uma NF-e
        /// </summary>
        private static MDFeEletronico CriarMDFe()
        {
            return new MDFeEletronico
            {
                InfMDFe = new MDFeInfMDFe
                {
                    Versao = VersaoServico.Versao300,
                    Id = "MDFe" + ChaveMDFe,
                    Ide = new MDFeIde
                    {
                        CUF = Estado.SP,
                        TpAmb = TipoAmbiente.Homologacao,
                        TpEmit = MDFeTipoEmitente.PrestadorServicoDeTransporte,
                        Mod = ModeloDocumento.MDFe,
                        Serie = 1,
                        NMDF = 1,
                        CMDF = 10000001,
                        CDV = 0,
                        Modal = MDFeModal.Rodoviario,
                        DhEmi = new DateTime(2026, 12, 22, 10, 0, 0),
                        TpEmis = MDFeTipoEmissao.Normal,
                        ProcEmi = MDFeIdentificacaoProcessoEmissao.EmissaoComAplicativoContribuinte,
                        VerProc = "1.0",
                        UFIni = Estado.SP,
                        UFFim = Estado.PR,
                        InfMunCarrega = new List<MDFeInfMunCarrega>
                        {
                            new MDFeInfMunCarrega { CMunCarrega = "3550308", XMunCarrega = "SAO PAULO" }
                        }
                    },
                    Emit = new MDFeEmit
                    {
                        CNPJ = "11222333000181",
                        IE = "123456789",
                        XNome = "EMITENTE TESTE",
                        EnderEmit = new MDFeEnderEmit
                        {
                            XLgr = "RUA TESTE",
                            Nro = "100",
                            XBairro = "CENTRO",
                            CMun = 3550308,
                            XMun = "SAO PAULO",
                            CEP = 1001000,
                            UF = Estado.SP
                        }
                    },
                    InfModal = new MDFeInfModal
                    {
                        VersaoModal = MDFeVersaoModal.Versao300,
                        Modal = new MDFeRodo
                        {
                            infANTT = new MDFeInfANTT { RNTRC = "12345678" },
                            VeicTracao = new MDFeVeicTracao
                            {
                                Placa = "ABC1D23",
                                Tara = 8000,
                                Condutor = new List<MDFeCondutor> { new MDFeCondutor { XNome = "CONDUTOR TESTE", CPF = "11144477735" } },
                                TpRod = MDFeTpRod.Truck,
                                TpCar = MDFeTpCar.FechadaBau,
                                UF = Estado.SP
                            }
                        }
                    },
                    InfDoc = new MDFeInfDoc
                    {
                        InfMunDescarga = new List<MDFeInfMunDescarga>
                        {
                            new MDFeInfMunDescarga
                            {
                                CMunDescarga = "4106902",
                                XMunDescarga = "CURITIBA",
                                InfCTe = new List<MDFeInfCTe>
                                {
                                    new MDFeInfCTe { ChCTe = ChaveCTe1 },
                                    new MDFeInfCTe
                                    {
                                        ChCTe = ChaveCTe2,
                                        SegCodBarra = "123456789012345678901234567890123456",
                                        IndReentrega = 1,
                                        InfUnidTransps = new List<MDFeInfUnidTransp>
                                        {
                                            new MDFeInfUnidTransp { TpUnidTransp = MDFeTpUnidTransp.RodoviarioTracao, IdUnidTransp = "ABC1D23" }
                                        },
                                        Peri = new List<MDFePeri> { new MDFePeri { NONU = "1203", QTotProd = "10" } },
                                        infEntregaParcial = new infEntregaParcial { qtdTotal = 10.0000m, qtdParcial = 5.0000m }
                                    }
                                },
                                InfNFe = new List<MDFeInfNFe> { new MDFeInfNFe { ChNFe = ChaveNFe3 } }
                            }
                        }
                    },
                    Tot = new MDFeTot { QCTe = 2, QNFe = 1, vCarga = 1000.00m, CUnid = MDFeCUnid.KG, QCarga = 500.0000m }
                },
                infMDFeSupl = new infMDFeSupl
                {
                    qrCodMDFe = "https://dfe-portal.svrs.rs.gov.br/mdfe/qrCode?chMDFe=" + ChaveMDFe + "&tpAmb=2"
                },
                Signature = CriarAssinatura("MDFe" + ChaveMDFe)
            };
        }

        /// <summary>
        /// Assinatura fictícia: tem a estrutura exigida pelo schema, mas não é criptograficamente válida
        /// </summary>
        private static Signature CriarAssinatura(string id)
        {
            return new Signature
            {
                SignedInfo = new SignedInfo
                {
                    CanonicalizationMethod = new CanonicalizationMethod { Algorithm = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315" },
                    SignatureMethod = new SignatureMethod { Algorithm = "http://www.w3.org/2000/09/xmldsig#rsa-sha1" },
                    Reference = new Reference
                    {
                        URI = "#" + id,
                        Transforms = new List<Transform>
                        {
                            new Transform { Algorithm = "http://www.w3.org/2000/09/xmldsig#enveloped-signature" },
                            new Transform { Algorithm = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315" }
                        },
                        DigestMethod = new DigestMethod { Algorithm = "http://www.w3.org/2000/09/xmldsig#sha1" },
                        DigestValue = Base64Ficticio
                    }
                },
                SignatureValue = Base64Ficticio,
                KeyInfo = new KeyInfo { X509Data = new X509Data { X509Certificate = Base64Ficticio } }
            };
        }

        private static string[] NomesDosFilhos(XElement elemento)
        {
            return elemento.Elements().Select(e => e.Name.LocalName).ToArray();
        }

        private static void AssertValido(string xml)
        {
            var erros = Validar(xml);
            Assert.AreEqual(string.Empty, erros, erros + xml);
        }

        private static string Validar(string xml)
        {
            var erros = new StringBuilder();
            var configuracao = new XmlReaderSettings { ValidationType = ValidationType.Schema, Schemas = Schemas.Value };
            configuracao.ValidationEventHandler += (sender, args) => erros.AppendLine(args.Message);

            using (var leitor = XmlReader.Create(new StringReader(xml), configuracao))
            {
                while (leitor.Read())
                {
                }
            }

            return erros.ToString();
        }

        private static XmlSchemaSet CarregarSchemas()
        {
            var schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            schemas.Add(Ns.NamespaceName, new Uri(Path.Combine(LocalizarPastaSchemas(), "mdfe_v3.00.xsd")).AbsoluteUri);
            schemas.Compile();

            return schemas;
        }

        private static string LocalizarPastaSchemas()
        {
            var pasta = new DirectoryInfo(AppContext.BaseDirectory);
            while (pasta != null)
            {
                var candidata = Path.Combine(pasta.FullName, "MDFe.AppTeste", "Schemas");
                if (Directory.Exists(candidata))
                    return candidata;
                pasta = pasta.Parent;
            }

            throw new DirectoryNotFoundException("Pasta MDFe.AppTeste/Schemas não encontrada a partir de " + AppContext.BaseDirectory);
        }
    }
}
