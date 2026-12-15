using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using DFe.Classes.Flags;
using NFe.Classes.Informacoes;
using NFe.Classes.Informacoes.Destinatario;
using NFe.Classes.Informacoes.Detalhe;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual.Tipos;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Federal;
using NFe.Classes.Informacoes.Detalhe.ProdEspecifico;
using NFe.Classes.Informacoes.Detalhe.Tributacao;
using NFe.Classes.Informacoes.Emitente;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using NFe.Classes.Informacoes.Total;
using NFe.Utils.NFe;
using NFe.Utils.Testes.Assinatura;
using Xunit;

namespace NFe.Utils.Testes
{
    // Casos sintéticos de leiaute. Não simulam as regras de negócio da autorizadora.
    public class NT2025002v161DocumentoTestes
    {
        private static readonly XNamespace N = "http://www.portalfiscal.inf.br/nfe";
        private static readonly Lazy<XmlSchemaSet> Schemas = new Lazy<XmlSchemaSet>(CarregarSchemas);
        private const string Chave = "13270412345678000195550010000001231123456789";

        private static XmlSchemaSet CarregarSchemas()
        {
            var schemas = new XmlSchemaSet { XmlResolver = null };
            foreach (var arquivo in new[] { "xmldsig-core-schema_v1.01.xsd", "DFeTiposBasicos_v1.00.xsd",
                         "tiposBasico_v4.00.xsd", "leiauteNFe_v4.00.xsd", "nfe_v4.00.xsd" })
                schemas.Add(arquivo.StartsWith("xmldsig") ? SignedXml.XmlDsigNamespaceUrl : N.NamespaceName,
                    Path.Combine(AppContext.BaseDirectory, "Schemas", arquivo));
            schemas.Compile();
            return schemas;
        }

        private static Classes.NFe CriarNota()
        {
            return new Classes.NFe().CarregarDeArquivoXml(Path.Combine(AppContext.BaseDirectory, "NT2025002.Base.xml"));
        }

        private static XElement Validar(Classes.NFe nota)
        {
            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                nota.Assina(new ConfiguracaoServico(), certificado);
                if (nota.infNFe.ide.mod == ModeloDocumento.NFCe)
                    nota.infNFeSupl = new Classes.infNFeSupl
                    {
                        qrCode = "https://example.invalid/qr?p=" + nota.infNFe.Id.Substring(3) + "|3|2",
                        urlChave = "https://example.invalid/consulta"
                    };
                var xml = nota.ObterXmlString();
                var documento = XDocument.Parse(xml);
                documento.Validate(Schemas.Value, null);
                var info = documento.Root.Element(N + "infNFe");
                Assert.Equal("2", (string)info.Element(N + "ide").Element(N + "tpAmb"));
                var copia = new Classes.NFe().CarregarDeXmlString(xml).ObterXmlString();
                Assert.Equal(info.ToString(), XDocument.Parse(copia).Root.Element(N + "infNFe").ToString());
                foreach (var texto in new[] { xml, copia })
                {
                    var dom = new XmlDocument { PreserveWhitespace = true };
                    dom.LoadXml(texto);
                    var assinatura = new SignedXml(dom);
                    assinatura.LoadXml((XmlElement)dom.GetElementsByTagName("Signature", SignedXml.XmlDsigNamespaceUrl)[0]);
                    var referencia = Assert.IsType<Reference>(Assert.Single(assinatura.SignedInfo.References));
                    Assert.Equal("#" + (string)info.Attribute("Id"), referencia.Uri);
                    Assert.True(assinatura.CheckSignature(certificado, true));
                }
                return info;
            }
        }

