using System;
using System.Linq;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using NFe.Classes.Servicos.Tipos;
using NFe.Utils.Enderecos;
using Xunit;

namespace NFe.Utils.Testes
{
    public class EnderecadorTestes
    {
        [Theory(DisplayName = "NFe -> Normal -> Autorização -> 4.0")]
        [ClassData(typeof(EstadosData))]
        public void DeveCadaUfTerServicoDeAutorizacaoParaNFe4(Estado uf, TipoAmbiente tipoAmbiente, ServicoNFe servicoAutorizacao)
        {
            var lista = Enderecador.ObterEnderecoServicosMaisRecentes(VersaoServico.Versao400, uf, tipoAmbiente, ModeloDocumento.NFe, TipoEmissao.teNormal);
            Assert.Equal(1, lista.Count(n => n.ServicoNFe == servicoAutorizacao));
        }

        [Theory(DisplayName = "NFe -> SVC-AN -> Autorização -> 4.0")]
        [ClassData(typeof(SvcAnData))]
        public void DeveUfSvcAnTerServicoDeAutorizacaoParaNFe4(Estado uf, TipoAmbiente tipoAmbiente, ServicoNFe servicoAutorizacao)
        {
            var lista = Enderecador.ObterEnderecoServicosMaisRecentes(VersaoServico.Versao400, uf, tipoAmbiente, ModeloDocumento.NFe, TipoEmissao.teSVCAN);
            Assert.Equal(1, lista.Count(n => n.ServicoNFe == servicoAutorizacao));
        }

        [Theory(DisplayName = "NFe -> SVC-RS -> Autorização -> 4.0")]
        [ClassData(typeof(SvcRsData))]
        public void DeveUfSvcRsTerServicoDeAutorizacaoParaNFe4(Estado uf, TipoAmbiente tipoAmbiente, ServicoNFe servicoAutorizacao)
        {
            var lista = Enderecador.ObterEnderecoServicosMaisRecentes(VersaoServico.Versao400, uf, tipoAmbiente, ModeloDocumento.NFe, TipoEmissao.teSVCRS);
            Assert.Equal(1, lista.Count(n => n.ServicoNFe == servicoAutorizacao));
        }

        [Fact]
        public void DeveUrlAmEstarCorretaParaNFeAutorizacaoVersao4()
        {
            var url = Enderecador.ObterUrlServico(ServicoNFe.NFeAutorizacao, VersaoServico.Versao400, Estado.AM,
                TipoAmbiente.Producao, ModeloDocumento.NFe, TipoEmissao.teNormal);
            Assert.Equal("https://nfe.sefaz.am.gov.br/services2/services/NfeAutorizacao4", url);
        }

        [Fact]
        public void DeveUrlBaEstarCorretaParaNFeAutorizacaoVersao4()
        {
            var url = Enderecador.ObterUrlServico(ServicoNFe.NFeAutorizacao, VersaoServico.Versao400, Estado.BA,
                TipoAmbiente.Producao, ModeloDocumento.NFe, TipoEmissao.teNormal);
            Assert.Equal("https://nfe.sefaz.ba.gov.br/webservices/NFeAutorizacao4/NFeAutorizacao4.asmx", url);
        }

        [Fact]
        public void DeveUrlSpEstarCorretaParaNFeAutorizacaoVersao4()
        {
            var url = Enderecador.ObterUrlServico(ServicoNFe.NFeAutorizacao, VersaoServico.Versao400, Estado.SP,
                TipoAmbiente.Producao, ModeloDocumento.NFe, TipoEmissao.teNormal);
            Assert.Equal("https://nfe.fazenda.sp.gov.br/ws/nfeautorizacao4.asmx", url);
        }

