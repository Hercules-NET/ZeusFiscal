using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using NFe.Classes.Servicos.Evento;
using NFe.Classes.Servicos.Tipos;
using NFe.Utils.Enderecos;
using NFe.Utils.Evento;
using NFe.Utils.Excecoes;
using NFe.Utils.Testes.Assinatura;
using NFe.Utils.Validacao;
using Xunit;

namespace NFe.Utils.Testes.Evento
{
    public class EventoAtualizacaoPrevisaoEntregaTestes
    {
        private const string ChaveNFeTeste = "35261212345678000199550010000001231123456789";
        private const string CnpjTeste = "12345678000199";

        private static string SchemasDir => Path.Combine(AppContext.BaseDirectory, "Schemas");

        private static evento CriarEvento112150(DateTime? dataPrevisaoEntrega, string descEvento = null)
        {
            var detEvento = new detEvento
            {
                versao = "1.00",
                descEvento = descEvento ?? NFeTipoEvento.TeNfeAtualizacaoDataPrevisaoEntregaNFe.Descricao(),
                cOrgaoAutor = Estado.SP,
                tpAutor = TipoAutor.taEmpresaEmitente,
                verAplic = "1.0",
                dPrevEntrega = dataPrevisaoEntrega
            };

            var infEvento = new infEventoEnv
            {
                Id = Extevento.ObterId(NFeTipoEvento.TeNfeAtualizacaoDataPrevisaoEntregaNFe, ChaveNFeTeste, 1),
                cOrgao = Estado.SVRS,
                tpAmb = TipoAmbiente.Homologacao,
                CNPJ = CnpjTeste,
                chNFe = ChaveNFeTeste,
                dhEvento = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.FromHours(-3)),
                tpEvento = NFeTipoEvento.TeNfeAtualizacaoDataPrevisaoEntregaNFe,
                nSeqEvento = 1,
                verEvento = "1.00",
                detEvento = detEvento
            };

            return new evento
            {
                versao = "1.00",
                infEvento = infEvento
            };
        }

        private static envEvento CriarEnvEventoAssinado(DateTime? dataPrevisaoEntrega, bool removerAcentos = false, string descEvento = null)
        {
            var evento = CriarEvento112150(dataPrevisaoEntrega, descEvento);
            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                evento.Assina(certificado, removerAcentos: removerAcentos);
            }

