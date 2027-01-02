using System;
using System.Collections.Generic;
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
    public class EventoVinculacaoPagamentoTestes
    {
        private const string ChaveNFeTeste = "35261212345678000199550010000001231123456789";
        private const string CnpjTeste = "12345678000199";

        private static string SchemasDir => Path.Combine(AppContext.BaseDirectory, "Schemas");

        private static gPgtoEvento Pagamento() => new gPgtoEvento
        {
            idTransacao = "E1234567820261215100000000000001",
            tpMeioPgto = "01",
            CNPJReceb = CnpjTeste,
            CNPJBasePSP = "12ABC345"
        };

        private static evento CriarEvento110300(gPgtoEvento pagamento, string protocolo = "135260000000001")
        {
            return new evento
            {
                versao = "1.00",
                infEvento = new infEventoEnv
                {
                    Id = Extevento.ObterId(NFeTipoEvento.TeNfeVinculacaoPagamentoNFe, ChaveNFeTeste, 1),
                    cOrgao = Estado.SVRS,
                    tpAmb = TipoAmbiente.Homologacao,
                    CNPJ = CnpjTeste,
                    chNFe = ChaveNFeTeste,
                    dhEvento = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.FromHours(-3)),
                    tpEvento = NFeTipoEvento.TeNfeVinculacaoPagamentoNFe,
                    nSeqEvento = 1,
                    verEvento = "1.00",
                    detEvento = new detEvento
                    {
                        versao = "1.00",
                        descEvento = NFeTipoEvento.TeNfeVinculacaoPagamentoNFe.Descricao(),
                        cOrgaoAutor = Estado.SP,
                        tpAutor = TipoAutor.taEmpresaEmitente,
                        verAplic = "1.0",
                        nProt = protocolo,
                        gPgto = pagamento
                    }
                }
            };
        }

        private static string[] Validar(evento evento, bool removerAcentos)
        {
            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                evento.Assina(certificado, removerAcentos: removerAcentos);
            }

            var xml = new envEvento { versao = "1.00", idLote = 1, evento = new List<evento> { evento } }.ObterXmlString();
            if (removerAcentos)
                xml = xml.RemoverAcentosPreservandoDescEvento();

            return Validador.Valida(ServicoNFe.RecepcaoEventoVinculacaoPagamentoNFe, VersaoServico.Versao100, xml, pathSchema: SchemasDir);
        }

        [Fact]
        public void SerializarEDesserializar_Evento110300_PreservaPagamentoEProtocolo()
        {
            var xml = CriarEvento110300(Pagamento()).ObterXmlString();
            var detEvento = FuncoesXml.XmlStringParaClasse<evento>(xml).infEvento.detEvento;

            Assert.Contains("<tpEvento>110300</tpEvento>", xml);
            Assert.Contains("<nProt>135260000000001</nProt><gPgto idTransacao=\"E1234567820261215100000000000001\">" +
                            "<tpMeioPgto>01</tpMeioPgto><CNPJReceb>12345678000199</CNPJReceb>" +
                            "<CNPJBasePSP>12ABC345</CNPJBasePSP></gPgto></detEvento>", xml);
            Assert.Equal("135260000000001", detEvento.nProt);
            Assert.Equal("E1234567820261215100000000000001", detEvento.gPgto.idTransacao);
            Assert.Equal("01", detEvento.gPgto.tpMeioPgto);
            Assert.Equal(CnpjTeste, detEvento.gPgto.CNPJReceb);
            Assert.Equal("12ABC345", detEvento.gPgto.CNPJBasePSP);
        }

        [Fact]
        public void Serializar_DetEventoSemPagamento_NaoEmiteTagGPgto()
        {
            Assert.DoesNotContain("gPgto", CriarEvento110300(null).ObterXmlString());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Valida_EnvEvento110300Assinado_ValidaContraSchemasOficiais(bool removerAcentos)
        {
            Assert.Empty(Validar(CriarEvento110300(Pagamento()), removerAcentos));
        }

        [Fact]
        public void Valida_EnvEvento110300SemPagamentoOuProtocolo_LancaValidacaoSchemaException()
        {
            Assert.Throws<ValidacaoSchemaException>(() => Validar(CriarEvento110300(null), false));
            Assert.Throws<ValidacaoSchemaException>(() => Validar(CriarEvento110300(Pagamento(), null), false));
        }

        [Theory]
        [InlineData(Estado.SP, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.BA, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.SP, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.BA, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        public void ObterUrlServico_Evento110300_ResolveParaSvrs(Estado uf, TipoAmbiente tipoAmbiente, string urlEsperada)
        {
            var url = Enderecador.ObterUrlServico(ServicoNFe.RecepcaoEventoVinculacaoPagamentoNFe, new ConfiguracaoServico
            {
                DefineVersaoServicosAutomaticamente = true,
                ModeloDocumento = ModeloDocumento.NFe,
                tpEmis = TipoEmissao.teNormal,
                VersaoLayout = VersaoServico.Versao400,
                cUF = uf,
                tpAmb = tipoAmbiente
            });

            Assert.Equal(urlEsperada, url);
        }

        [Fact]
        public void ServicoNFe_RecepcaoEventoVinculacaoPagamentoNFe_FicaNoFinalDoEnum()
        {
            var valorNovo = (int)ServicoNFe.RecepcaoEventoVinculacaoPagamentoNFe;

            Assert.Equal((int)ServicoNFe.RecepcaoEventoAtualizacaoPrevisaoEntregaNFe + 1, valorNovo);
            Assert.Equal(Enum.GetValues(typeof(ServicoNFe)).Cast<int>().Max(), valorNovo);
        }
    }
}
