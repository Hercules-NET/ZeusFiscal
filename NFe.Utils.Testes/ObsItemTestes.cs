using System.Collections.Generic;
using System.Xml.Linq;
using DFe.Utils;
using NFe.Classes.Informacoes;
using NFe.Classes.Informacoes.Detalhe;
using NFe.Classes.Informacoes.Detalhe.Observacao;
using Xunit;
using Cabecalho = NFe.Classes.Informacoes.Observacoes;

namespace NFe.Utils.Testes
{
    /// <summary>
    ///     NT 2021.004, grupo VA: xCampo (VA03/VA06) é atributo e xTexto (VA04/VA07) é elemento, no namespace da NF-e.
    /// </summary>
    public class ObsItemTestes
    {
        private static readonly XNamespace Nfe = "http://www.portalfiscal.inf.br/nfe";

        [Fact]
        public void Serializar_ObservacoesDoItemEDoCabecalho_MantemAEstruturaDoLeiaute()
        {
            var xml = FuncoesXml.ClasseParaXmlString(CriarNFe());
            var documento = XDocument.Parse(xml);

            var esperado = new XElement(Nfe + "obsItem",
                new XElement(Nfe + "obsCont", new XAttribute("xCampo", "Lote"), new XElement(Nfe + "xTexto", "123")),
                new XElement(Nfe + "obsFisco", new XAttribute("xCampo", "Regime"), new XElement(Nfe + "xTexto", "Especial")));
            var obsItem = Assert.Single(documento.Descendants(Nfe + "obsItem"));
            Assert.True(XNode.DeepEquals(esperado, obsItem), obsItem.ToString());

            var infAdic = Assert.Single(documento.Descendants(Nfe + "infAdic"));
            Assert.Equal("Pedido", infAdic.Element(Nfe + "obsCont").Attribute("xCampo").Value);
            Assert.Equal("Processo", infAdic.Element(Nfe + "obsFisco").Attribute("xCampo").Value);
        }

        [Fact]
        public void Desserializar_ObservacoesDoItem_PreservaOsValores()
        {
            var xml = FuncoesXml.ClasseParaXmlString(CriarNFe());

            var lida = FuncoesXml.XmlStringParaClasse<Classes.NFe>(xml);

            var obsItem = lida.infNFe.det[0].obsItem;
            Assert.Equal("Lote", obsItem.obsCont.xCampo);
            Assert.Equal("123", obsItem.obsCont.xTexto);
            Assert.Equal("Regime", obsItem.obsFisco.xCampo);
            Assert.Equal("Especial", obsItem.obsFisco.xTexto);
            Assert.Equal(xml, FuncoesXml.ClasseParaXmlString(lida));
        }

        private static Classes.NFe CriarNFe()
        {
            return new Classes.NFe
            {
                infNFe = new infNFe
                {
                    versao = "4.00",
                    det = new List<det>
                    {
                        new det
                        {
                            nItem = 1,
                            obsItem = new obsItem
                            {
                                obsCont = new obsCont { xCampo = "Lote", xTexto = "123" },
                                obsFisco = new obsFisco { xCampo = "Regime", xTexto = "Especial" }
                            }
                        }
                    },
                    infAdic = new Cabecalho.infAdic
                    {
                        obsCont = new List<Cabecalho.obsCont> { new Cabecalho.obsCont { xCampo = "Pedido", xTexto = "456" } },
                        obsFisco = new List<Cabecalho.obsFisco> { new Cabecalho.obsFisco { xCampo = "Processo", xTexto = "789" } }
                    }
                }
            };
        }
    }
}