            return new envEvento
            {
                versao = "1.00",
                idLote = 1,
                evento = new List<evento> { evento }
            };
        }

        [Theory]
        [InlineData("pt-BR")]
        [InlineData("en-US")]
        public void SerializarEDesserializar_Evento112150_GeraEPreservaDataPrevisaoEntrega(string nomeCultura)
        {
            var culturaOriginal = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(nomeCultura);
                var dataEsperada = new DateTime(2026, 12, 15);
                var evento = CriarEvento112150(dataEsperada);

                var xml = evento.ObterXmlString();
                var desserializado = FuncoesXml.XmlStringParaClasse<evento>(xml);

                Assert.Contains("<dPrevEntrega>2026-12-15</dPrevEntrega>", xml);
                var idxVerAplic = xml.IndexOf("</verAplic>", StringComparison.Ordinal);
                var idxPrevEntrega = xml.IndexOf("<dPrevEntrega>", StringComparison.Ordinal);
                Assert.True(idxVerAplic >= 0 && idxPrevEntrega > idxVerAplic);
                Assert.Equal(dataEsperada, desserializado.infEvento.detEvento.dPrevEntrega);
                Assert.Equal(NFeTipoEvento.TeNfeAtualizacaoDataPrevisaoEntregaNFe, desserializado.infEvento.tpEvento);
            }
            finally
            {
                CultureInfo.CurrentCulture = culturaOriginal;
            }
        }

        [Fact]
        public void Serializar_DetEventoSemDataPrevisaoEntrega_NaoEmiteTagDPrevEntrega()
        {
            var detComNull = new detEvento
            {
                versao = "1.00",
                descEvento = NFeTipoEvento.TeNfeCartaCorrecao.Descricao(),
                xCorrecao = "Correcao de teste",
                dPrevEntrega = null
            };
            var detComMinValue = new detEvento
            {
                versao = "1.00",
                descEvento = NFeTipoEvento.TeNfeCartaCorrecao.Descricao(),
                xCorrecao = "Correcao de teste",
                dPrevEntrega = DateTime.MinValue
            };

            var xmlNull = FuncoesXml.ClasseParaXmlString(detComNull);
            var xmlMinValue = FuncoesXml.ClasseParaXmlString(detComMinValue);

            Assert.DoesNotContain("dPrevEntrega", xmlNull);
            Assert.DoesNotContain("dPrevEntrega", xmlMinValue);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Valida_EnvEvento112150Assinado_ValidaContraSchemasOficiais(bool removerAcentos)
        {
            var pedEvento = CriarEnvEventoAssinado(new DateTime(2026, 12, 20), removerAcentos);
            var xmlEvento = removerAcentos
                ? pedEvento.ObterXmlString().RemoverAcentosPreservandoDescEvento()
                : pedEvento.ObterXmlString();

            var falhas = Validador.Valida(
                ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe,
                VersaoServico.Versao100,
                xmlEvento,
                pathSchema: SchemasDir);

            Assert.Empty(falhas);
            Assert.Contains("<descEvento>Atualização da Data de Previsão de Entrega</descEvento>", xmlEvento);
            Assert.Contains("<dPrevEntrega>2026-12-20</dPrevEntrega>", xmlEvento);
        }

        [Fact]
        public void Valida_EnvEvento112150SemDPrevEntrega_LancaValidacaoSchemaException()
        {
            var pedEvento = CriarEnvEventoAssinado(null);
            var xmlEvento = pedEvento.ObterXmlString();

            Assert.Throws<ValidacaoSchemaException>(() => Validador.Valida(
                ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe,
                VersaoServico.Versao100,
                xmlEvento,
                pathSchema: SchemasDir));
        }

        [Fact]
        public void Valida_EnvEvento112150ComDescEventoSemAcento_LancaValidacaoSchemaException()
        {
            var pedEvento = CriarEnvEventoAssinado(
                new DateTime(2026, 12, 20),
                removerAcentos: false,
                descEvento: "Atualizacao da Data de Previsao de Entrega");
            var xmlEvento = pedEvento.ObterXmlString();

            Assert.Throws<ValidacaoSchemaException>(() => Validador.Valida(
                ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe,
                VersaoServico.Versao100,
                xmlEvento,
                pathSchema: SchemasDir));
        }

        [Theory]
        [InlineData(Estado.SP, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.CE, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.RS, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.BA, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.MG, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.GO, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.SVRS, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.SP, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.CE, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.RS, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.BA, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.MG, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.GO, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.SVRS, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        public void ObterUrlServico_Evento112150_ResolveParaSvrs(Estado uf, TipoAmbiente tipoAmbiente, string urlEsperada)
        {
            var cfgServico = new ConfiguracaoServico
            {
                DefineVersaoServicosAutomaticamente = true,
                ModeloDocumento = ModeloDocumento.NFe,
                tpEmis = TipoEmissao.teNormal,
                VersaoLayout = VersaoServico.Versao400,
                cUF = uf,
                tpAmb = tipoAmbiente
            };

            var url = Enderecador.ObterUrlServico(ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe, cfgServico);

            Assert.Equal(urlEsperada, url);
        }

        [Theory]
        [InlineData(TipoAmbiente.Producao)]
        [InlineData(TipoAmbiente.Homologacao)]
        public void ObterUrlServico_Evento112150ParaNFCe_LancaExcecao(TipoAmbiente tipoAmbiente)
        {
            Assert.Throws<Exception>(() => Enderecador.ObterUrlServico(
                ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe,
                VersaoServico.Versao100,
                Estado.SP,
                tipoAmbiente,
                ModeloDocumento.NFCe,
                TipoEmissao.teNormal));
        }

        [Fact]
        public void ServicoNFe_RecepcaoEventoAtualizacaoPrevisaoEntregaNFe_FicaNoFinalDoEnum()
        {
            var valores = Enum.GetValues(typeof(ServicoNFe)).Cast<int>().ToList();
            var valorAnterior = (int)ServicoNFe.RecepcaoEventoManifestacaoFiscoTransfCredCBSNFe;
            var valorNovo = (int)ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe;

            Assert.Equal(valorAnterior + 1, valorNovo);
            Assert.Equal(valores.Max(), valorNovo);
        }
    }
}
