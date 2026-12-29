using System.Threading.Tasks;
using NFe.Danfe.Html.CrossCutting;
using NFe.Danfe.Html.Dominio;
using NFe.Danfe.Html.Testes.Fixtures;
using Xunit;

namespace NFe.Danfe.Html.Testes
{
    public class DanfeNfeHtmlTelefoneTestes
    {
        [Theory]
        [InlineData(11987654321, "(11) 98765-4321")]
        [InlineData(1133334444, "(11) 3333-4444")]
        public async Task Telefone_MantemTodosOsDigitos(long fone, string esperado)
        {
            var nfe = NFeFixture.CriarNfe(1);
            nfe.infNFe.emit.enderEmit.fone = fone;
            nfe.infNFe.dest.enderDest.fone = fone;
            var danfe = new DanfeNFe(nfe, Status.Autorizada, "135261000001234", "");

            var html = (await new DanfeNfeHtml2(danfe).ObterDocHtmlAsync()).Html;

            //emitente e destinatário
            Assert.Equal(2, html.Split(esperado).Length - 1);
        }
    }
}
