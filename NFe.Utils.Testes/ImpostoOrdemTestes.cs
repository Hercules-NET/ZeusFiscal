using System.Linq;
using System.Xml.Linq;
using DFe.Utils;
using NFe.Classes.Informacoes.Detalhe.Tributacao;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Federal;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Municipal;
using Xunit;

namespace NFe.Utils.Testes
{
    /// <summary>
    ///     leiauteNFe_v4.00.xsd, grupo imposto (M01): ICMS, IPI, II no item de produto e IPI, ISSQN no item de serviço.
    /// </summary>
    public class ImpostoOrdemTestes
    {
        [Fact]
        public void Serializar_ItemDeServicoComIpi_GeraIpiAntesDoIssqn()
        {
            Assert.Equal(new[] { "IPI", "ISSQN" }, Grupos(new imposto { ISSQN = new ISSQN(), IPI = new IPI() }));
        }

        [Fact]
        public void Serializar_ItemDeProduto_MantemIcmsIpiII()
        {
            Assert.Equal(new[] { "ICMS", "IPI", "II" },
                Grupos(new imposto { II = new II(), IPI = new IPI(), ICMS = new ICMS() }));
        }

        private static string[] Grupos(imposto imposto)
        {
            return XDocument.Parse(FuncoesXml.ClasseParaXmlString(imposto)).Root.Elements()
                .Select(e => e.Name.LocalName).ToArray();
        }
    }
}