        [Theory]
        [InlineData(2027, 0)]
        [InlineData(2033, 1)]
        public void EntradaBemUsadoComDeclaracaoECreditoSuspenso(int ano, int literal)
        {
            var nota = CriarNota();
            var info = nota.infNFe;
            info.ide.tpNF = TipoNFe.tnEntrada;
            info.ide.dhEmi = info.ide.dhEmi.AddYears(ano - 2027);
            info.dest = new dest(VersaoServico.Versao400)
            {
                CPF = "12345678909", indIEDest = indIEDest.NaoContribuinte,
                xNome = info.dest.xNome, enderDest = info.dest.enderDest
            };
            var item = info.det.Single();
            item.prod.CFOP = 1102;
            item.prod.indBemMovelUsado = indBemMovelUsado.BemMovelUsado;
            item.prod.ProdutoEspecifico = new List<ProdutoEspecifico>
            {
                new identProd { tpIdentProd = "04", cIdentProd = "490154203237518", indAutomotor = 0 }
            };
            var credito = new gCredPresOper
            {
                cCredPres = TipocCredPres.AquisicaoBensMoveisUsadosPfParaRevenda,
                xDecPag = Declaracao(literal), vBCCredPres = 100m,
                gCBSCredPres = new gIBSCredPres { pCredPres = 9m, vCredPresCondSus = 9m }
            };
            item.imposto.IBSCBS = new IBSCBS { CST = CSTIBSCBS.cst410, cClassTrib = "410017", gCredPresOper = credito };
            info.total.IBSCBSTot = new IBSCBSTot { gCBS = new gCBSTotal { vCredPresCondSus = 9m } };
            if (ano >= 2033)
            {
                credito.gIBSCredPres = new gIBSCredPres { pCredPres = 1m, vCredPresCondSus = 1m };
                info.total.IBSCBSTot.gIBS = new gIBSTotal
                    { gIBSUF = new gIBSUFTotal(), gIBSMun = new gIBSMunTotal(), vCredPresCondSus = 1m };
            }
            var xml = Validar(nota);
            Assert.Equal("490154203237518", xml.Descendants(N + "cIdentProd").Single().Value);
            Assert.Equal("1", xml.Descendants(N + "indBemMovelUsado").Single().Value);
            var operacao = xml.Descendants(N + "gCredPresOper").Single();
            Assert.Equal("04", (string)operacao.Element(N + "cCredPres"));
            Assert.Equal(Declaracao(literal), (string)operacao.Element(N + "xDecPag"));
            Assert.Empty(operacao.Descendants(N + "vCredPres"));
            Assert.Equal(ano >= 2033 ? 2 : 1, operacao.Descendants(N + "vCredPresCondSus").Count());
        }

        private static string Declaracao(int literal)
        {
            XNamespace xs = XmlSchema.Namespace;
            return XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Schemas", "DFeTiposBasicos_v1.00.xsd"))
                .Descendants(xs + "element").Single(e => (string)e.Attribute("name") == "xDecPag")
                .Descendants(xs + "enumeration").ElementAt(literal).Attribute("value").Value;
        }

        [Fact]
        public void RevendaBemUsadoComCreditoNormalEReferencia()
        {
            var nota = CriarNota();
            var item = nota.infNFe.det.Single();
            item.prod.indBemMovelUsado = indBemMovelUsado.BemMovelUsado;
            item.prod.ProdutoEspecifico = new List<ProdutoEspecifico>
            {
                new identProd { tpIdentProd = "04", cIdentProd = "490154203237518", indAutomotor = 0 }
            };
            item.DFeReferenciado = new DFeReferenciado { chaveAcesso = Chave, nItem = 1 };
            item.imposto.IBSCBS.gCredPresOper = new gCredPresOper
            {
                cCredPres = TipocCredPres.AquisicaoBensMoveisUsadosPfParaRevenda,
                xDecPag = Declaracao(0), vBCCredPres = 60m,
                gIBSCredPres = new gIBSCredPres { pCredPres = 0.10m, vCredPres = 0.06m },
                gCBSCredPres = new gIBSCredPres { pCredPres = 9m, vCredPres = 5.40m }
            };
            item.imposto.IBSCBS.gIBSCBS.vIBS = 0.04m;
            var totais = nota.infNFe.total.IBSCBSTot;
            totais.gIBS.vIBS = 0.04m;
            totais.gIBS.vCredPres = 0.06m;
            totais.gCBS.vCredPres = 5.40m;
            var xml = Validar(nota);
            var operacao = xml.Descendants(N + "gCredPresOper").Single();
            Assert.Empty(operacao.Descendants(N + "vCredPresCondSus"));
            Assert.Equal(Chave, xml.Descendants(N + "chaveAcesso").Single().Value);
            Assert.Equal(0.04m, (decimal)xml.Descendants(N + "gIBSCBS").Single().Element(N + "vIBS"));
            Assert.Equal(5.40m, (decimal)operacao.Element(N + "gCBSCredPres").Element(N + "vCredPres"));
        }

