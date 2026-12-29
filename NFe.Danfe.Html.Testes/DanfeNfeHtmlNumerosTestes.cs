using System.Globalization;
using System.Threading.Tasks;
using NFe.Danfe.Html.CrossCutting;
using NFe.Danfe.Html.Dominio;
using NFe.Danfe.Html.Testes.Fixtures;
using Xunit;

namespace NFe.Danfe.Html.Testes
{
    /// <summary>
    /// Os números do DANFE saem no padrão brasileiro, qualquer que seja a cultura do servidor
    /// </summary>
    public class DanfeNfeHtmlNumerosTestes
    {
        [Theory]
        [InlineData("pt-BR")]
        [InlineData("en-US")]
        [InlineData("")]
        public async Task TotaisEQuantidades_NaoDependemDaCulturaCorrente(string cultura)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultura);
            var nfe = NFeFixture.CriarNfe(1);
            nfe.infNFe.total.ICMSTot.vNF = 1234.56m;
            nfe.infNFe.det[0].prod.qTrib = 12m;

            var html = await GerarHtmlAsync(nfe);

            Assert.Contains("1.234,56", html);
            Assert.Contains("<td>12,000</td>", html);
        }

        [Theory]
        [InlineData("0.125", "0,125")]
        [InlineData("0.5", "0,500")]
        [InlineData("1234.5678", "1234,5678")]
        [InlineData("2", "2,000")]
        public async Task Quantidade_MantemAsCasasDecimaisDoXml(string quantidade, string esperado)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
            var nfe = NFeFixture.CriarNfe(1);
            nfe.infNFe.det[0].prod.qTrib = decimal.Parse(quantidade, CultureInfo.InvariantCulture);

            var html = await GerarHtmlAsync(nfe);

            Assert.Contains($"<td>{esperado}</td>", html);
        }

        private static async Task<string> GerarHtmlAsync(Classes.NFe nfe)
        {
            var danfe = new DanfeNFe(nfe, Status.Autorizada, "135261000001234", "");
            return (await new DanfeNfeHtml2(danfe).ObterDocHtmlAsync()).Html;
        }
    }
}
