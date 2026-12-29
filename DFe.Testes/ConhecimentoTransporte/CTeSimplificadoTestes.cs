using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using CTe.Classes.Informacoes;
using CTe.Classes.Informacoes.Complemento;
using CTe.Classes.Informacoes.Emitente;
using CTe.Classes.Informacoes.Identificacao;
using CTe.Classes.Informacoes.Impostos;
using CTe.Classes.Informacoes.Impostos.IBSCBS;
using CTe.Classes.Informacoes.Impostos.ICMS;
using CTe.Classes.Informacoes.Impostos.ICMS.Tipos;
using CTe.Classes.Informacoes.Impostos.Tributacao;
using CTe.Classes.Informacoes.infCTeNormal;
using CTe.Classes.Informacoes.infCTeNormal.cobrancas;
using CTe.Classes.Informacoes.infCTeNormal.infCargas;
using CTe.Classes.Informacoes.infCTeNormal.infDocumentos;
using CTe.Classes.Informacoes.infCTeNormal.infModals;
using CTe.Classes.Informacoes.infCTeNormal.infModals.aereos;
using CTe.Classes.Informacoes.infCTeNormal.infModals.rodoviario;
using CTe.Classes.Informacoes.infRespTec;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Informacoes.Valores;
using CTe.Classes.Protocolo;
using CTe.Classes.Servicos.Tipos;
using CTe.CTeSimplificado;
using CTe.CTeSimplificado.Informacoes;
using CTe.CTeSimplificado.Informacoes.Detalhe;
using CTe.CTeSimplificado.Informacoes.Identificacao;
using CTe.CTeSimplificado.Informacoes.Impostos;
using CTe.CTeSimplificado.Informacoes.Pagamento;
using CTe.CTeSimplificado.Informacoes.Tomador;
using CTe.CTeSimplificado.Informacoes.Total;
using CTe.CTeSimplificado.Retorno;
using DFe.Classes.Assinatura;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Comp = CTe.Classes.Informacoes.Valores.Comp;

namespace DFe.Testes.ConhecimentoTransporte
{
    /// <summary>
    /// CT-e Simplificado (modelo 57, tpCTe 5 e 6) validado contra os schemas cteSimp, procCTeSimp e retCTeSimp v4.00
    /// </summary>
    [TestClass]
    public class CTeSimplificadoTestes
    {
        private const string NamespaceCTe = "http://www.portalfiscal.inf.br/cte";
        private const string CnpjEmitente = "11222333000181";
        private const string Base64Ficticio = "AAAAAAAAAAAAAAAAAAAAAAAAAAA=";

        private static readonly XNamespace Ns = NamespaceCTe;
        private static readonly DateTimeOffset DataEmissao = new DateTimeOffset(2026, 12, 15, 10, 30, 0, TimeSpan.FromHours(-3));
        private static readonly Lazy<XmlSchemaSet> Schemas = new Lazy<XmlSchemaSet>(
            () => CarregarSchemas("cteSimp_v4.00.xsd", "procCTeSimp_v4.00.xsd", "retCTeSimp_v4.00.xsd"));

        [TestMethod]
        public void CTeSimp_CompletoComInfNFe_ValidaNoSchema()
        {
            var xml = AssertValido(CriarCompleto());

            CollectionAssert.AreEqual(
                new[]
                {
                    "ide", "compl", "emit", "toma", "infCarga", "det", "infModal", "cobr", "imp", "pgtoVinc", "total",
                    "autXML", "autXML", "infRespTec"
                },
                NomesDosFilhos(xml.Element(Ns + "infCte")));
        }

        [TestMethod]
        public void CTeSimp_Minimo_ValidaNoSchemaESemCamposOpcionais()
        {
            var xml = AssertValido(CriarMinimo());

            CollectionAssert.AreEqual(new[] { "infCte", "Signature" }, NomesDosFilhos(xml));

            var infCte = xml.Element(Ns + "infCte");
            CollectionAssert.AreEqual(
                new[] { "ide", "emit", "toma", "infCarga", "det", "infModal", "imp", "total" },
                NomesDosFilhos(infCte));
            CollectionAssert.AreEqual(
                new[]
                {
                    "cUF", "cCT", "CFOP", "natOp", "mod", "serie", "nCT", "dhEmi", "tpImp", "tpEmis", "cDV", "tpAmb", "tpCTe",
                    "procEmi", "verProc", "cMunEnv", "xMunEnv", "UFEnv", "modal", "tpServ", "UFIni", "UFFim", "retira"
                },
                NomesDosFilhos(infCte.Element(Ns + "ide")));
            CollectionAssert.AreEqual(
                new[] { "toma", "indIEToma", "CNPJ", "xNome", "enderToma" },
                NomesDosFilhos(infCte.Element(Ns + "toma")));
            CollectionAssert.AreEqual(
                new[] { "vCarga", "proPred", "infQ" },
                NomesDosFilhos(infCte.Element(Ns + "infCarga")));
            CollectionAssert.AreEqual(
                new[] { "cMunIni", "xMunIni", "cMunFim", "xMunFim", "vPrest", "vRec", "infNFe" },
                NomesDosFilhos(infCte.Element(Ns + "det")));
            CollectionAssert.AreEqual(new[] { "chNFe" }, NomesDosFilhos(infCte.Element(Ns + "det").Element(Ns + "infNFe")));
            CollectionAssert.AreEqual(new[] { "ICMS" }, NomesDosFilhos(infCte.Element(Ns + "imp")));
            CollectionAssert.AreEqual(new[] { "vTPrest", "vTRec" }, NomesDosFilhos(infCte.Element(Ns + "total")));
        }

        [TestMethod]
        public void CTeSimp_InfNFeComUnidades_ValidaNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.det[0].infNFe = new List<infNFeSimp>
            {
                new infNFeSimp
                {
                    chNFe = Chave(ModeloDocumento.NFe, 1),
                    PIN = "12345",
                    dPrev = new DateTime(2026, 12, 20),
                    infUnidCarga = new List<infUnidCarga> { CriarUnidadeCarga() }
                },
                new infNFeSimp
                {
                    chNFe = Chave(ModeloDocumento.NFe, 2),
                    infUnidTransp = new List<infUnidTransp>
                    {
                        new infUnidTransp
                        {
                            tpUnidTransp = tpUnidTransp.RodoviarioTracao,
                            idUnidTransp = "ABC1D23",
                            lacUnidTransp = new List<lacUnidTransp> { new lacUnidTransp { nLacre = "987" } },
                            infUnidCarga = new List<infUnidCarga> { CriarUnidadeCarga() },
                            qtdRat = 10.5m
                        }
                    }
                }
            };

            var notas = AssertValido(cte).Descendants(Ns + "infNFe").ToArray();

            CollectionAssert.AreEqual(new[] { "chNFe", "PIN", "dPrev", "infUnidCarga" }, NomesDosFilhos(notas[0]));
            Assert.AreEqual("2026-12-20", notas[0].Element(Ns + "dPrev").Value);
            CollectionAssert.AreEqual(new[] { "chNFe", "infUnidTransp" }, NomesDosFilhos(notas[1]));
        }

