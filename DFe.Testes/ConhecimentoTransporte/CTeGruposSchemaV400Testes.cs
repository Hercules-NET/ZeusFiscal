using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Emitente;
using CTe.Classes.Informacoes.Impostos.IBSCBS;
using CTe.Classes.Informacoes.Impostos.ICMS;
using CTe.Classes.Informacoes.Impostos.Tributacao;
using CTe.Classes.Informacoes.infCTeNormal.infModals;
using CTe.Classes.Informacoes.infCTeNormal.infModals.aereos;
using CTe.Classes.Informacoes.infCTeNormal.infModals.rodoviario;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Protocolo;
using CTe.CTeOSDocumento.CTe.Classes.Informacoes.Emitente;
using DFe.Classes.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DFe.Testes.ConhecimentoTransporte
{
    /// <summary>
    /// Grupos do CT-e e do CT-e OS comparados com a posição que ocupam nos schemas v4.00: emit, IBSCBS, ICMS, protCTe e modais
    /// </summary>
    [TestClass]
    public class CTeGruposSchemaV400Testes
    {
        private const string NamespaceCTe = "http://www.portalfiscal.inf.br/cte";
        private const string NamespaceAssinatura = "http://www.w3.org/2000/09/xmldsig#";
        private const string Cnpj = "11222333000181";
        private const string ChaveCTe = "35261211222333000181570010000001231123456788";
        private const string Base64Ficticio = "AAAAAAAAAAAAAAAAAAAAAAAAAAA=";

        private static readonly XNamespace Ns = NamespaceCTe;
        private static readonly Lazy<XmlSchemaSet> SchemaCTe = new Lazy<XmlSchemaSet>(() => CarregarSchema("cteTiposBasico_v4.00.xsd"));

        [TestMethod]
        public void IBSCBS_ComTodosOsGrupos_ValidaNoSchemaDoCTeEDoCTeOS()
        {
            var ibsCbs = CriarIbsCbs();

            var xml = Serializar(ibsCbs);

            AssertValidoNoTipo(xml, "TCTe", "infCte", "imp", "IBSCBS");
            AssertValidoNoTipo(xml, "TCTeOS", "infCte", "imp", "IBSCBS");
            CollectionAssert.AreEqual(new[] { "CST", "cClassTrib", "indDoacao", "gIBSCBS", "gTribSN", "gEstornoCred" }, Filhos(xml));
            CollectionAssert.AreEqual(
                new[] { "pCBS", "gDif", "gDevTrib", "gRed", "gALCZFMCBS", "vCBS" },
                Filhos(xml.Descendants(Ns + "gCBS").Single()));
            Assert.AreEqual("50.0000", xml.Descendants(Ns + "pDevTrib").First().Value);
        }

        [TestMethod]
        public void IBSCBS_RoundTrip_PreservaTodosOsGrupos()
        {
            AssertRoundTrip<IBSCBS>(Serializar(CriarIbsCbs()));
        }

        [TestMethod]
        public void IBSCBS_SemOsGruposOpcionais_NaoSerializaAsTags()
        {
            var ibsCbs = CriarIbsCbs();
            ibsCbs.gEstornoCred = null;
            ibsCbs.gIBSCBS.gCBS.gALCZFMCBS = null;
            ibsCbs.gIBSCBS.gCBS.gDevTrib.pDevTrib = null;

            var xml = Serializar(ibsCbs);

            AssertValidoNoTipo(xml, "TCTe", "infCte", "imp", "IBSCBS");
            Assert.AreEqual(0, xml.Descendants(Ns + "gEstornoCred").Count());
            Assert.AreEqual(0, xml.Descendants(Ns + "gALCZFMCBS").Count());
            CollectionAssert.AreEqual(new[] { "vDevTrib" }, Filhos(xml.Descendants(Ns + "gCBS").Single().Element(Ns + "gDevTrib")));
        }

        [TestMethod]
        public void GIBSCBS_GEstornoCredObsoleto_NaoGeraXmlInvalido()
        {
            var ibsCbs = CriarIbsCbs();
            ibsCbs.gEstornoCred = null;
#pragma warning disable 618
            ibsCbs.gIBSCBS.gEstornoCred = new gEstornoCred { vIBSEstCred = 1m, vCBSEstCred = 1m };
#pragma warning restore 618

            var xml = Serializar(ibsCbs);

            AssertValidoNoTipo(xml, "TCTe", "infCte", "imp", "IBSCBS");
            Assert.AreEqual(0, xml.Descendants(Ns + "gEstornoCred").Count());
        }

        [TestMethod]
        public void ICMS_PrevistoPagtoAntecipado_ValidaNoSchemaMesmoComZero()
        {
            foreach (var valor in new[] { 0m, 120.5m })
            {
                var xml = Serializar(new ICMS { TipoICMS = new gICMSPrevistoPagtoAntecip { vICMSPrevisto = valor } });

                AssertValidoNoTipo(xml, "TCTe", "infCte", "imp", "ICMS");
                AssertValidoNoTipo(xml, "TCTeOS", "infCte", "imp", "ICMS");
                Assert.AreEqual(1, xml.Descendants(Ns + "vICMSPrevisto").Count());
                AssertRoundTrip<ICMS>(xml);
            }
        }

        [TestMethod]
        public void Emit_ComCPF_ValidaNoSchema()
        {
            var emitente = CriarEmit();
            emitente.CNPJ = null;
            emitente.CPF = "11144477735";

            var xml = Serializar(emitente);

            AssertValidoNoTipo(xml, "TCTe", "infCte", "emit");
            Assert.AreEqual("CPF", Filhos(xml).First());
            AssertRoundTrip<emit>(xml);
        }

        [TestMethod]
        public void Emit_ComDocumentoVazio_SerializaSomenteOPreenchido()
        {
            var comCpf = CriarEmit();
            comCpf.CNPJ = "";
            comCpf.CPF = "11144477735";
            var comCnpj = CriarEmit();
            comCnpj.CPF = "";

            var xmlCpf = Serializar(comCpf);
            var xmlCnpj = Serializar(comCnpj);

            AssertValidoNoTipo(xmlCpf, "TCTe", "infCte", "emit");
            AssertValidoNoTipo(xmlCnpj, "TCTe", "infCte", "emit");
            CollectionAssert.AreEqual(new[] { "CPF", "IE", "xNome", "enderEmit", "CRT" }, Filhos(xmlCpf));
            Assert.AreEqual(Serializar(CriarEmit()).ToString(), xmlCnpj.ToString());
        }

        [TestMethod]
        public void Emit_ComISUFEmit_ValidaNoSchema()
        {
            var emitente = CriarEmit();
            emitente.ISUFEmit = "12345678";
            emitente.tpRegimeIBSCBS = 2;

            var xml = Serializar(emitente);

            AssertValidoNoTipo(xml, "TCTe", "infCte", "emit");
            CollectionAssert.AreEqual(
                new[] { "CNPJ", "IE", "xNome", "enderEmit", "CRT", "ISUFEmit", "tpRegimeIBSCBS" },
                Filhos(xml));
        }

        [TestMethod]
        public void Emit_SemCPFESemISUFEmit_NaoSerializaAsTags()
        {
            var xml = Serializar(CriarEmit());

            AssertValidoNoTipo(xml, "TCTe", "infCte", "emit");
            CollectionAssert.AreEqual(new[] { "CNPJ", "IE", "xNome", "enderEmit", "CRT" }, Filhos(xml));
        }

        [TestMethod]
        public void Emit_ComCNPJECPF_RejeitadoNoSchema()
        {
            var emitente = CriarEmit();
            emitente.CPF = "11144477735";

            StringAssert.Contains(ValidarNoTipo(Serializar(emitente), "TCTe", "infCte", "emit"), "CPF");
        }

        [TestMethod]
        public void EmitOs_ComISUFEmit_ValidaNoSchemaDoCTeOS()
        {
            var emitente = new emitOs
            {
                CNPJ = Cnpj,
                IE = "123456789",
                xNome = "EMITENTE TESTE",
                enderEmit = CriarEnderEmit(),
                CRT = CRT.RegimeNormal,
                ISUFEmit = "12345678",
                tpRegimeIBSCBS = 2
            };

            var xml = Serializar(emitente, "emit");

            AssertValidoNoTipo(xml, "TCTeOS", "infCte", "emit");

            emitente.ISUFEmit = null;
            Assert.IsNull(Serializar(emitente, "emit").Element(Ns + "ISUFEmit"));
        }

        [TestMethod]
        public void ProtCTe_ComIdInfFiscoESignature_PreservaNaPosicaoDoSchema()
        {
            var xml = XElement.Parse(
                "<protCTe versao=\"4.00\" xmlns=\"" + NamespaceCTe + "\">" +
                "<infProt Id=\"CTe135260000000001\">" +
                "<tpAmb>2</tpAmb><verAplic>TESTE</verAplic><chCTe>" + ChaveCTe + "</chCTe>" +
                "<dhRecbto>2026-12-15T10:31:00-03:00</dhRecbto><nProt>135260000000001</nProt>" +
                "<digVal>" + Base64Ficticio + "</digVal><cStat>100</cStat><xMotivo>Autorizado o uso do CT-e</xMotivo>" +
                "</infProt>" +
                "<infFisco><cMsg>200</cMsg><xMsg>MENSAGEM DO FISCO</xMsg></infFisco>" +
                "<Signature xmlns=\"" + NamespaceAssinatura + "\"><SignedInfo>" +
                "<CanonicalizationMethod Algorithm=\"http://www.w3.org/TR/2001/REC-xml-c14n-20010315\"/>" +
                "<SignatureMethod Algorithm=\"http://www.w3.org/2000/09/xmldsig#rsa-sha1\"/>" +
                "<Reference URI=\"#CTe135260000000001\"><Transforms>" +
                "<Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\"/>" +
                "<Transform Algorithm=\"http://www.w3.org/TR/2001/REC-xml-c14n-20010315\"/>" +
                "</Transforms><DigestMethod Algorithm=\"http://www.w3.org/2000/09/xmldsig#sha1\"/>" +
                "<DigestValue>" + Base64Ficticio + "</DigestValue></Reference></SignedInfo>" +
                "<SignatureValue>" + Base64Ficticio + "</SignatureValue>" +
                "<KeyInfo><X509Data><X509Certificate>" + Base64Ficticio + "</X509Certificate></X509Data></KeyInfo></Signature>" +
                "</protCTe>");

            AssertValidoNoTipo(xml, "TRetCTe", "protCTe");
            AssertValidoNoTipo(xml, "TRetCTeOS", "protCTe");
            AssertRoundTrip<protCTe>(xml);

            var protocolo = Desserializar<protCTe>(xml);
            Assert.AreEqual("CTe135260000000001", protocolo.infProt.Id);
            Assert.AreEqual(200, protocolo.infFisco.cMsg);
            Assert.AreEqual("MENSAGEM DO FISCO", protocolo.infFisco.xMsg);
            Assert.AreEqual(Base64Ficticio, protocolo.Signature.SignatureValue);
        }

        [TestMethod]
        public void ProtCTe_SemDadosOpcionais_NaoSerializaAsTags()
        {
            var protocolo = CriarProtocolo();

            var xml = Serializar(protocolo);

            AssertValidoNoTipo(xml, "TRetCTe", "protCTe");
            CollectionAssert.AreEqual(new[] { "infProt" }, Filhos(xml));
            Assert.IsNull(xml.Element(Ns + "infProt").Attribute("Id"));
        }

        [TestMethod]
        public void InfProt_MembrosObsoletos_NaoGeramXmlInvalido()
        {
            var protocolo = CriarProtocolo();
#pragma warning disable 618
            protocolo.infProt.infFisco = new infFisco { cMsg = 200, xMsg = "MENSAGEM" };
            protocolo.infProt.Signature = new DFe.Classes.Assinatura.Signature();
#pragma warning restore 618

            AssertValidoNoTipo(Serializar(protocolo), "TRetCTe", "protCTe");
        }

        [TestMethod]
        public void Rodo_ComOcc_ValidaNoSchemaDoModal()
        {
            var modalRodoviario = new rodo
            {
                RNTRC = "12345678",
                occ = new List<occ>
                {
                    new occ
                    {
                        serie = "1",
                        nOcc = 10,
                        dEmi = new DateTime(2026, 12, 10),
                        emiOcc = new emiOcc { CNPJ = Cnpj, cInt = "A1", IE = "123456789", UF = Estado.SP, fone = "1130000000" }
                    },
                    new occ
                    {
                        nOcc = 11,
                        dEmi = new DateTime(2026, 12, 11),
                        emiOcc = new emiOcc { CNPJ = Cnpj, IE = "123456789", UF = Estado.RJ }
                    }
                }
            };

            var xml = Serializar(modalRodoviario);

            AssertValidoNoModal(xml, "cteModalRodoviario_v4.00.xsd");
            CollectionAssert.AreEqual(new[] { "RNTRC", "occ", "occ" }, Filhos(xml));
            CollectionAssert.AreEqual(new[] { "SP", "RJ" }, xml.Descendants(Ns + "UF").Select(e => e.Value).ToArray());
            AssertRoundTrip<rodo>(xml);
        }

        [TestMethod]
        public void Aereo_Completo_ValidaNoSchemaDoModal()
        {
            var modalAereo = new aereo
            {
                nMinu = "123456789",
                nOCA = "12345678901",
                dPrevAereo = new DateTime(2026, 12, 20),
                natCarga = new natCarga { xDime = "10X20X30", cInfManu = new List<string> { "01", "99" } },
                tarifa = new tarifa { CL = CL.TarifaGeral, cTar = "1", vTar = 10.5m },
                peri = new List<aereoPeri>
                {
                    new aereoPeri { nONU = "1234", qTotEmb = "2 CAIXAS", infTotAP = new infTotAP { qTotProd = 5m, uniAP = uniAP.KG } }
                }
            };

            var xml = Serializar(modalAereo);

            AssertValidoNoModal(xml, "cteModalAereo_v4.00.xsd");
            CollectionAssert.AreEqual(new[] { "01", "99" }, xml.Descendants(Ns + "cInfManu").Select(e => e.Value).ToArray());
            AssertRoundTrip<aereo>(xml);
            Assert.AreEqual(new DateTime(2026, 12, 20), Desserializar<aereo>(xml).dPrevAereo);
        }

        [TestMethod]
        public void Aquav_Completo_ValidaNoSchemaDoModal()
        {
            var modalAquaviario = CriarAquav();

            var xml = Serializar(modalAquaviario);

            AssertValidoNoModal(xml, "cteModalAquaviario_v4.00.xsd");
            CollectionAssert.AreEqual(
                new[] { "vPrest", "vAFRMM", "xNavio", "balsa", "nViag", "direc", "irin", "detCont", "tpNav" },
                Filhos(xml));
            AssertRoundTrip<aquav>(xml);
        }

        /// <summary>
        /// No leiaute 2.00 o tpNav vinha antes do irin. A leitura não depende da ordem dos elementos
        /// </summary>
        [TestMethod]
        public void Aquav_TpNavNaPosicaoDoLeiaute200_ContinuaSendoLido()
        {
            var xml = Serializar(CriarAquav());
            var tpNavegacao = xml.Element(Ns + "tpNav");
            tpNavegacao.Remove();
            xml.Element(Ns + "irin").AddBeforeSelf(tpNavegacao);

            var lido = Desserializar<aquav>(xml);

            Assert.AreEqual(tpNav.Cabotagem, lido.tpNav);
            Assert.AreEqual("IRIN1", lido.irin);
            Assert.AreEqual(1, lido.detcont.Count);
        }

        private static IBSCBS CriarIbsCbs()
        {
            var ibsCbs = new IBSCBS
            {
                CST = CSTIBSCBS.cst000,
                indDoacao = 1,
                gIBSCBS = new gIBSCBS
                {
                    vBC = 1000m,
                    gIBSUF = new gIBSUF { pIBSUF = 0.1m, gDif = CriarDif(), gDevTrib = CriarDevTrib(), gRed = CriarRed(), vIBSUF = 1m },
                    gIBSMun = new gIBSMun { pIBSMun = 0m, gDif = CriarDif(), gDevTrib = CriarDevTrib(), gRed = CriarRed(), vIBSMun = 0m },
                    vIBS = 1m,
                    gCBS = new gCBS
                    {
                        pCBS = 0.9m,
                        gDif = CriarDif(),
                        gDevTrib = CriarDevTrib(),
                        gRed = CriarRed(),
                        gALCZFMCBS = new gALCZFMCBS { pAliqEfetRegCBS = 0.9m, vTribRegCBS = 9m },
                        vCBS = 9m
                    },
                    gTribRegular = new gTribRegular
                    {
                        CSTReg = CSTIBSCBS.cst000,
                        cClassTribReg = "000001",
                        pAliqEfetRegIBSUF = 0.1m,
                        vTribRegIBSUF = 1m,
                        pAliqEfetRegIBSMun = 0m,
                        vTribRegIBSMun = 0m,
                        pAliqEfetRegCBS = 0.9m,
                        vTribRegCBS = 9m
                    },
                    gTribCompraGov = new gTribCompraGov
                    {
                        pAliqIBSUF = 0.1m,
                        vTribIBSUF = 1m,
                        pAliqIBSMun = 0m,
                        vTribIBSMun = 0m,
                        pAliqCBS = 0.9m,
                        vTribCBS = 9m
                    }
                },
                gTribSN = new gTribSN
                {
                    gIBSSN = new gIBSSN { pIBSSN = 0.1m, vIBSSN = 1m },
                    gCBSSN = new gCBSSN { pCBSSN = 0.9m, vCBSSN = 9m }
                },
                gEstornoCred = new gEstornoCred { vIBSEstCred = 0.5m, vCBSEstCred = 0.25m }
            };
            ibsCbs.SetcClassTrib(1);

            return ibsCbs;
        }

        private static gDif CriarDif()
        {
            return new gDif { pDif = 10m, vDif = 0.1m };
        }

        private static gDevTrib CriarDevTrib()
        {
            return new gDevTrib { pDevTrib = 50m, vDevTrib = 0.05m };
        }

        private static gRed CriarRed()
        {
            return new gRed { pRedAliq = 60m, pAliqEfet = 0.04m };
        }

        private static emit CriarEmit()
        {
            return new emit
            {
                CNPJ = Cnpj,
                IE = "123456789",
                xNome = "EMITENTE TESTE",
                enderEmit = CriarEnderEmit(),
                CRT = CRT.RegimeNormal
            };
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

        private static protCTe CriarProtocolo()
        {
            return new protCTe
            {
                versao = CTe.Classes.Servicos.Tipos.versao.ve400,
                infProt = new infProt
                {
                    tpAmb = DFe.Classes.Flags.TipoAmbiente.Homologacao,
                    verAplic = "TESTE",
                    chCTe = ChaveCTe,
                    dhRecbto = new DateTimeOffset(2026, 12, 15, 10, 31, 0, TimeSpan.FromHours(-3)),
                    cStat = 215,
                    xMotivo = "Rejeicao: Falha no schema XML"
                }
            };
        }

        private static aquav CriarAquav()
        {
            return new aquav
            {
                vPrest = 1000m,
                vAFRMM = 80m,
                xNavio = "NAVIO TESTE",
                balsa = new List<balsa> { new balsa { xBalsa = "BALSA 1" } },
                nViag = "12",
                direc = "N",
                irin = "IRIN1",
                detcont = new List<detCont>
                {
                    new detCont
                    {
                        nCont = "ABCD1234567",
                        lacre = new List<lacre> { new lacre { nLacre = "123" } },
                        infDoc = new List<infDocAquav>
                        {
                            new infDocAquav { infNFe = new List<infNFeAquav> { new infNFeAquav { chave = ChaveCTe, unidRat = 10.5m } } }
                        }
                    }
                },
                tpNav = tpNav.Cabotagem
            };
        }

        private static string[] Filhos(XElement elemento)
        {
            return elemento.Elements().Select(e => e.Name.LocalName).ToArray();
        }

        private static XElement Serializar<T>(T objeto, string raiz = null)
        {
            var serializador = raiz == null
                ? new XmlSerializer(typeof(T), NamespaceCTe)
                : new XmlSerializer(typeof(T), null, null, new XmlRootAttribute(raiz) { Namespace = NamespaceCTe }, NamespaceCTe);
            using (var escritor = new StringWriter())
            {
                serializador.Serialize(escritor, objeto);
                return XElement.Parse(escritor.ToString());
            }
        }

        private static T Desserializar<T>(XElement xml)
        {
            using (var leitor = xml.CreateReader())
                return (T)new XmlSerializer(typeof(T), NamespaceCTe).Deserialize(leitor);
        }

        private static void AssertRoundTrip<T>(XElement xml)
        {
            var gerado = Serializar(Desserializar<T>(xml));

            Assert.IsTrue(XNode.DeepEquals(SemDeclaracaoDeNamespace(xml), SemDeclaracaoDeNamespace(gerado)), xml + Environment.NewLine + gerado);
        }

        /// <summary>
        /// Copia o elemento sem os atributos xmlns, que variam conforme o serializador e não fazem parte do conteúdo
        /// </summary>
        private static XElement SemDeclaracaoDeNamespace(XElement elemento)
        {
            var copia = new XElement(elemento);
            copia.DescendantsAndSelf().Attributes().Where(a => a.IsNamespaceDeclaration).Remove();
            return copia;
        }

        private static void AssertValidoNoTipo(XElement xml, string tipo, params string[] caminho)
        {
            var erros = ValidarNoTipo(xml, tipo, caminho);

            Assert.AreEqual(string.Empty, erros, erros + xml);
        }

        /// <summary>
        /// Valida o fragmento contra o elemento localizado a partir de um tipo global do cteTiposBasico_v4.00.xsd.
        /// Ex.: TCTe, infCte, emit
        /// </summary>
        private static string ValidarNoTipo(XElement xml, string tipo, params string[] caminho)
        {
            var tipoAtual = (XmlSchemaType)SchemaCTe.Value.GlobalTypes[new XmlQualifiedName(tipo, NamespaceCTe)];
            XmlSchemaElement elemento = null;
            foreach (var nome in caminho)
            {
                elemento = Elementos(((XmlSchemaComplexType)tipoAtual).ContentTypeParticle).First(e => e.QualifiedName.Name == nome);
                tipoAtual = elemento.ElementSchemaType;
            }

            var erros = new StringBuilder();
            new XElement(xml).Validate(elemento, SchemaCTe.Value, (sender, args) => erros.AppendLine(args.Message));

            return erros.ToString();
        }

        private static IEnumerable<XmlSchemaElement> Elementos(XmlSchemaParticle particula)
        {
            var elemento = particula as XmlSchemaElement;
            if (elemento != null)
                return new[] { elemento };

            var grupo = particula as XmlSchemaGroupBase;
            return grupo == null
                ? Enumerable.Empty<XmlSchemaElement>()
                : grupo.Items.Cast<XmlSchemaParticle>().SelectMany(Elementos);
        }

        private static void AssertValidoNoModal(XElement xml, string arquivo)
        {
            var erros = new StringBuilder();
            new XDocument(xml).Validate(CarregarSchema(arquivo), (sender, args) => erros.AppendLine(args.Message));

            Assert.AreEqual(string.Empty, erros.ToString(), erros.ToString() + xml);
        }

        private static XmlSchemaSet CarregarSchema(string arquivo)
        {
            var schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            schemas.Add(NamespaceCTe, new Uri(Path.Combine(LocalizarPastaSchemasCTe(), arquivo)).AbsoluteUri);
            schemas.Compile();

            return schemas;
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