        [Theory]
        [InlineData("05", "000003", 11.60)]
        [InlineData("06", "000004", 2.88)]
        [InlineData("07", "000001", 0.05)]
        [InlineData("10", "000001", 6)]
        [InlineData("10", "000001", 2)]
        [InlineData("11", "000001", 0.05)]
        [InlineData("13", "000001", 6)]
        public void CreditoOperacaoPreservaItemETotal(string codigo, string classificacao, decimal percentual)
        {
            var nota = CriarNota();
            var info = nota.infNFe;
            var item = info.det.Single();
            var tributos = item.imposto.IBSCBS;
            tributos.cClassTrib = classificacao;
            if (codigo == "07" || codigo == "10" || codigo == "11" || codigo == "13")
                info.emit.ISUFEmit = "12345678";
            if (codigo == "11" || codigo == "13")
            {
                info.ide.cMunFG = info.emit.enderEmit.cMun = 1304062;
                info.emit.enderEmit.xMun = "Tabatinga";
            }
            var ibs = codigo == "07" || codigo == "11";
            var grupo = new gCredPresOper
            {
                cCredPres = (TipocCredPres)int.Parse(codigo), vBCCredPres = 100m
            };
            var valor = new gIBSCredPres { pCredPres = percentual, vCredPres = percentual };
            if (ibs)
            {
                info.ide.tpNF = TipoNFe.tnEntrada;
                info.ide.idDest = DestinoOperacao.doExterior;
                info.dest = new dest(VersaoServico.Versao400)
                {
                    idEstrangeiro = "EXT12345", xNome = info.dest.xNome, indIEDest = indIEDest.NaoContribuinte
                };
                item.prod.CFOP = 3102;
                grupo.gIBSCredPres = valor;
                info.total.IBSCBSTot.gIBS.vCredPres = percentual;
                info.total.IBSCBSTot.gIBS.vIBS = 0.10m - percentual;
                tributos.gIBSCBS.vIBS = 0.10m - percentual;
            }
            else
            {
                item.prod.CFOP = 5101;
                grupo.gCBSCredPres = valor;
                info.total.IBSCBSTot.gCBS.vCredPres = percentual;
            }
            tributos.gCredPresOper = grupo;
            var xml = Validar(nota);
            var itemXml = xml.Descendants(N + "gCredPresOper").Single();
            Assert.Equal(codigo, (string)itemXml.Element(N + "cCredPres"));
            Assert.Null(itemXml.Element(N + "xDecPag"));
            var tributo = ibs ? "gIBS" : "gCBS";
            Assert.Equal(percentual, (decimal)itemXml.Element(N + (tributo + "CredPres")).Element(N + "vCredPres"));
            Assert.Equal(percentual, (decimal)xml.Descendants(N + "IBSCBSTot").Single().Element(N + tributo).Element(N + "vCredPres"));
        }

        [Fact]
        public void AntecipacaoSemOrigemNoIcmsPrevisto()
        {
            var nota = CriarNota();
            nota.infNFe.ide.finNFe = FinalidadeNFe.fnNotaDebito;
            nota.infNFe.ide.tpNFDebito = TipoNFeDebito.tdPagamentoAntecipado;
            nota.infNFe.det.Single().imposto.ICMS.TipoICMS = new ICMSPrevistoPagtoAntecip { vICMSPrevisto = 12m };
            var xml = Validar(nota);
            Assert.Empty(xml.Descendants(N + "orig"));
            Assert.Equal(12m, (decimal)xml.Descendants(N + "vICMSPrevisto").Single());
        }

        [Fact]
        public void IdentificacoesAdicionaisContranotaEObra()
        {
            var nota = CriarNota();
            var info = nota.infNFe;
            info.emit.gIdentificacaoAdicional = new IdentificacaoAdicional { CPFAdicional = "12345678909" };
            info.emit.gContranotaPR = new gContranotaPR { cIndOpCN = "2" };
            info.dest.gIdentificacaoAdicional = new IdentificacaoAdicional { CNPJAdicional = "12345678000195" };
            info.dest.cCIBObra = "123456789012";
            var xml = Validar(nota);
            Assert.Equal("12345678909", xml.Element(N + "emit").Descendants(N + "CPFAdicional").Single().Value);
            Assert.Equal("2", xml.Descendants(N + "cIndOpCN").Single().Value);
            Assert.Equal("12345678000195", xml.Element(N + "dest").Descendants(N + "CNPJAdicional").Single().Value);
            Assert.Equal("123456789012", xml.Descendants(N + "cCIBObra").Single().Value);
        }

