using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;
using DFe.Classes.Flags;
using NFe.Classes.Informacoes;
using NFe.Classes.Informacoes.Destinatario;
using NFe.Classes.Informacoes.Detalhe;
using NFe.Classes.Informacoes.Detalhe.ProdEspecifico;
using NFe.Classes.Informacoes.Detalhe.Tributacao;
using NFe.Classes.Informacoes.Emitente;
using Xunit;

namespace NFe.Utils.Testes
{
    public class NT2025002v160Grupos010iTestes
    {
        [Fact]
        public void IdentificacaoAdicionalEContranotaMantemOrdemDoEmitente()
        {
            var xml = Serializar(new emit
            {
                CRT = CRT.RegimeNormal,
                gIdentificacaoAdicional = new IdentificacaoAdicional { CPFAdicional = "12345678909" },
                gContranotaPR = new gContranotaPR { cIndOpCN = "2" }
            });
            Assert.Equal(new[] { "gIdentificacaoAdicional", "gContranotaPR" },
                xml.Elements().Where(x => x.Name.LocalName.StartsWith("gIdentificacao") ||
                    x.Name.LocalName == "gContranotaPR").Select(x => x.Name.LocalName));
            Assert.Equal("12345678909", xml.Element("gIdentificacaoAdicional")?.Element("CPFAdicional")?.Value);
            Assert.Throws<ArgumentException>(() => new IdentificacaoAdicional
            {
                CPFAdicional = "12345678909", CNPJAdicional = "12345678000195"
            });

            var destinatario = Serializar(new dest(VersaoServico.Versao400)
            {
                email = "teste@example.com", cCIBObra = "123456789012",
                gIdentificacaoAdicional = new IdentificacaoAdicional { CNPJAdicional = "12345678000195" }
            });
            Assert.Equal(new[] { "email", "cCIBObra", "gIdentificacaoAdicional" },
                destinatario.Elements().Select(x => x.Name.LocalName)
                    .Where(x => x == "email" || x == "cCIBObra" || x == "gIdentificacaoAdicional"));
        }

        [Fact]
        public void ProdutoRespeitaPosicaoDoDpiEAEscolhaDaIdentificacao()
        {
            var xml = Serializar(new prod
            {
                EXTIPI = "01", nDPI = "202600000000001", CFOP = 5102,
                ProdutoEspecifico = new List<ProdutoEspecifico>
                {
                    new identProd { tpIdentProd = "05", cIdentProd = "SERIE-123", indAutomotor = 0 }
                }
            });
            Assert.True(xml.Elements().ToList().FindIndex(x => x.Name == "nDPI") <
                        xml.Elements().ToList().FindIndex(x => x.Name == "CFOP"));
            Assert.Equal("0", xml.Element("identProd")?.Element("indAutomotor")?.Value);
        }

        [Fact]
        public void ReducaoETransicaoSaoSerializadasNasPosicoesDoXsd()
        {
            var xml = Serializar(new gIBSCBS
            {
                vBC = 100m,
                gRedBC = new gRedBC { vRedBCIBS = 10m, vRedBCCBS = 8m },
                gIBSUF = new gIBSUF(),
                gCBS = new gCBS { pCBS = 0.9m, indTransicao408 = 1, vCBS = 0.9m }
            });
            Assert.Equal(new[] { "vBC", "gRedBC", "gIBSUF", "gCBS" },
                xml.Elements().Select(x => x.Name.LocalName).Where(x =>
                    x == "vBC" || x == "gRedBC" || x == "gIBSUF" || x == "gCBS"));
            Assert.Equal(new[] { "pCBS", "indTransicao408", "vCBS" },
                xml.Element("gCBS")?.Elements().Select(x => x.Name.LocalName));
        }

        [Fact]
        public void EstornoECreditoPresumidoMantemNovaOrdem()
        {
            Assert.Equal(new[] { "vIBSEstCred", "vCBSEstCred", "dPerda" },
                Serializar(new gEstornoCred { dPerda = "2027-03-01" })
                    .Elements().Select(x => x.Name.LocalName));
            Assert.Equal(new[] { "vBCCredPres", "cCredPres", "xDecPag" },
                Serializar(new gCredPresOper { xDecPag = "DECLARACAO" })
                    .Elements().Select(x => x.Name.LocalName));
        }

        [Fact]
        public void ItemAceitaReferenciasRepetidasEAntecipacaoSemPerderPropriedadeAntiga()
        {
            var item = new det
            {
                DFeReferenciados = new List<DFeReferenciado>
                {
                    new DFeReferenciado { chaveAcesso = new string('1', 44), nItem = 1 },
                    new DFeReferenciado { chaveAcesso = new string('2', 44), nItem = 2, indRefPerda = 3 }
                },
                gPagAntecipado = new gPagAntecipadoItem
                {
                    gRefNFe = new List<gRefNFe> { new gRefNFe { refNFe = new string('3', 44) } }
                }
            };
            var xml = Serializar(item);
            Assert.Equal(2, xml.Elements("DFeReferenciado").Count());
            Assert.Equal("3", xml.Elements("DFeReferenciado").Last().Element("indRefPerda")?.Value);
            Assert.Equal(new string('3', 44), xml.Element("gPagAntecipado")?.Element("gRefNFe")?.Element("refNFe")?.Value);
            var restaurado = (det)new XmlSerializer(typeof(det)).Deserialize(new StringReader(xml.ToString()));
            Assert.Equal(2, restaurado.DFeReferenciados.Count);
            Assert.Equal(3, restaurado.DFeReferenciados[1].indRefPerda);
            Assert.Equal(new string('3', 44), restaurado.gPagAntecipado.gRefNFe[0].refNFe);
            Assert.Equal(new string('1', 44), item.DFeReferenciado.chaveAcesso);
            item.DFeReferenciado = new DFeReferenciado { chaveAcesso = new string('4', 44) };
            Assert.Single(item.DFeReferenciados);
        }

        [Fact]
        public void CreditoPresumidoValidaDeclaracoesDoPacote010i()
        {
            var tipos = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Schemas", "DFeTiposBasicos_v1.00.xsd"));
            XNamespace xs = XmlSchema.Namespace;
            var declaracoes = tipos.Descendants(xs + "element")
                .Single(e => (string)e.Attribute("name") == "xDecPag")
                .Descendants(xs + "enumeration")
                .Select(e => (string)e.Attribute("value")).ToArray();
            Assert.Equal(2, declaracoes.Length);

            // Expor o tipo oficial como raiz para validar o fragmento produzido pelo serializer.
            tipos.Root.Add(new XElement(xs + "element", new XAttribute("name", "gCredPresOper"),
                new XAttribute("type", "TCredPresOper")));
            var schemas = new XmlSchemaSet();
            using (var reader = tipos.CreateReader())
                schemas.Add(null, reader);
            schemas.Compile();
            var grupo = new gCredPresOper { vBCCredPres = 100.00m, cCredPres = (TipocCredPres)4 };
            foreach (var declaracao in declaracoes)
            {
                grupo.xDecPag = declaracao;
                new XDocument(Serializar(grupo)).Validate(schemas, null);
            }
            grupo.xDecPag = "DECLARACAO";
            Assert.Throws<XmlSchemaValidationException>(() =>
                new XDocument(Serializar(grupo)).Validate(schemas, null));
        }

        private static XElement Serializar<T>(T valor)
        {
            var serializer = new XmlSerializer(typeof(T));
            using (var writer = new StringWriter())
            {
                serializer.Serialize(writer, valor);
                return XElement.Parse(writer.ToString());
            }
        }
    }
}