        [Theory(DisplayName = "NFe -> Consulta Cadastro -> Versão automática 4.00 com a URL do Portal Nacional")]
        [InlineData(Estado.AM, TipoAmbiente.Producao, "https://nfe.sefaz.am.gov.br/services2/services/CadConsultaCadastro4")]
        [InlineData(Estado.AM, TipoAmbiente.Homologacao, "https://homnfe.sefaz.am.gov.br/services2/services/CadConsultaCadastro4")]
        [InlineData(Estado.PE, TipoAmbiente.Producao, "https://nfe.sefaz.pe.gov.br/nfe-service/services/CadConsultaCadastro4")]
        [InlineData(Estado.PE, TipoAmbiente.Homologacao, "https://nfehomolog.sefaz.pe.gov.br/nfe-service/services/CadConsultaCadastro4")]
        [InlineData(Estado.RS, TipoAmbiente.Producao, "https://cad.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.RS, TipoAmbiente.Homologacao, "https://cad-homologacao.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.AC, TipoAmbiente.Producao, "https://cad.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.AC, TipoAmbiente.Homologacao, "https://cad-homologacao.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.ES, TipoAmbiente.Producao, "https://cad.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.ES, TipoAmbiente.Homologacao, "https://cad-homologacao.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.RN, TipoAmbiente.Producao, "https://cad.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.RN, TipoAmbiente.Homologacao, "https://cad-homologacao.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.PB, TipoAmbiente.Producao, "https://cad.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.PB, TipoAmbiente.Homologacao, "https://cad-homologacao.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.SC, TipoAmbiente.Producao, "https://cad.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        [InlineData(Estado.SC, TipoAmbiente.Homologacao, "https://cad-homologacao.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro4.asmx")]
        public void DeveConsultaCadastroUsarUrl4DoPortalNacional(Estado uf, TipoAmbiente tipoAmbiente, string urlEsperada)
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

            Assert.Equal(VersaoServico.Versao400, cfgServico.VersaoNfeConsultaCadastro);
            Assert.Equal(urlEsperada, Enderecador.ObterUrlServico(ServicoNFe.NfeConsultaCadastro, cfgServico));
        }

        [Theory(DisplayName = "NFe -> Consulta Cadastro -> Endereços 2.00 mantidos")]
        [InlineData(Estado.AM, TipoAmbiente.Producao, "https://nfe.sefaz.am.gov.br/services2/services/cadconsultacadastro2")]
        [InlineData(Estado.PE, TipoAmbiente.Producao, "https://nfe.sefaz.pe.gov.br/nfe-service/services/CadConsultaCadastro2")]
        [InlineData(Estado.ES, TipoAmbiente.Homologacao, "https://app.sefaz.es.gov.br/ConsultaCadastroService/CadConsultaCadastro2.asmx")]
        [InlineData(Estado.SC, TipoAmbiente.Homologacao, "https://cad-homologacao.svrs.rs.gov.br/ws/cadconsultacadastro/cadconsultacadastro2.asmx")]
        public void DeveConsultaCadastroManterUrl2(Estado uf, TipoAmbiente tipoAmbiente, string urlEsperada)
        {
            var url = Enderecador.ObterUrlServico(ServicoNFe.NfeConsultaCadastro, VersaoServico.Versao200, uf,
                tipoAmbiente, ModeloDocumento.NFe, TipoEmissao.teNormal);
            Assert.Equal(urlEsperada, url);
        }

        [Theory(DisplayName = "NFCe -> GO -> Conciliação Financeira (ECONF) -> WS de eventos próprio da UF")]
        [InlineData(ServicoNFe.RecepcaoEventoConciliacaoFinanceiraNFe, TipoAmbiente.Producao, "https://nfe.sefaz.go.gov.br/nfe/services/NFeRecepcaoEvento4?wsdl")]
        [InlineData(ServicoNFe.RecepcaoEventoCancConciliacaoFinanceiraNFe, TipoAmbiente.Producao, "https://nfe.sefaz.go.gov.br/nfe/services/NFeRecepcaoEvento4?wsdl")]
        [InlineData(ServicoNFe.RecepcaoEventoConciliacaoFinanceiraNFe, TipoAmbiente.Homologacao, "https://homolog.sefaz.go.gov.br/nfe/services/NFeRecepcaoEvento4?wsdl")]
        [InlineData(ServicoNFe.RecepcaoEventoCancConciliacaoFinanceiraNFe, TipoAmbiente.Homologacao, "https://homolog.sefaz.go.gov.br/nfe/services/NFeRecepcaoEvento4?wsdl")]
        public void DeveUrlGoEstarCorretaParaConciliacaoFinanceiraNFCe(ServicoNFe servico, TipoAmbiente tipoAmbiente, string urlEsperada)
        {
            var url = Enderecador.ObterUrlServico(servico, VersaoServico.Versao100, Estado.GO,
                tipoAmbiente, ModeloDocumento.NFCe, TipoEmissao.teNormal);
            Assert.Equal(urlEsperada, url);
        }

        [Fact]
        public void DeveConciliacaoFinanceiraNFeDeGoContinuarNaSvrs()
        {
            var url = Enderecador.ObterUrlServico(ServicoNFe.RecepcaoEventoConciliacaoFinanceiraNFe, VersaoServico.Versao100, Estado.GO,
                TipoAmbiente.Producao, ModeloDocumento.NFe, TipoEmissao.teNormal);
            Assert.Equal("https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx", url);
        }

        [Theory(DisplayName = "NFe -> Perecimento Transporte (112130) -> SVRS via ConfiguracaoServico")]
        [InlineData(Estado.SP, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.CE, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.RS, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.BA, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.MG, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.GO, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.AM, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.MA, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.PR, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.PE, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.SVRS, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.SP, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.CE, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.RS, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.BA, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.MG, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.GO, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.AM, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.MA, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.PR, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.PE, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(Estado.SVRS, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        public void DevePerecimentoTransporte112130ResolverParaSvrsViaConfiguracaoServico(Estado uf, TipoAmbiente tipoAmbiente, string urlEsperada)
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

            var url = Enderecador.ObterUrlServico(ServicoNFe.RecepcaoEventoPerecimentoTransporteNFe, cfgServico);

            Assert.Equal(urlEsperada, url);
            Assert.DoesNotContain("fazenda.gov.br", url, StringComparison.OrdinalIgnoreCase);
        }

        [Theory(DisplayName = "NFe -> Perecimento Transporte (112130) -> Único registro SVRS para todas as UFs")]
        [InlineData(TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        public void DevePerecimentoTransporte112130TerRegistroUnicoSvrsParaTodosOsEstados(TipoAmbiente tipoAmbiente, string urlEsperada)
        {
            foreach (Estado uf in Enum.GetValues(typeof(Estado)))
            {
                var lista = Enderecador.ObterEnderecoServicosMaisRecentes(
                    VersaoServico.Versao400, uf, tipoAmbiente, ModeloDocumento.NFe, TipoEmissao.teNormal);

                var registros = lista.Where(n => n.ServicoNFe == ServicoNFe.RecepcaoEventoPerecimentoTransporteNFe).ToList();
                var registro = Assert.Single(registros);
                Assert.Equal(urlEsperada, registro.Url);
            }
        }

        [Theory(DisplayName = "NFCe -> Perecimento Transporte (112130) -> Serviço indisponível")]
        [InlineData(TipoAmbiente.Producao)]
        [InlineData(TipoAmbiente.Homologacao)]
        public void DevePerecimentoTransporte112130SerIndisponivelParaNFCe(TipoAmbiente tipoAmbiente)
        {
            Assert.Throws<Exception>(() => Enderecador.ObterUrlServico(
                ServicoNFe.RecepcaoEventoPerecimentoTransporteNFe,
                VersaoServico.Versao100,
                Estado.SP,
                tipoAmbiente,
                ModeloDocumento.NFCe,
                TipoEmissao.teNormal));
        }

        /// <summary>
        /// Dado emitente exclusivo sem IE, quando autoriza NF-e, entao usa a SVRS e preserva a UF.
        /// </summary>
        [Theory]
        [InlineData(Estado.SP, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/NfeAutorizacao/NFeAutorizacao4.asmx")]
        [InlineData(Estado.SP, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/NfeAutorizacao/NFeAutorizacao4.asmx")]
        [InlineData(Estado.BA, TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/NfeAutorizacao/NFeAutorizacao4.asmx")]
        [InlineData(Estado.MA, TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/NfeAutorizacao/NFeAutorizacao4.asmx")]
        public void DadoEmitenteExclusivoSemIe_QuandoAutorizaNFe_EntaoUsaSvrsSemAlterarUf(
            Estado uf, TipoAmbiente ambiente, string urlEsperada)
        {
            var configuracao = new ConfiguracaoServico
            {
                cUF = uf,
                tpAmb = ambiente,
                ModeloDocumento = ModeloDocumento.NFe,
                tpEmis = TipoEmissao.teNormal,
                VersaoNFeAutorizacao = VersaoServico.Versao400,
                ContribuinteExclusivoIbsCbsSemIe = true
            };

            Assert.Equal(urlEsperada, Enderecador.ObterUrlServico(ServicoNFe.NFeAutorizacao, configuracao));
            Assert.Equal(uf, configuracao.cUF);
        }

        /// <summary>
        /// Dado emitente exclusivo sem IE, quando consulta ou cancela, entao usa a SVRS.
        /// </summary>
        [Fact]
        public void DadoEmitenteExclusivoSemIe_QuandoConsultaOuCancela_EntaoUsaSvrs()
        {
            var configuracao = new ConfiguracaoServico
            {
                cUF = Estado.SP,
                tpAmb = TipoAmbiente.Homologacao,
                ModeloDocumento = ModeloDocumento.NFe,
                tpEmis = TipoEmissao.teNormal,
                VersaoNfeConsultaProtocolo = VersaoServico.Versao400,
                VersaoRecepcaoEventoCceCancelamento = VersaoServico.Versao400,
                ContribuinteExclusivoIbsCbsSemIe = true
            };

            Assert.Contains("svrs.rs.gov.br", Enderecador.ObterUrlServico(ServicoNFe.NfeConsultaProtocolo, configuracao));
            Assert.Contains("svrs.rs.gov.br", Enderecador.ObterUrlServico(ServicoNFe.RecepcaoEventoCancelmento, configuracao));
        }

        /// <summary>
        /// Dada NFC-e, quando a opcao exclusiva esta ativa, entao preserva a rota normal.
        /// </summary>
        [Fact]
        public void DadaNfce_QuandoOpcaoExclusivaEstaAtiva_EntaoPreservaRotaNormal()
        {
            var configuracao = new ConfiguracaoServico
            {
                cUF = Estado.SP,
                tpAmb = TipoAmbiente.Producao,
                ModeloDocumento = ModeloDocumento.NFCe,
                tpEmis = TipoEmissao.teNormal,
                VersaoNFeAutorizacao = VersaoServico.Versao400,
                ContribuinteExclusivoIbsCbsSemIe = true
            };

            var url = Enderecador.ObterUrlServico(ServicoNFe.NFeAutorizacao, configuracao);
            Assert.DoesNotContain("svrs.rs.gov.br", url);
        }

        /// <summary>
        /// Dado emitente comum, quando autoriza NF-e, entao preserva a rota de sua UF.
        /// </summary>
        [Fact]
        public void DadoEmitenteComum_QuandoAutorizaNFe_EntaoPreservaRotaDaUf()
        {
            var configuracao = new ConfiguracaoServico
            {
                cUF = Estado.SP,
                tpAmb = TipoAmbiente.Producao,
                ModeloDocumento = ModeloDocumento.NFe,
                tpEmis = TipoEmissao.teNormal,
                VersaoNFeAutorizacao = VersaoServico.Versao400
            };

            var url = Enderecador.ObterUrlServico(ServicoNFe.NFeAutorizacao, configuracao);
            Assert.Equal("https://nfe.fazenda.sp.gov.br/ws/nfeautorizacao4.asmx", url);
        }
    }

    public class EstadosData : TheoryData<Estado, TipoAmbiente, ServicoNFe>
    {
        public EstadosData()
        {
            var todosOsEstados = Enum.GetValues(typeof(Estado)).Cast<Estado>().ToList();
            todosOsEstados.Remove(Estado.AN);
            todosOsEstados.Remove(Estado.EX);
            todosOsEstados.Remove(Estado.PA);

            var tiposAmbiente = Enum.GetValues(typeof(TipoAmbiente)).Cast<TipoAmbiente>().ToList();
            var servicosAutorizacao = new[] {ServicoNFe.NFeAutorizacao, ServicoNFe.NFeRetAutorizacao};

            foreach (var tipoAmbiente in tiposAmbiente)
                foreach (var estado in todosOsEstados)
                    foreach (var servico in servicosAutorizacao)
                        Add(estado, tipoAmbiente, servico);

        }
    }

    public class SvcAnData : TheoryData<Estado, TipoAmbiente, ServicoNFe>
    {
        public SvcAnData()
        {
            var tiposAmbiente = Enum.GetValues(typeof(TipoAmbiente)).Cast<TipoAmbiente>().ToList();
            var servicosAutorizacao = new[] { ServicoNFe.NFeAutorizacao, ServicoNFe.NFeRetAutorizacao };

            foreach (var tipoAmbiente in tiposAmbiente)
                foreach (var estado in Enderecador.EstadosQueUsamSvcAnParaNfe())
                    foreach (var servico in servicosAutorizacao)
                        Add(estado, tipoAmbiente, servico);
        }
    }

    public class SvcRsData : TheoryData<Estado, TipoAmbiente, ServicoNFe>
    {
        public SvcRsData()
        {
            var tiposAmbiente = Enum.GetValues(typeof(TipoAmbiente)).Cast<TipoAmbiente>().ToList();
            var servicosAutorizacao = new[] { ServicoNFe.NFeAutorizacao, ServicoNFe.NFeRetAutorizacao };

            foreach (var tipoAmbiente in tiposAmbiente)
                foreach (var estado in Enderecador.EstadosQueUsamSvcRsParaNfe())
                    foreach (var servico in servicosAutorizacao)
                        Add(estado, tipoAmbiente, servico);
        }
    }
}