        [Theory]
        [InlineData(indBemMovelUsado.VendaBensCapitalUsados, "2")]
        [InlineData(indBemMovelUsado.RevendaBensCapital, "3")]
        public void BemDeCapitalComReducao(indBemMovelUsado indicador, string esperado)
        {
            var nota = CriarNota();
            var item = nota.infNFe.det.Single();
            item.prod.indBemMovelUsado = indicador;
            item.imposto.IBSCBS.gIBSCBS.gRedBC = new gRedBC { vRedBCIBS = 10m, vRedBCCBS = 8m };
            item.imposto.IBSCBS.gIBSCBS.gCBS.vCBS = 8.28m;
            nota.infNFe.total.IBSCBSTot.gCBS.vCBS = 8.28m;
            if (esperado == "3")
                item.DFeReferenciado = new DFeReferenciado { chaveAcesso = Chave, nItem = 1 };
            var xml = Validar(nota);
            Assert.Equal(esperado, xml.Descendants(N + "indBemMovelUsado").Single().Value);
            Assert.Equal(10m, (decimal)xml.Descendants(N + "vRedBCIBS").Single());
            Assert.Equal(8m, (decimal)xml.Descendants(N + "vRedBCCBS").Single());
            Assert.Equal(esperado == "3", xml.Descendants(N + "DFeReferenciado").Any());
        }

        [Fact]
        public void Debito09ComReferenciasEAntecipacoesPorItem()
        {
            var nota = CriarNota();
            nota.infNFe.ide.finNFe = FinalidadeNFe.fnNotaDebito;
            nota.infNFe.ide.tpNFDebito = TipoNFeDebito.tdRetornoRecusaParcialEntrega;
            var item = nota.infNFe.det.Single();
            item.DFeReferenciados = Enumerable.Range(1, 99)
                .Select(i => new DFeReferenciado { chaveAcesso = Chave, nItem = i }).ToList();
            item.gPagAntecipado = new gPagAntecipadoItem
            {
                gRefNFe = new List<gRefNFe> { new gRefNFe { refNFe = Chave }, new gRefNFe { refNFe = new string('2', 44) } }
            };
            var xml = Validar(nota);
            Assert.Equal("09", xml.Descendants(N + "tpNFDebito").Single().Value);
            Assert.Equal(99, xml.Descendants(N + "DFeReferenciado").Count());
            Assert.Equal(2, xml.Descendants(N + "gRefNFe").Count());
            var ultima = xml.Descendants(N + "DFeReferenciado").Last();
            ultima.AddAfterSelf(new XElement(ultima));
            Assert.Throws<XmlSchemaValidationException>(() => xml.Document.Validate(Schemas.Value, null));
        }

        [Fact]
        public void EstornoPorPerda()
        {
            var nota = CriarNota();
            var item = nota.infNFe.det.Single();
            item.DFeReferenciado = new DFeReferenciado { chaveAcesso = Chave, nItem = 1, indRefPerda = 1 };
            item.imposto.IBSCBS.gEstornoCred = new gEstornoCred
                { vIBSEstCred = 0.10m, vCBSEstCred = 9m, dPerda = "2027-04-01" };
            nota.infNFe.total.IBSCBSTot.gEstornoCred = new gEstornoCredTotal
                { vIBSEstCred = 0.10m, vCBSEstCred = 9m };
            var xml = Validar(nota);
            Assert.Equal("1", xml.Descendants(N + "indRefPerda").Single().Value);
            Assert.Equal("2027-04-01", xml.Descendants(N + "dPerda").Single().Value);
            Assert.Equal(2, xml.Descendants(N + "gEstornoCred").Count());
        }

        [Fact]
        public void TransferenciaTemUmaUnicaCompetencia()
        {
            var nota = CriarNota();
            var imposto = nota.infNFe.det.Single().imposto.IBSCBS;
            imposto.CST = CSTIBSCBS.cst800;
            imposto.cClassTrib = "800001";
            imposto.gIBSCBS = null;
            imposto.gTransfCred = new gTransfCred { competApur = "2027-03", vIBS = 0.10m, vCBS = 9m };
            nota.infNFe.total.IBSCBSTot.vBCIBSCBS = 0m;
            var xml = Validar(nota);
            Assert.Equal("2027-03", xml.Descendants(N + "competApur").Single().Value);
            Assert.Equal(0m, (decimal)xml.Descendants(N + "vBCIBSCBS").Single());
            xml.Descendants(N + "competApur").Single().Remove();
            Assert.Throws<XmlSchemaValidationException>(() => xml.Document.Validate(Schemas.Value, null));
        }