        [TestMethod]
        public void CTeSimp_ComInfDocAntTotalEParcial_ValidaNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.ide.tpServ = tpServ.subcontratacao;
            cte.infCte.det[0].infNFe = null;
            cte.infCte.det[0].infDocAnt = new List<infDocAntSimp>
            {
                new infDocAntSimp { chCTe = Chave(ModeloDocumento.CTe, 10), tpPrest = tpPrest.Total },
                new infDocAntSimp
                {
                    chCTe = Chave(ModeloDocumento.CTe, 11),
                    tpPrest = tpPrest.Parcial,
                    infNFeTranspParcial = new List<infNFeTranspParcial>
                    {
                        new infNFeTranspParcial { chNFe = Chave(ModeloDocumento.NFe, 1) },
                        new infNFeTranspParcial { chNFe = Chave(ModeloDocumento.NFe, 2) }
                    }
                }
            };

            var documentos = AssertValido(cte).Descendants(Ns + "infDocAnt").ToArray();

            Assert.AreEqual("1", documentos[0].Element(Ns + "tpPrest").Value);
            Assert.AreEqual(0, documentos[0].Elements(Ns + "infNFeTranspParcial").Count());
            Assert.AreEqual("2", documentos[1].Element(Ns + "tpPrest").Value);
            Assert.AreEqual(2, documentos[1].Elements(Ns + "infNFeTranspParcial").Count());
        }

        [TestMethod]
        public void CTeSimp_ComVariosDet_ValidaNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.det = Enumerable.Range(1, 5).Select(i => CriarDet(i, 100m)).ToList();
            cte.infCte.total = new totalSimp { vTPrest = 500m, vTRec = 500m };

            var itens = AssertValido(cte).Descendants(Ns + "det").Select(d => d.Attribute("nItem").Value).ToArray();

            CollectionAssert.AreEqual(new[] { "1", "2", "3", "4", "5" }, itens);
        }

        [TestMethod]
        public void CTeSimp_SubstituicaoComInfCteSub_ValidaNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.ide.tpCTe = tpCTe.SubstitutoSimplificado;
            cte.infCte.infCteSub = new infCteSub { chCte = Chave(ModeloDocumento.CTe, 20), indAlteraToma = 1 };

            var xml = AssertValido(cte);

            Assert.AreEqual("6", xml.Descendants(Ns + "tpCTe").Single().Value);
            CollectionAssert.AreEqual(new[] { "chCte", "indAlteraToma" }, NomesDosFilhos(xml.Descendants(Ns + "infCteSub").Single()));
        }

        [TestMethod]
        public void CTeSimp_ComIBSCBSPorItemEIBSCBSTot_ValidaNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.det = new List<detSimp> { CriarDet(1, 1000m), CriarDet(2, 1000m) };
            foreach (var item in cte.infCte.det)
            {
                item.vPrestLiq = 880m;
                item.IBSCBS = CriarIbsCbs();
            }

            cte.infCte.total = new totalSimp
            {
                vTPrest = 2000m,
                vTPrestLiq = 1760m,
                vTRec = 2000m,
                IBSCBSTot = new IBSCBSTot
                {
                    vBCIBSCBS = 1760m,
                    gIBS = new gIBSTotal
                    {
                        gIBSUF = new gIBSUFTotal { vIBSUF = 1.76m },
                        gIBSMun = new gIBSMunTotal(),
                        vIBS = 1.76m
                    },
                    gCBS = new gCBSTotal { vCBS = 15.84m },
                    gTribSN = new gTribSNTotal { vIBSSN = 2m, vCBSSN = 1m },
                    gEstornoCred = new gEstornoCred { vIBSEstCred = 0m, vCBSEstCred = 0m }
                },
                vTotDFe = 2000m
            };

            var xml = AssertValido(cte);

            Assert.AreEqual(2, xml.Descendants(Ns + "IBSCBS").Count());
            CollectionAssert.AreEqual(
                new[] { "vTPrest", "vTPrestLiq", "vTRec", "IBSCBSTot", "vTotDFe" },
                NomesDosFilhos(xml.Descendants(Ns + "total").Single()));

            var totais = xml.Descendants(Ns + "IBSCBSTot").Single();
            CollectionAssert.AreEqual(new[] { "vBCIBSCBS", "gIBS", "gCBS", "gTribSN", "gEstornoCred" }, NomesDosFilhos(totais));
            Assert.AreEqual("1.76", totais.Element(Ns + "gIBS").Element(Ns + "gIBSUF").Element(Ns + "vIBSUF").Value);
            Assert.AreEqual("15.84", totais.Element(Ns + "gCBS").Element(Ns + "vCBS").Value);
        }

        [TestMethod]
        public void CTeSimp_ComCadaGrupoDeICMS_ValidaNoSchema()
        {
            var tributacoes = new ICMSBasico[]
            {
                new ICMS00 { vBC = 1000m, pICMS = 12m, vICMS = 120m },
                new ICMS20 { pRedBC = 20m, vBC = 800m, pICMS = 12m, vICMS = 96m, vICMSDeson = 24m, cBenef = "SP123456" },
                new ICMS45 { CST = CST.ICMS40 },
                new ICMS60 { vBCSTRet = 1000m, vICMSSTRet = 120m, pICMSSTRet = 12m, vCred = 24m },
                new ICMS90 { vBC = 1000m, pICMS = 12m, vICMS = 120m },
                new ICMSOutraUF { vBCOutraUF = 1000m, pICMSOutraUF = 12m, vICMSOutraUF = 120m },
                new ICMSSN { CST = CST.ICMS90 },
                new gICMSPrevistoPagtoAntecip { vICMSPrevisto = 120m }
            };

            foreach (var tributacao in tributacoes)
            {
                var cte = CriarMinimo();
                cte.infCte.imp.ICMS.TipoICMS = tributacao;

                var icms = AssertValido(cte).Descendants(Ns + "ICMS").Single();

                CollectionAssert.AreEqual(new[] { tributacao.GetType().Name }, NomesDosFilhos(icms));
            }
        }

        [TestMethod]
        public void CTeSimp_ContingenciaOffline_ValidaNoSchema()
        {
            var cte = CriarMinimo(tpEmis.teOffLine);
            cte.infCte.ide.dhCont = DataEmissao.AddMinutes(-10);
            cte.infCte.ide.xJust = "SEM CONEXAO COM A INTERNET NO LOCAL";

            var ide = AssertValido(cte).Descendants(Ns + "ide").Single();

            Assert.AreEqual("2", ide.Element(Ns + "tpEmis").Value);
            Assert.AreEqual("2", ChaveDoId(cte).Substring(34, 1));
            Assert.AreEqual(ide.Element(Ns + "cDV").Value, ChaveDoId(cte).Substring(43));
            Assert.IsTrue(ChaveFiscal.ChaveValida(ChaveDoId(cte)));
            Assert.AreEqual("2026-12-15T10:20:00-03:00", ide.Element(Ns + "dhCont").Value);
        }

        [TestMethod]
        public void CTeSimp_ComGruposOpcionaisDoIdeNffEPaa_ValidaNoSchema()
        {
            var cte = CriarMinimo();
            PreencherGruposOpcionais(cte);

            var infCte = AssertValido(cte).Element(Ns + "infCte");

            Assert.AreEqual("4", infCte.Element(Ns + "ide").Element(Ns + "procEmi").Value);
            CollectionAssert.AreEqual(
                new[] { "xDetRetira", "gCompraGov", "tpPagAnt", "gPagAntecipado", "gMultaJuros" },
                NomesDosFilhos(infCte.Element(Ns + "ide")).SkipWhile(n => n != "xDetRetira").ToArray());
            CollectionAssert.AreEqual(
                new[] { "total", "infSolicNFF", "infPAA" },
                NomesDosFilhos(infCte).SkipWhile(n => n != "total").ToArray());
        }

        [TestMethod]
        public void CTeSimp_RoundTrip_GeraOMesmoXml()
        {
            var cte = CriarCompleto(tpEmis.teSVCRS);
            PreencherGruposOpcionais(cte);
            cte.infCte.ide.dhCont = DataEmissao.AddMinutes(-10);
            cte.infCte.ide.xJust = "SEFAZ AUTORIZADORA INDISPONIVEL";
            cte.infCte.infCteSub = new infCteSub { chCte = Chave(ModeloDocumento.CTe, 20) };
            cte.infCte.det.Add(new detSimp
            {
                nItem = 2,
                cMunIni = 3550308,
                xMunIni = "SAO PAULO",
                cMunFim = 3304557,
                xMunFim = "RIO DE JANEIRO",
                vPrest = 10m,
                vRec = 10m,
                infDocAnt = new List<infDocAntSimp>
                {
                    new infDocAntSimp
                    {
                        chCTe = Chave(ModeloDocumento.CTe, 11),
                        tpPrest = tpPrest.Parcial,
                        infNFeTranspParcial = new List<infNFeTranspParcial> { new infNFeTranspParcial { chNFe = Chave(ModeloDocumento.NFe, 1) } }
                    }
                }
            });

            AssertValido(cte);
            var xml = FuncoesXml.ClasseParaXmlString(cte);

            var lido = CTeSimp.LoadXmlString(xml);

            Assert.AreEqual(xml, FuncoesXml.ClasseParaXmlString(lido));
            Assert.AreEqual(tpCTe.Simplificado, lido.infCte.ide.tpCTe);
            Assert.AreEqual(DataEmissao, lido.infCte.ide.dhEmi);
            Assert.AreEqual(2, lido.infCte.det.Count);
            Assert.AreEqual(tpPrest.Parcial, lido.infCte.det[1].infDocAnt[0].tpPrest);
        }

        [TestMethod]
        public void CteSimpProc_ValidaNoSchemaEFazRoundTrip()
        {
            var cte = CriarMinimo();
            var proc = new procCTeSimp
            {
                ipTransmissor = "192.0.2.10",
                nPortaCon = "443",
                dhConexao = DataEmissao,
                CTeSimp = cte,
                protCTe = CriarProtocolo(cte)
            };

            var xml = FuncoesXml.ClasseParaXmlString(proc);

            AssertXmlValido(xml);
            var raiz = XElement.Parse(xml);
            Assert.AreEqual(Ns + "cteSimpProc", raiz.Name);
            Assert.AreEqual("2026-12-15T10:30:00-03:00", raiz.Attribute("dhConexao").Value);
            CollectionAssert.AreEqual(new[] { "CTeSimp", "protCTe" }, NomesDosFilhos(raiz));

            var lido = procCTeSimp.LoadXmlString(xml);
            Assert.AreEqual(DataEmissao, lido.dhConexao);
            Assert.AreEqual(xml, FuncoesXml.ClasseParaXmlString(lido));
        }

        [TestMethod]
        public void CteSimpProc_SemDadosDaConexao_NaoSerializaOsAtributos()
        {
            var cte = CriarMinimo();
            var proc = new procCTeSimp { CTeSimp = cte, protCTe = CriarProtocolo(cte) };

            var xml = FuncoesXml.ClasseParaXmlString(proc);

            AssertXmlValido(xml);
            CollectionAssert.AreEqual(
                new[] { "versao" },
                XElement.Parse(xml).Attributes().Where(a => !a.IsNamespaceDeclaration).Select(a => a.Name.LocalName).ToArray());
        }

        [TestMethod]
        public void RetCTeSimp_Autorizado_ValidaNoSchemaECarregaOXml()
        {
            var cte = CriarMinimo();
            var retorno = new retCTeSimp
            {
                versao = "4.00",
                tpAmb = TipoAmbiente.Homologacao,
                cUF = Estado.SP,
                verAplic = "TESTE",
                cStat = 100,
                xMotivo = "Autorizado o uso do CT-e",
                protCTe = CriarProtocolo(cte)
            };

            var xml = FuncoesXml.ClasseParaXmlString(retorno);

            AssertXmlValido(xml);
            var lido = retCTeSimp.LoadXml(xml, cte);
            Assert.AreEqual(100, lido.cStat);
            Assert.AreEqual("135260000000001", lido.protCTe.infProt.nProt);
            Assert.AreEqual(xml, lido.RetornoXmlString);
            Assert.AreEqual(FuncoesXml.ClasseParaXmlString(cte), lido.EnvioXmlString);
        }

        [TestMethod]
        public void RetCTeSimp_RejeicaoSemProtocolo_ValidaNoSchema()
        {
            var retorno = new retCTeSimp
            {
                versao = "4.00",
                tpAmb = TipoAmbiente.Homologacao,
                cUF = Estado.SP,
                verAplic = "TESTE",
                cStat = 215,
                xMotivo = "Rejeicao: Falha no schema XML"
            };

            AssertXmlValido(FuncoesXml.ClasseParaXmlString(retorno));
        }

        [TestMethod]
        public void CTeSimp_TpCTeNormal_RejeitadoNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.ide.tpCTe = tpCTe.Normal;

            StringAssert.Contains(Validar(FuncoesXml.ClasseParaXmlString(cte)), "tpCTe");
        }

        [TestMethod]
        public void CTeSimp_InfNFeEInfDocAntNoMesmoItem_RejeitadoNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.det[0].infDocAnt = new List<infDocAntSimp>
            {
                new infDocAntSimp { chCTe = Chave(ModeloDocumento.CTe, 10), tpPrest = tpPrest.Total }
            };

            StringAssert.Contains(Validar(FuncoesXml.ClasseParaXmlString(cte)), "infDocAnt");
        }

        [TestMethod]
        public void CTeSimp_SemTotal_RejeitadoNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.total = null;

            StringAssert.Contains(Validar(FuncoesXml.ClasseParaXmlString(cte)), "total");
        }

        [TestMethod]
        public void CteSimpProc_XmlLiteral_RoundTripPreservaTodosOsDados()
        {
            var original = XElement.Parse(XmlCteSimpProc);
            AssertXmlValido(XmlCteSimpProc);
            AssertModalValido(original);

            var lido = procCTeSimp.LoadXmlString(XmlCteSimpProc);
            var xml = FuncoesXml.ClasseParaXmlString(lido);

            AssertXmlValido(xml);
            AssertMesmoConteudo(original, XElement.Parse(xml));

            Assert.AreEqual("CTe135260000000001", lido.protCTe.infProt.Id);
            Assert.AreEqual(200, lido.protCTe.infFisco.cMsg);
            Assert.AreEqual(0.5m, lido.CTeSimp.infCte.det[0].IBSCBS.gEstornoCred.vIBSEstCred);
            Assert.IsInstanceOfType(lido.CTeSimp.infCte.imp.ICMS.TipoICMS, typeof(gICMSPrevistoPagtoAntecip));
        }

        [TestMethod]
        public void RetCTeSimp_XmlLiteral_RoundTripPreservaTodosOsDados()
        {
            var protocolo = XElement.Parse(XmlCteSimpProc).Element(Ns + "protCTe");
            var original = new XElement(Ns + "retCTeSimp",
                new XAttribute("versao", "4.00"),
                new XElement(Ns + "tpAmb", "2"),
                new XElement(Ns + "cUF", "35"),
                new XElement(Ns + "verAplic", "TESTE"),
                new XElement(Ns + "cStat", "100"),
                new XElement(Ns + "xMotivo", "Autorizado o uso do CT-e"),
                protocolo);
            AssertXmlValido(original.ToString());

            var lido = retCTeSimp.LoadXml(original.ToString());

            AssertMesmoConteudo(original, XElement.Parse(FuncoesXml.ClasseParaXmlString(lido)));
        }

        [TestMethod]
        public void CTeSimp_ComCadaModal_ValidaNoSchemaDoModal()
        {
            var modais = new Dictionary<modal, ContainerModal>
            {
                {
                    modal.rodoviario,
                    new rodo
                    {
                        RNTRC = "12345678",
                        occ = new List<occ>
                        {
                            new occ
                            {
                                nOcc = 10,
                                dEmi = new DateTime(2026, 12, 10),
                                emiOcc = new emiOcc { CNPJ = CnpjEmitente, IE = "123456789", UF = Estado.SP }
                            }
                        }
                    }
                },
                {
                    modal.aereo,
                    new aereo
                    {
                        dPrevAereo = new DateTime(2026, 12, 20),
                        natCarga = new natCarga { cInfManu = new List<string> { "01", "02" } },
                        tarifa = new tarifa { CL = CL.TarifaGeral, vTar = 10m }
                    }
                },
                {
                    modal.aquaviario,
                    new aquav { vPrest = 1000m, vAFRMM = 80m, xNavio = "NAVIO TESTE", direc = "N", irin = "IRIN1", tpNav = tpNav.Cabotagem }
                }
            };

            foreach (var item in modais)
            {
                var cte = CriarMinimo();
                cte.infCte.ide.modal = item.Key;
                cte.infCte.infModal.ContainerModal = item.Value;

                var xml = AssertValido(cte);

                AssertModalValido(xml);
                AssertMesmoConteudo(xml, XElement.Parse(FuncoesXml.ClasseParaXmlString(CTeSimp.LoadXmlString(xml.ToString()))));
            }
        }

        [TestMethod]
        public void CTeSimp_TomadorPorCPF_ValidaNoSchema()
        {
            var cte = CriarMinimo();
            cte.infCte.toma.CNPJ = null;
            cte.infCte.toma.CPF = "11144477735";

            var tomador = AssertValido(cte).Element(Ns + "infCte").Element(Ns + "toma");

            CollectionAssert.AreEqual(new[] { "toma", "indIEToma", "CPF", "xNome", "enderToma" }, NomesDosFilhos(tomador));
        }

        [TestMethod]
        public void CTeSimp_TomadorComDocumentoVazio_SerializaSomenteOPreenchido()
        {
            var comCpf = CriarMinimo();
            comCpf.infCte.toma.CNPJ = "";
            comCpf.infCte.toma.CPF = "11144477735";
            var comCnpj = CriarMinimo();
            comCnpj.infCte.toma.CPF = "";

            var tomador = AssertValido(comCpf).Element(Ns + "infCte").Element(Ns + "toma");

            CollectionAssert.AreEqual(new[] { "toma", "indIEToma", "CPF", "xNome", "enderToma" }, NomesDosFilhos(tomador));
            Assert.AreEqual(AssertValido(CriarMinimo()).ToString(), AssertValido(comCnpj).ToString());
        }

        [TestMethod]
        public void CTeSimp_TomadorDoExterior_ValidaNoSchema()
        {
            // O schema aceita o CNPJ vazio e o CNPJ com zeros
            foreach (var cnpj in new[] { "", "00000000000000" })
            {
                var cte = CriarMinimo();
                cte.infCte.toma.CNPJ = cnpj;
                cte.infCte.toma.enderToma = new enderToma
                {
                    xLgr = "MAIN STREET",
                    nro = "100",
                    xBairro = "DOWNTOWN",
                    cMun = 9999999,
                    xMun = "EXTERIOR",
                    UF = Estado.EX,
                    cPais = 2496,
                    xPais = "ESTADOS UNIDOS"
                };

                var tomador = AssertValido(cte).Element(Ns + "infCte").Element(Ns + "toma");

                Assert.AreEqual(cnpj, tomador.Element(Ns + "CNPJ").Value);
                Assert.AreEqual("EX", tomador.Element(Ns + "enderToma").Element(Ns + "UF").Value);
            }
        }

        [TestMethod]
        public void CTeSimp_CnpjAlfanumerico_ValidaNoSchemaEFazRoundTrip()
        {
            const string cnpjAlfanumerico = "12ABC34501DE35";
            var cte = CriarMinimo(cnpjEmitente: cnpjAlfanumerico);
            cte.infCte.toma.CNPJ = cnpjAlfanumerico;
            cte.infCte.autXML = new List<autXML> { new autXML { CNPJ = cnpjAlfanumerico } };

            var xml = AssertValido(cte);

            Assert.IsTrue(ChaveFiscal.ChaveValida(ChaveDoId(cte)));
            Assert.AreEqual(cnpjAlfanumerico, ChaveDoId(cte).Substring(6, 14));
            var lido = CTeSimp.LoadXmlString(xml.ToString());
            Assert.AreEqual(cnpjAlfanumerico, lido.infCte.emit.CNPJ);
            Assert.AreEqual(cnpjAlfanumerico, lido.infCte.toma.CNPJ);
        }