        [Fact]
        public void DiferencasAdRemPreservamQuantidadeEValores()
        {
            // UB89b e UB99b: valores de exemplo para testar o leiaute, sem tabela externa.
            var nota = CriarNota();
            var item = nota.infNFe.det.Single();
            item.prod.NCM = "27101259";
            item.prod.ProdutoEspecifico = new List<ProdutoEspecifico>
            {
                new comb { cProdANP = "320102001", descANP = "GASOLINA", UFCons = "AM" }
            };
            item.imposto.ICMS.TipoICMS = new ICMS61
                { CST = Csticms.Cst61, qBCMonoRet = 1m, adRemICMSRet = 1m, vICMSMonoRet = 1m };
            nota.infNFe.total.ICMSTot.qBCMonoRet = 1m;
            nota.infNFe.total.ICMSTot.vICMSMonoRet = 1m;
            item.imposto.IBSCBS = new IBSCBS
            {
                CST = CSTIBSCBS.cst620, cClassTrib = "620001",
                gIBSCBSMono = new gIBSCBSMono
                {
                    gIBSMonoAdRem = new gIBSMonoAdRem
                    {
                        gpBioDiferenca = new gpBioDiferencaIBS { qBCBioComb = 2.5m, vIBSDiferenca = 0.50m }
                    },
                    gCBSMonoAdRem = new gCBSMonoAdRem
                    {
                        gpBioDiferenca = new gpBioDiferencaCBS { qBCBioComb = 2.5m, vCBSDiferenca = 0.75m }
                    },
                    vTotIBSMonoItem = 0.50m, vTotCBSMonoItem = 0.75m
                }
            };
            nota.infNFe.total.IBSCBSTot = new IBSCBSTot
            {
                gMono = new gMonoTotal { vIBSMono = 0.50m, vCBSMono = 0.75m }
            };
            var xml = Validar(nota);
            Assert.Equal(2, xml.Descendants(N + "gpBioDiferenca").Count());
            Assert.Equal(0.50m, (decimal)xml.Descendants(N + "vIBSDiferenca").Single());
            Assert.Equal(0.75m, (decimal)xml.Descendants(N + "vCBSDiferenca").Single());
        }

        [Fact]
        public void InternacaoComDpiETransicao()
        {
            var nota = CriarNota();
            var item = nota.infNFe.det.Single();
            item.imposto.II = new II { vBC = 100m, vII = 5m };
            item.prod.nDPI = "202700000000001";
            item.imposto.IBSCBS.gIBSCBS.gCBS.indTransicao408 = 1;
            var xml = Validar(nota);
            Assert.Equal("202700000000001", xml.Descendants(N + "nDPI").Single().Value);
            Assert.Equal("1", xml.Descendants(N + "indTransicao408").Single().Value);
            Assert.Equal(5m, (decimal)xml.Element(N + "det").Descendants(N + "vII").Single());
            Assert.Equal(0m, (decimal)xml.Element(N + "total").Descendants(N + "vII").Single());
            Assert.Equal(100m, (decimal)xml.Descendants(N + "vNF").Single());
        }

        [Theory]
        [InlineData(ModeloDocumento.NFe)]
        [InlineData(ModeloDocumento.NFCe)]
        public void DevolucaoCbsSomenteNoModelo55(ModeloDocumento modelo)
        {
            var nota = CriarNota();
            var info = nota.infNFe;
            info.ide.mod = modelo;
            if (modelo == ModeloDocumento.NFCe)
            {
                info.ide.tpImp = TipoImpressao.tiNFCe;
                info.ide.indFinal = ConsumidorFinal.cfConsumidorFinal;
                info.dest = null;
            }
            else
            {
                var cbs = info.det.Single().imposto.IBSCBS.gIBSCBS.gCBS;
                cbs.gDevTrib = new gDevTrib { vDevTrib = 1m };
                cbs.vCBS = 8m;
                info.total.IBSCBSTot.gCBS.vDevTrib = 1m;
                info.total.IBSCBSTot.gCBS.vCBS = 8m;
            }
            var xml = Validar(nota);
            Assert.Equal((int)modelo, (int)xml.Descendants(N + "mod").Single());
            Assert.Equal(modelo == ModeloDocumento.NFe, xml.Descendants(N + "gDevTrib").Any());
        }
    }
}