#pragma warning disable 618
        /// <summary>
        /// O XmlSerializer ignora membros marcados com Obsolete. Garante que marcar as classes antigas não mudou a serialização
        /// </summary>
        [TestMethod]
        public void ClassesObsoletas_ContinuamSerializandoComoAntes()
        {
            var antigo = new CTe.Classes.cteSimpProc
            {
                versao = "4.00",
                cteSimp = new CTe.Classes.Simplificado.cteSimp
                {
                    versao = "4.00",
                    infCte = new CTe.Classes.Simplificado.Informacoes.infCte
                    {
                        natOp = "TRANSPORTE",
                        detEntrega = new List<CTe.Classes.Simplificado.Informacoes.DetEntrega>
                        {
                            new CTe.Classes.Simplificado.Informacoes.DetEntrega { xMunIni = "SAO PAULO" }
                        },
                        det = new List<CTe.Classes.Simplificado.Carga.det>
                        {
                            new CTe.Classes.Simplificado.Carga.det
                            {
                                nItem = 1,
                                Comp = new List<CTe.Classes.Simplificado.Carga.comp> { new CTe.Classes.Simplificado.Carga.comp { xNome = "FRETE" } },
                                infNFe = new List<CTe.Classes.Simplificado.Informacoes.infNFe>
                                {
                                    new CTe.Classes.Simplificado.Informacoes.infNFe { chNFe = "1" }
                                }
                            }
                        },
                        infCarga = new CTe.Classes.Simplificado.Carga.infCarga { proPred = "DIVERSOS" }
                    }
                }
            };

            var infCte = XElement.Parse(FuncoesXml.ClasseParaXmlString(antigo)).Element(Ns + "CTeSimp").Element(Ns + "infCte");

            Assert.AreEqual("TRANSPORTE", infCte.Element(Ns + "natOp").Value);
            Assert.AreEqual("SAO PAULO", infCte.Element(Ns + "detEntrega").Element(Ns + "xMunIni").Value);
            Assert.AreEqual("FRETE", infCte.Element(Ns + "det").Element(Ns + "Comp").Element(Ns + "xNome").Value);
            Assert.AreEqual("1", infCte.Element(Ns + "det").Element(Ns + "infNFe").Element(Ns + "chNFe").Value);
            Assert.AreEqual("DIVERSOS", infCte.Element(Ns + "infCarga").Element(Ns + "proPred").Value);
        }
#pragma warning restore 618

        internal static CTeSimp CriarMinimo(tpEmis tipoEmissao = tpEmis.teNormal, string cnpjEmitente = CnpjEmitente)
        {
            var dadosChave = ChaveFiscal.ObterChave(
                Estado.SP, DataEmissao, cnpjEmitente, ModeloDocumento.CTe, 1, 123, (int)tipoEmissao, 12345678);

            return new CTeSimp
            {
                infCte = new infCteSimp
                {
                    Id = "CTe" + dadosChave.Chave,
                    ide = new ideSimp
                    {
                        cUF = Estado.SP,
                        cCT = 12345678,
                        CFOP = 6353,
                        natOp = "PRESTACAO DE SERVICO DE TRANSPORTE",
                        serie = 1,
                        nCT = 123,
                        dhEmi = DataEmissao,
                        tpImp = tpImp.Retrado,
                        tpEmis = tipoEmissao,
                        cDV = dadosChave.DigitoVerificador,
                        tpAmb = TipoAmbiente.Homologacao,
                        procEmi = procEmi.AplicativoContribuinte,
                        verProc = "1.0",
                        cMunEnv = 3550308,
                        xMunEnv = "SAO PAULO",
                        UFEnv = Estado.SP,
                        modal = modal.rodoviario,
                        tpServ = tpServ.normal,
                        UFIni = Estado.SP,
                        UFFim = Estado.RJ,
                        retira = retira.Nao
                    },
                    emit = new emit
                    {
                        CNPJ = cnpjEmitente,
                        IE = "123456789",
                        xNome = "EMITENTE TESTE",
                        enderEmit = new enderEmit
                        {
                            xLgr = "RUA TESTE",
                            nro = "1",
                            xBairro = "CENTRO",
                            cMun = 3550308,
                            xMun = "SAO PAULO",
                            CEP = 1001000,
                            UF = Estado.SP
                        },
                        CRT = CRT.RegimeNormal
                    },
                    toma = new tomaSimp
                    {
                        toma = toma.Remetente,
                        indIEToma = indIEToma.NaoContribuinte,
                        CNPJ = CnpjEmitente,
                        xNome = "TOMADOR TESTE",
                        enderToma = new enderToma
                        {
                            xLgr = "RUA DO TOMADOR",
                            nro = "2",
                            xBairro = "CENTRO",
                            cMun = 3550308,
                            xMun = "SAO PAULO",
                            UF = Estado.SP
                        }
                    },
                    infCarga = new infCarga
                    {
                        vCarga = 5000m,
                        proPred = "DIVERSOS",
                        infQ = new List<infQ> { new infQ { cUnid = cUnid.KG, tpMed = "02", qCarga = 1000m } }
                    },
                    det = new List<detSimp> { CriarDet(1, 1000m) },
                    infModal = new infModal { versaoModal = versaoModal.veM400, ContainerModal = new rodo { RNTRC = "12345678" } },
                    imp = new impSimp
                    {
                        ICMS = new ICMS { TipoICMS = new ICMS00 { vBC = 1000m, pICMS = 12m, vICMS = 120m } }
                    },
                    total = new totalSimp { vTPrest = 1000m, vTRec = 1000m }
                },
                Signature = CriarAssinatura("CTe" + dadosChave.Chave)
            };
        }

        internal static CTeSimp CriarCompleto(tpEmis tipoEmissao = tpEmis.teNormal)
        {
            var cte = CriarMinimo(tipoEmissao);
            var infCte = cte.infCte;

            infCte.compl = new compl
            {
                xCaracAd = "REENTREGA",
                xCaracSer = "CONVENCIONAL",
                fluxo = new fluxo
                {
                    xOrig = "SAO",
                    pass = new List<pass> { new pass { xPass = "VCP" } },
                    xDest = "RIO",
                    xRota = "R1"
                },
                xObs = "OBSERVACAO",
                ObsCont = new List<ObsCont> { new ObsCont { xCampo = "PEDIDO", xTexto = "1" } },
                ObsFisco = new List<ObsFisco> { new ObsFisco { xCampo = "FISCO", xTexto = "2" } }
            };

            infCte.emit.xFant = "FANTASIA";
            infCte.emit.enderEmit.fone = "1130000000";
            infCte.emit.tpRegimeIBSCBS = 2;

            infCte.toma.toma = toma.Outros;
            infCte.toma.indIEToma = indIEToma.ContribuinteIcms;
            infCte.toma.IE = "123456789";
            infCte.toma.ISUF = "12345678";
            infCte.toma.fone = "1130000001";
            infCte.toma.email = "tomador@example.com";
            infCte.toma.enderToma.xCpl = "SALA 1";
            infCte.toma.enderToma.CEP = 1001000;
            infCte.toma.enderToma.cPais = 1058;
            infCte.toma.enderToma.xPais = "BRASIL";

            infCte.infCarga.xOutCat = "GRANEL";
            infCte.infCarga.vCargaAverb = 5500m;

            var item = infCte.det[0];
            item.vPrestLiq = 880m;
            item.Comp = new List<Comp>
            {
                new Comp { xNome = "FRETE PESO", vComp = 900m },
                new Comp { xNome = "FRETE VALOR", vComp = 100m }
            };
            item.IBSCBS = CriarIbsCbs();
            item.infNFe[0].dPrev = new DateTime(2026, 12, 20);
            item.infNFe[0].infUnidCarga = new List<infUnidCarga> { CriarUnidadeCarga() };

            infCte.cobr = new cobr
            {
                fat = new fat { nFat = "1", vOrig = 1000m, vDesc = 10m, vLiq = 990m },
                dup = new List<dup> { new dup { nDup = "1", dVenc = new DateTime(2027, 1, 15), vDup = 990m } }
            };

            infCte.imp.vTotTrib = 120m;
            infCte.imp.infAdFisco = "INFORMACAO AO FISCO";
            infCte.imp.ICMSUFFim = new ICMSUFFim
            {
                vBCUFFim = 1000m,
                pFCPUFFim = 2m,
                pICMSUFFim = 20m,
                pICMSInter = 12m,
                vFCPUFFim = 20m,
                vICMSUFFim = 80m,
                vICMSUFIni = 0m
            };

            infCte.pgtoVinc = new pgtoVinc
            {
                pgto = new List<pgto>
                {
                    new pgto { nPag = 1, idTransacao = "TRANSACAO1", tpMeioPgto = "01", CNPJReceb = CnpjEmitente, CNPJBasePSP = "11222333" }
                }
            };

            infCte.total = new totalSimp
            {
                vTPrest = 1000m,
                vTPrestLiq = 880m,
                vTRec = 1000m,
                IBSCBSTot = new IBSCBSTot
                {
                    vBCIBSCBS = 880m,
                    gIBS = new gIBSTotal
                    {
                        gIBSUF = new gIBSUFTotal { vIBSUF = 0.88m },
                        gIBSMun = new gIBSMunTotal(),
                        vIBS = 0.88m
                    },
                    gCBS = new gCBSTotal { vCBS = 7.92m }
                },
                vTotDFe = 1000m
            };

            infCte.autXML = new List<autXML> { new autXML { CNPJ = CnpjEmitente }, new autXML { CPF = "11144477735" } };
            infCte.infRespTec = new infRespTec
            {
                CNPJ = CnpjEmitente,
                xContato = "CONTATO TESTE",
                email = "contato@example.com",
                fone = "1130000002",
                idCSRT = 1,
                hashCSRT = Base64Ficticio
            };

            cte.infCTeSupl = new infCTeSupl
            {
                qrCodCTe = "https://exemplo.gov.br/qrCode?chCTe=" + infCte.Id.Substring(3) + "&tpAmb=2"
            };

            return cte;
        }

        private static void PreencherGruposOpcionais(CTeSimp cte)
        {
            var ide = cte.infCte.ide;
            ide.procEmi = procEmi.ProvedorAssinaturaAutorizacao;
            ide.retira = retira.Sim;
            ide.xDetRetira = "RETIRA NA FILIAL";
            ide.gCompraGov = new gCompraGovSimp
            {
                tpEnteGov = TipoEnteGov.ConsorcioPublico,
                pRedutor = 10m,
                tpOperGov = TipoOperGov.FornecimentoPagamentoJaRealizado,
                refDFeAnt = new List<string> { Chave(ModeloDocumento.CTe, 30), Chave(ModeloDocumento.CTe, 31) }
            };
            ide.tpPagAnt = tpPagAnt.FornecimentoPagamentoJaRealizado;
            ide.gPagAntecipado = new gPagAntecipado
            {
                chDFePagAnt = new List<string> { Chave(ModeloDocumento.CTe, 32), Chave(ModeloDocumento.CTe, 33) }
            };
            ide.gMultaJuros = new gMultaJuros { chCTeRef = Chave(ModeloDocumento.CTe, 34) };

            cte.infCte.infSolicNFF = new infSolicNFF { xSolic = "SOLICITACAO SERIALIZADA" };
            cte.infCte.infPAA = new infPAA
            {
                CNPJPAA = CnpjEmitente,
                PAASignature = new PAASignature
                {
                    SignatureValue = Base64Ficticio,
                    RSAKeyValue = new RSAKeyValue { Modulus = Base64Ficticio, Exponent = "AQAB" }
                }
            };
        }

        private static detSimp CriarDet(int item, decimal valor)
        {
            return new detSimp
            {
                nItem = item,
                cMunIni = 3550308,
                xMunIni = "SAO PAULO",
                cMunFim = 3304557,
                xMunFim = "RIO DE JANEIRO",
                vPrest = valor,
                vRec = valor,
                infNFe = new List<infNFeSimp> { new infNFeSimp { chNFe = Chave(ModeloDocumento.NFe, item) } }
            };
        }

        private static IBSCBS CriarIbsCbs()
        {
            var ibsCbs = new IBSCBS
            {
                CST = CSTIBSCBS.cst000,
                gIBSCBS = new gIBSCBS
                {
                    vBC = 880m,
                    gIBSUF = new gIBSUF { pIBSUF = 0.1m, vIBSUF = 0.88m },
                    gIBSMun = new gIBSMun { pIBSMun = 0m, vIBSMun = 0m },
                    vIBS = 0.88m,
                    gCBS = new gCBS { pCBS = 0.9m, vCBS = 7.92m }
                },
                gTribSN = new gTribSN
                {
                    gIBSSN = new gIBSSN { pIBSSN = 0.1m, vIBSSN = 1m },
                    gCBSSN = new gCBSSN { pCBSSN = 0.05m, vCBSSN = 0.5m }
                }
            };
            ibsCbs.SetcClassTrib(1);

            return ibsCbs;
        }

        private static infUnidCarga CriarUnidadeCarga()
        {
            return new infUnidCarga
            {
                tpUnidCarga = tpUnidCarga.Pallet,
                idUnidCarga = "PALLET1",
                lacUnidCarga = new List<lacUnidCarga> { new lacUnidCarga { nLacre = "123" } },
                qtdRat = 5.5m
            };
        }

        private static protCTe CriarProtocolo(CTeSimp cte)
        {
            return new protCTe
            {
                versao = versao.ve400,
                infProt = new infProt
                {
                    tpAmb = TipoAmbiente.Homologacao,
                    verAplic = "TESTE",
                    chCTe = cte.infCte.Id.Substring(3),
                    dhRecbto = DataEmissao.AddMinutes(1),
                    nProt = "135260000000001",
                    digVal = Base64Ficticio,
                    cStat = 100,
                    xMotivo = "Autorizado o uso do CT-e"
                }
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

        /// <summary>
        /// Chave de acesso fictícia com dígito verificador válido
        /// </summary>
        internal static string Chave(ModeloDocumento modelo, int numero)
        {
            return ChaveFiscal.ObterChave(Estado.SP, DataEmissao, CnpjEmitente, modelo, 1, numero, 1, 10000000 + numero).Chave;
        }

        private static string ChaveDoId(CTeSimp cte)
        {
            return cte.infCte.Id.Substring(3);
        }

        private static string[] NomesDosFilhos(XElement elemento)
        {
            return elemento.Elements().Select(e => e.Name.LocalName).ToArray();
        }

        private static XElement AssertValido(CTeSimp cte)
        {
            var xml = FuncoesXml.ClasseParaXmlString(cte);
            AssertXmlValido(xml);
            return XElement.Parse(xml);
        }

        private static void AssertXmlValido(string xml)
        {
            var erros = Validar(xml);
            Assert.AreEqual(string.Empty, erros, erros + xml);
        }

        /// <summary>
        /// Compara o conteúdo ignorando a ordem dos atributos e as declarações xmlns, que não têm significado no XML
        /// </summary>
        private static void AssertMesmoConteudo(XElement esperado, XElement gerado)
        {
            Assert.IsTrue(XNode.DeepEquals(Normalizar(esperado), Normalizar(gerado)), esperado + Environment.NewLine + gerado);
        }

        private static XElement Normalizar(XElement elemento)
        {
            return new XElement(
                elemento.Name,
                elemento.Attributes().Where(a => !a.IsNamespaceDeclaration).OrderBy(a => a.Name.LocalName, StringComparer.Ordinal),
                elemento.HasElements ? (object)elemento.Elements().Select(Normalizar) : elemento.Value);
        }

        /// <summary>
        /// O schema do CT-e não valida o conteúdo de infModal: cada modal tem o seu próprio schema
        /// </summary>
        private static void AssertModalValido(XElement documento)
        {
            var modalDoXml = documento.Descendants(Ns + "infModal").Single().Elements().Single();
            var arquivos = new Dictionary<string, string>
            {
                { "rodo", "cteModalRodoviario_v4.00.xsd" },
                { "aereo", "cteModalAereo_v4.00.xsd" },
                { "aquav", "cteModalAquaviario_v4.00.xsd" }
            };

            var erros = new StringBuilder();
            new XDocument(modalDoXml).Validate(CarregarSchemas(arquivos[modalDoXml.Name.LocalName]), (sender, args) => erros.AppendLine(args.Message));

            Assert.AreEqual(string.Empty, erros.ToString(), erros.ToString() + modalDoXml);
        }

        internal static string Validar(string xml)
        {
            var erros = new StringBuilder();
            var configuracao = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = Schemas.Value,
                ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings | XmlSchemaValidationFlags.ProcessIdentityConstraints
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

        private static XmlSchemaSet CarregarSchemas(params string[] arquivos)
        {
            var pastaSchemas = LocalizarPastaSchemasCTe();
            var schemas = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
            foreach (var arquivo in arquivos)
                schemas.Add(NamespaceCTe, new Uri(Path.Combine(pastaSchemas, arquivo)).AbsoluteUri);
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

        /// <summary>
        /// Escrito a partir dos schemas, e não gerado pelas classes. Dados fictícios
        /// </summary>
        private const string XmlCteSimpProc = @"<cteSimpProc xmlns=""http://www.portalfiscal.inf.br/cte"" versao=""4.00"" ipTransmissor=""192.0.2.10"" nPortaCon=""443"" dhConexao=""2026-12-15T10:30:30-03:00"">
  <CTeSimp>
  <infCte versao=""4.00"" Id=""CTe35261211222333000181570010000001231123456788"">
    <ide>
      <cUF>35</cUF><cCT>12345678</cCT><CFOP>6353</CFOP><natOp>PRESTACAO DE SERVICO DE TRANSPORTE</natOp>
      <mod>57</mod><serie>1</serie><nCT>123</nCT><dhEmi>2026-12-15T10:30:00-03:00</dhEmi>
      <tpImp>1</tpImp><tpEmis>1</tpEmis><cDV>8</cDV><tpAmb>2</tpAmb><tpCTe>6</tpCTe><procEmi>0</procEmi><verProc>1.0</verProc>
      <cMunEnv>3550308</cMunEnv><xMunEnv>SAO PAULO</xMunEnv><UFEnv>SP</UFEnv>
      <modal>01</modal><tpServ>1</tpServ><UFIni>SP</UFIni><UFFim>RJ</UFFim>
      <retira>0</retira><xDetRetira>RETIRA NA FILIAL</xDetRetira>
      <gCompraGov>
        <tpEnteGov>2</tpEnteGov><pRedutor>10.0000</pRedutor><tpOperGov>3</tpOperGov>
        <refDFeAnt>35261211222333000181570010000000301100000302</refDFeAnt><refDFeAnt>35261211222333000181570010000000311100000318</refDFeAnt>
      </gCompraGov>
      <tpPagAnt>1</tpPagAnt>
    </ide>
    <compl>
      <xCaracAd>REENTREGA</xCaracAd><xCaracSer>CONVENCIONAL</xCaracSer>
      <fluxo><xOrig>SAO</xOrig><pass><xPass>VCP</xPass></pass><xDest>RIO</xDest><xRota>R1</xRota></fluxo>
      <xObs>OBSERVACAO</xObs>
      <ObsCont xCampo=""PEDIDO""><xTexto>1</xTexto></ObsCont>
      <ObsFisco xCampo=""FISCO""><xTexto>2</xTexto></ObsFisco>
    </compl>
    <emit>
      <CNPJ>11222333000181</CNPJ><IE>123456789</IE><xNome>EMITENTE TESTE</xNome><xFant>FANTASIA</xFant>
      <enderEmit>
        <xLgr>RUA TESTE</xLgr><nro>1</nro><xBairro>CENTRO</xBairro><cMun>3550308</cMun><xMun>SAO PAULO</xMun>
        <CEP>01001000</CEP><UF>SP</UF><fone>1130000000</fone>
      </enderEmit>
      <CRT>3</CRT><ISUFEmit>12345678</ISUFEmit><tpRegimeIBSCBS>2</tpRegimeIBSCBS>
    </emit>
    <toma>
      <toma>4</toma><indIEToma>1</indIEToma><CNPJ>11222333000181</CNPJ><IE>123456789</IE><xNome>TOMADOR TESTE</xNome>
      <ISUF>12345678</ISUF><fone>1130000001</fone>
      <enderToma>
        <xLgr>RUA DO TOMADOR</xLgr><nro>2</nro><xCpl>SALA 1</xCpl><xBairro>CENTRO</xBairro><cMun>3550308</cMun><xMun>SAO PAULO</xMun>
        <CEP>01001000</CEP><UF>SP</UF><cPais>1058</cPais><xPais>BRASIL</xPais>
      </enderToma>
      <email>tomador@example.com</email>
    </toma>
    <infCarga>
      <vCarga>5000.00</vCarga><proPred>DIVERSOS</proPred><xOutCat>GRANEL</xOutCat>
      <infQ><cUnid>01</cUnid><tpMed>02</tpMed><qCarga>1000.0000</qCarga></infQ>
      <infQ><cUnid>03</cUnid><tpMed>07</tpMed><qCarga>10.0000</qCarga></infQ>
      <vCargaAverb>5500.00</vCargaAverb>
    </infCarga>
    <det nItem=""1"">
      <cMunIni>3550308</cMunIni><xMunIni>SAO PAULO</xMunIni><cMunFim>3304557</cMunFim><xMunFim>RIO DE JANEIRO</xMunFim>
      <vPrest>600.00</vPrest><vPrestLiq>590.00</vPrestLiq><vRec>600.00</vRec>
      <Comp><xNome>FRETE PESO</xNome><vComp>600.00</vComp></Comp>
      <IBSCBS>
        <CST>000</CST><cClassTrib>000001</cClassTrib><indDoacao>1</indDoacao>
        <gIBSCBS>
          <vBC>590.00</vBC>
          <gIBSUF><pIBSUF>0.1000</pIBSUF>
              <gDif><pDif>10.0000</pDif><vDif>0.10</vDif></gDif>
              <gDevTrib><pDevTrib>50.0000</pDevTrib><vDevTrib>0.05</vDevTrib></gDevTrib>
              <gRed><pRedAliq>60.0000</pRedAliq><pAliqEfet>0.0400</pAliqEfet></gRed>
              <vIBSUF>0.59</vIBSUF></gIBSUF>
          <gIBSMun><pIBSMun>0.0000</pIBSMun>
              <gDif><pDif>10.0000</pDif><vDif>0.10</vDif></gDif>
              <gDevTrib><pDevTrib>50.0000</pDevTrib><vDevTrib>0.05</vDevTrib></gDevTrib>
              <gRed><pRedAliq>60.0000</pRedAliq><pAliqEfet>0.0400</pAliqEfet></gRed>
              <vIBSMun>0.00</vIBSMun></gIBSMun>
          <vIBS>0.59</vIBS>
          <gCBS><pCBS>0.9000</pCBS>
              <gDif><pDif>10.0000</pDif><vDif>0.10</vDif></gDif>
              <gDevTrib><pDevTrib>50.0000</pDevTrib><vDevTrib>0.05</vDevTrib></gDevTrib>
              <gRed><pRedAliq>60.0000</pRedAliq><pAliqEfet>0.0400</pAliqEfet></gRed>
              <gALCZFMCBS><pAliqEfetRegCBS>0.9000</pAliqEfetRegCBS><vTribRegCBS>5.31</vTribRegCBS></gALCZFMCBS>
              <vCBS>5.31</vCBS></gCBS>
          <gTribRegular>
            <CSTReg>200</CSTReg><cClassTribReg>200001</cClassTribReg>
            <pAliqEfetRegIBSUF>0.1000</pAliqEfetRegIBSUF><vTribRegIBSUF>0.59</vTribRegIBSUF>
            <pAliqEfetRegIBSMun>0.0000</pAliqEfetRegIBSMun><vTribRegIBSMun>0.00</vTribRegIBSMun>
            <pAliqEfetRegCBS>0.9000</pAliqEfetRegCBS><vTribRegCBS>5.31</vTribRegCBS>
          </gTribRegular>
          <gTribCompraGov>
            <pAliqIBSUF>0.1000</pAliqIBSUF><vTribIBSUF>0.59</vTribIBSUF>
            <pAliqIBSMun>0.0000</pAliqIBSMun><vTribIBSMun>0.00</vTribIBSMun>
            <pAliqCBS>0.9000</pAliqCBS><vTribCBS>5.31</vTribCBS>
          </gTribCompraGov>
        </gIBSCBS>
        <gTribSN>
          <gIBSSN><pIBSSN>0.1000</pIBSSN><vIBSSN>0.59</vIBSSN></gIBSSN>
          <gCBSSN><pCBSSN>0.9000</pCBSSN><vCBSSN>5.31</vCBSSN></gCBSSN>
        </gTribSN>
        <gEstornoCred><vIBSEstCred>0.50</vIBSEstCred><vCBSEstCred>0.25</vCBSEstCred></gEstornoCred>
      </IBSCBS>
      <infNFe>
        <chNFe>35261211222333000181550010000000011100000010</chNFe><PIN>12345</PIN><dPrev>2026-12-20</dPrev>
        <infUnidCarga>
          <tpUnidCarga>3</tpUnidCarga><idUnidCarga>PALLET1</idUnidCarga>
          <lacUnidCarga><nLacre>123</nLacre></lacUnidCarga><qtdRat>5.500</qtdRat>
        </infUnidCarga>
      </infNFe>
      <infNFe>
        <chNFe>35261211222333000181550010000000021100000025</chNFe>
        <infUnidTransp>
          <tpUnidTransp>1</tpUnidTransp><idUnidTransp>ABC1D23</idUnidTransp>
          <lacUnidTransp><nLacre>987</nLacre></lacUnidTransp>
          <infUnidCarga><tpUnidCarga>1</tpUnidCarga><idUnidCarga>ABCD1234567</idUnidCarga></infUnidCarga>
          <qtdRat>10.500</qtdRat>
        </infUnidTransp>
      </infNFe>
    </det>
    <det nItem=""2"">
      <cMunIni>3550308</cMunIni><xMunIni>SAO PAULO</xMunIni><cMunFim>3303302</cMunFim><xMunFim>NITEROI</xMunFim>
      <vPrest>400.00</vPrest><vRec>400.00</vRec>
      <infDocAnt><chCTe>35261211222333000181570010000000101100000105</chCTe><tpPrest>1</tpPrest></infDocAnt>
      <infDocAnt>
        <chCTe>35261211222333000181570010000000111100000110</chCTe><tpPrest>2</tpPrest>
        <infNFeTranspParcial><chNFe>35261211222333000181550010000000031100000030</chNFe></infNFeTranspParcial>
        <infNFeTranspParcial><chNFe>35261211222333000181550010000000041100000046</chNFe></infNFeTranspParcial>
      </infDocAnt>
    </det>
    <infModal versaoModal=""4.00"">
      <rodo>
        <RNTRC>12345678</RNTRC>
        <occ>
          <serie>1</serie><nOcc>10</nOcc><dEmi>2026-12-10</dEmi>
          <emiOcc><CNPJ>11222333000181</CNPJ><cInt>A1</cInt><IE>123456789</IE><UF>SP</UF><fone>1130000000</fone></emiOcc>
        </occ>
      </rodo>
    </infModal>
    <cobr>
      <fat><nFat>1</nFat><vOrig>1000.00</vOrig><vDesc>10.00</vDesc><vLiq>990.00</vLiq></fat>
      <dup><nDup>1</nDup><dVenc>2027-01-15</dVenc><vDup>990.00</vDup></dup>
    </cobr>
    <infCteSub><chCte>35261211222333000181570010000000201100000209</chCte><indAlteraToma>1</indAlteraToma></infCteSub>
    <imp>
      <ICMS><gICMSPrevistoPagtoAntecip><vICMSPrevisto>0.00</vICMSPrevisto></gICMSPrevistoPagtoAntecip></ICMS>
      <vTotTrib>6.90</vTotTrib><infAdFisco>INFORMACAO AO FISCO</infAdFisco>
      <ICMSUFFim>
        <vBCUFFim>1000.00</vBCUFFim><pFCPUFFim>2.00</pFCPUFFim><pICMSUFFim>20.00</pICMSUFFim><pICMSInter>12.00</pICMSInter>
        <vFCPUFFim>20.00</vFCPUFFim><vICMSUFFim>80.00</vICMSUFFim><vICMSUFIni>0.00</vICMSUFIni>
      </ICMSUFFim>
    </imp>
    <pgtoVinc>
      <pgto nPag=""1"" idTransacao=""TRANSACAO1"">
        <tpMeioPgto>01</tpMeioPgto><CNPJReceb>11222333000181</CNPJReceb><CNPJBasePSP>11222333</CNPJBasePSP>
      </pgto>
    </pgtoVinc>
    <total>
      <vTPrest>1000.00</vTPrest><vTPrestLiq>590.00</vTPrestLiq><vTRec>1000.00</vTRec>
      <IBSCBSTot>
        <vBCIBSCBS>590.00</vBCIBSCBS>
        <gIBS>
          <gIBSUF><vDif>0.10</vDif><vDevTrib>0.05</vDevTrib><vIBSUF>0.59</vIBSUF></gIBSUF>
          <gIBSMun><vDif>0.10</vDif><vDevTrib>0.05</vDevTrib><vIBSMun>0.00</vIBSMun></gIBSMun>
          <vIBS>0.59</vIBS>
        </gIBS>
        <gCBS><vDif>0.10</vDif><vDevTrib>0.05</vDevTrib><vCBS>5.31</vCBS></gCBS>
        <gTribSN><vIBSSN>0.59</vIBSSN><vCBSSN>5.31</vCBSSN></gTribSN>
        <gEstornoCred><vIBSEstCred>0.50</vIBSEstCred><vCBSEstCred>0.25</vCBSEstCred></gEstornoCred>
      </IBSCBSTot>
      <vTotDFe>1000.00</vTotDFe>
    </total>
    <autXML><CNPJ>11222333000181</CNPJ></autXML>
    <autXML><CPF>11144477735</CPF></autXML>
    <infRespTec>
      <CNPJ>11222333000181</CNPJ><xContato>CONTATO TESTE</xContato><email>contato@example.com</email><fone>1130000002</fone>
      <idCSRT>001</idCSRT><hashCSRT>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</hashCSRT>
    </infRespTec>
  </infCte>
  <infCTeSupl><qrCodCTe>https://exemplo.gov.br/qrCode?chCTe=35261211222333000181570010000001231123456788&amp;tpAmb=2</qrCodCTe></infCTeSupl>
  <Signature xmlns=""http://www.w3.org/2000/09/xmldsig#"">
    <SignedInfo>
      <CanonicalizationMethod Algorithm=""http://www.w3.org/TR/2001/REC-xml-c14n-20010315""/>
      <SignatureMethod Algorithm=""http://www.w3.org/2000/09/xmldsig#rsa-sha1""/>
      <Reference URI=""#CTe35261211222333000181570010000001231123456788"">
        <Transforms>
          <Transform Algorithm=""http://www.w3.org/2000/09/xmldsig#enveloped-signature""/>
          <Transform Algorithm=""http://www.w3.org/TR/2001/REC-xml-c14n-20010315""/>
        </Transforms>
        <DigestMethod Algorithm=""http://www.w3.org/2000/09/xmldsig#sha1""/>
        <DigestValue>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</DigestValue>
      </Reference>
    </SignedInfo>
    <SignatureValue>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</SignatureValue>
    <KeyInfo><X509Data><X509Certificate>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</X509Certificate></X509Data></KeyInfo>
  </Signature>
  </CTeSimp>
  <protCTe versao=""4.00"">
    <infProt Id=""CTe135260000000001"">
      <tpAmb>2</tpAmb><verAplic>TESTE</verAplic><chCTe>35261211222333000181570010000001231123456788</chCTe><dhRecbto>2026-12-15T10:31:00-03:00</dhRecbto>
      <nProt>135260000000001</nProt><digVal>AAAAAAAAAAAAAAAAAAAAAAAAAAA=</digVal><cStat>100</cStat><xMotivo>Autorizado o uso do CT-e</xMotivo>
    </infProt>
    <infFisco><cMsg>200</cMsg><xMsg>MENSAGEM DO FISCO</xMsg></infFisco>
  </protCTe>
</cteSimpProc>";
    }
}
