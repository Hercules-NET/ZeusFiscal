using System;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using NFe.Classes.Servicos.ConsultaCadastro;
using NFe.Classes.Servicos.Tipos;
using NFe.Servicos;
using NFe.Utils.ConsultaCadastro;
using NFe.Utils.Testes.Assinatura;
using Xunit;
#if NETFRAMEWORK
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
#else
using System.Threading.Tasks;
using CTe.CTeOSDocumento.Common;
using DFe.Wsdl.Common;
#endif

namespace NFe.Utils.Testes.ConsultaCadastro
{
    /// <summary>
    /// CadConsultaCadastro 4.00 da SEFAZ-MG: o retorno vem no elemento consultaCadastro4Result (as demais UFs usam nfeResultMsg)
    /// e a raiz do retConsCad fica no namespace do WSDL, só o infCons vem no namespace da NF-e.
    /// </summary>
    public class ConsultaCadastroMgTestes
    {
        private const string NamespaceNFe = "http://www.portalfiscal.inf.br/nfe";
        private const string NamespaceWsdl = "http://www.portalfiscal.inf.br/nfe/wsdl/CadConsultaCadastro4";
        private const string UrlProducaoMg = "https://nfe.fazenda.mg.gov.br/nfe2/services/CadConsultaCadastro4";

        // Estrutura, prefixos e namespaces de uma resposta da SEFAZ-MG em produção; os dados do contribuinte são fictícios
        private const string InfCons = "<infCons xmlns=\"" + NamespaceNFe + "\"><verAplic>W-3.4.52</verAplic><cStat>111</cStat>"
            + "<xMotivo>Consulta cadastro com uma ocorrencia</xMotivo><UF>MG</UF><CNPJ>11222333000181</CNPJ><dhCons>2026-12-11T08:51:42</dhCons><cUF>31</cUF>"
            + "<infCad><IE>0012345670089</IE><CNPJ>11222333000181</CNPJ><UF>MG</UF><cSit>1</cSit><indCredNFe>2</indCredNFe><indCredCTe>0</indCredCTe>"
            + "<xNome>EMPRESA FICTICIA DE TESTES LTDA</xNome><xFant>FICTICIA TESTES</xFant><xRegApur>EMPRESA OPTANTE PELO SIMPLES NACIONAL</xRegApur>"
            + "<CNAE>4711302</CNAE><dIniAtiv>2020-01-15</dIniAtiv><dUltSit>2020-01-15</dUltSit><IEAtual>0012345670089</IEAtual>"
            + "<ender><xLgr>RUA DOS TESTES</xLgr><nro>100</nro><xCpl>SALA 02</xCpl><xBairro>CENTRO</xBairro><cMun>3106200</cMun><xMun>BELO HORIZONTE</xMun>"
            + "<CEP>30110000</CEP></ender></infCad></infCons>";

        private const string RespostaSoapMg = "<?xml version='1.0' encoding='UTF-8'?><S:Envelope xmlns:S=\"http://www.w3.org/2003/05/soap-envelope\">"
            + "<S:Header><nfeCabecMsg xmlns=\"" + NamespaceWsdl + "\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:nil=\"true\"/></S:Header>"
            + "<S:Body><consultaCadastro4Result xmlns=\"" + NamespaceWsdl + "\"><retConsCad xmlns:ns2=\"" + NamespaceNFe + "\" versao=\"2.00\">"
            + InfCons + "</retConsCad></consultaCadastro4Result></S:Body></S:Envelope>";

        [Fact(DisplayName = "retConsCad -> Raiz no namespace do WSDL (MG) -> Desserializa")]
        public void CarregarDeXmlString_ComRaizNoNamespaceDoWsdl_Desserializa()
        {
            var xml = "<retConsCad xmlns:ns2=\"" + NamespaceNFe + "\" versao=\"2.00\" xmlns=\"" + NamespaceWsdl + "\">" + InfCons + "</retConsCad>";

            var retorno = new retConsCad().CarregarDeXmlString(xml);

            ValidarRetornoMg(retorno);
        }

        [Fact(DisplayName = "retConsCad -> Raiz no namespace da NF-e -> Continua desserializando")]
        public void CarregarDeXmlString_ComRaizNoNamespaceDaNFe_Desserializa()
        {
            var xml = "<retConsCad versao=\"2.00\" xmlns=\"" + NamespaceNFe + "\">" + InfCons + "</retConsCad>";

            var retorno = new retConsCad().CarregarDeXmlString(xml);

            ValidarRetornoMg(retorno);
        }

        [Theory(DisplayName = "MG -> Consulta Cadastro -> Versão automática 4.00 com a URL do CadConsultaCadastro4")]
        [InlineData(TipoAmbiente.Producao, UrlProducaoMg)]
        [InlineData(TipoAmbiente.Homologacao, "https://hnfe.fazenda.mg.gov.br/nfe2/services/CadConsultaCadastro4")]
        public void DeveEmitenteDeMgUsarConsultaCadastro4(TipoAmbiente tipoAmbiente, string urlEsperada)
        {
            var configuracao = Configuracao(Estado.MG, tipoAmbiente);

            Assert.Equal(VersaoServico.Versao400, configuracao.VersaoNfeConsultaCadastro);
            Assert.Equal(urlEsperada, Enderecos.Enderecador.ObterUrlServico(ServicoNFe.NfeConsultaCadastro, configuracao, "MG"));
        }

        [Theory(DisplayName = "Consulta Cadastro 4.00 -> Cliente escolhido pela UF consultada")]
        [InlineData(Estado.MG, "MG", typeof(Wsdl.ConsultaCadastro.MG.CadConsultaCadastro4))]
        [InlineData(Estado.MG, null, typeof(Wsdl.ConsultaCadastro.MG.CadConsultaCadastro4))]
        [InlineData(Estado.CE, "MG", typeof(Wsdl.ConsultaCadastro.MG.CadConsultaCadastro4))]
        [InlineData(Estado.CE, null, typeof(Wsdl.ConsultaCadastro.DEMAIS_UFs.CadConsultaCadastro4))]
        [InlineData(Estado.MG, "CE", typeof(Wsdl.ConsultaCadastro.DEMAIS_UFs.CadConsultaCadastro4))]
        [InlineData(Estado.SP, "MG", typeof(Wsdl.ConsultaCadastro.MG.CadConsultaCadastro4))]
        [InlineData(Estado.MG, "SP", typeof(Wsdl.ConsultaCadastro.DEMAIS_UFs.CadConsultaCadastro4))]
        [InlineData(Estado.SP, "SP", typeof(Wsdl.ConsultaCadastro.DEMAIS_UFs.CadConsultaCadastro4))]
        [InlineData(Estado.SP, null, typeof(Wsdl.ConsultaCadastro.DEMAIS_UFs.CadConsultaCadastro4))]
        public void DeveCriarClienteDaConsultaCadastro4PelaUfConsultada(Estado ufEmitente, string ufConsultada, Type clienteEsperado)
        {
            var configuracao = Configuracao(ufEmitente, TipoAmbiente.Producao);

            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                var cliente = ServicoNfeFactory.CriaWsdlOutros(ServicoNFe.NfeConsultaCadastro, configuracao, certificado, ufConsultada);

                Assert.IsType(clienteEsperado, cliente);
            }
        }

        [Theory]
        [InlineData(Estado.SP, "CE", VersaoServico.Versao200, typeof(Wsdl.ConsultaCadastro.CE.CadConsultaCadastro2))]
        [InlineData(Estado.SP, "CE", VersaoServico.Versao310, typeof(Wsdl.ConsultaCadastro.CE.CadConsultaCadastro2))]
        [InlineData(Estado.CE, "SP", VersaoServico.Versao200, typeof(Wsdl.ConsultaCadastro.DEMAIS_UFs.CadConsultaCadastro2))]
        [InlineData(Estado.CE, null, VersaoServico.Versao200, typeof(Wsdl.ConsultaCadastro.CE.CadConsultaCadastro2))]
        public void DeveEscolherClienteLegadoPelaUfConsultada(Estado emitente, string destino, VersaoServico versao, Type esperado)
        {
            var configuracao = Configuracao(emitente, TipoAmbiente.Producao);
            configuracao.VersaoNfeConsultaCadastro = versao;

            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                var cliente = ServicoNfeFactory.CriaWsdlOutros(ServicoNFe.NfeConsultaCadastro, configuracao, certificado, destino);
                Assert.IsType(esperado, cliente);
            }
        }

        [Fact(DisplayName = "Consulta Cadastro 2.00 -> MG -> Continua com o cliente CadConsultaCadastro2")]
        public void DeveConsultaCadastro2DeMgContinuarComOClienteDaVersao2()
        {
            var configuracao = Configuracao(Estado.MG, TipoAmbiente.Producao);
            configuracao.VersaoNfeConsultaCadastro = VersaoServico.Versao200;

            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                var cliente = ServicoNfeFactory.CriaWsdlOutros(ServicoNFe.NfeConsultaCadastro, configuracao, certificado, "MG");

                Assert.IsType<Wsdl.ConsultaCadastro.DEMAIS_UFs.CadConsultaCadastro2>(cliente);
            }
        }

#if NETFRAMEWORK
        [Fact(DisplayName = "MG -> Cliente CadConsultaCadastro4 (.NET Framework) -> Lê o retorno em consultaCadastro4Result")]
        public void DeveClienteDeMgLerRespostaEmConsultaCadastro4Result()
        {
            var porta = ObterPortaLivre();
            var url = "http://localhost:" + porta + "/nfe2/services/CadConsultaCadastro4";

            using (var servidor = new HttpListener())
            using (var certificado = CertificadoDeTeste.CriarEmMemoria())
            {
                servidor.Prefixes.Add("http://localhost:" + porta + "/");
                servidor.Start();
                var atendimento = Task.Run(() => Responder(servidor.GetContext(), RespostaSoapMg));

                var pedido = new XmlDocument();
                pedido.LoadXml("<ConsCad versao=\"2.00\" xmlns=\"" + NamespaceNFe + "\"><infCons><xServ>CONS-CAD</xServ><UF>MG</UF><CNPJ>11222333000181</CNPJ></infCons></ConsCad>");

                var cliente = new Wsdl.ConsultaCadastro.MG.CadConsultaCadastro4(url, certificado, 30000);
                var retorno = cliente.Execute(pedido);
                atendimento.Wait();

                Assert.Equal("retConsCad", retorno.LocalName);
                ValidarRetornoMg(new retConsCad().CarregarDeXmlString(retorno.OuterXml));
            }
        }

        private static void Responder(HttpListenerContext contexto, string resposta)
        {
            var corpo = Encoding.UTF8.GetBytes(resposta);
            contexto.Response.ContentType = "application/soap+xml; charset=utf-8";
            contexto.Response.ContentLength64 = corpo.Length;
            contexto.Response.OutputStream.Write(corpo, 0, corpo.Length);
            contexto.Response.Close();
        }

        private static int ObterPortaLivre()
        {
            var escuta = new TcpListener(IPAddress.Loopback, 0);
            escuta.Start();
            try
            {
                return ((IPEndPoint)escuta.LocalEndpoint).Port;
            }
            finally
            {
                escuta.Stop();
            }
        }
#else
        [Fact(DisplayName = "MG -> NfeConsultaCadastro -> Lê o retorno em consultaCadastro4Result")]
        public void DeveNfeConsultaCadastroLerRespostaDeMg()
        {
            var transporte = new RequestSefazComRespostaFixa(RespostaSoapMg);
            ConfiguracaoServicoWSDL.SetRequestSefazFactory(() => transporte);

            try
            {
                using (var certificado = CertificadoDeTeste.CriarEmMemoria())
                using (var servico = new ServicosNFe(Configuracao(Estado.MG, TipoAmbiente.Producao), certificado))
                {
                    var retorno = servico.NfeConsultaCadastro("MG", ConsultaCadastroTipoDocumento.Cnpj, "11222333000181");

                    Assert.Equal(UrlProducaoMg, transporte.Url);
                    Assert.Equal(NamespaceWsdl + "/consultaCadastro", transporte.ActionUrn);
                    ValidarRetornoMg(retorno.Retorno);
                    ValidarRetornoMg(new retConsCad().CarregarDeXmlString(retorno.RetornoCompletoStr));
                }
            }
            finally
            {
                if (Environment.Version.Major >= 9)
                    ConfiguracaoServicoWSDL.SetRequestSefazFactory(() => new RequestSefazHttpClientHandler());
                else
                    ConfiguracaoServicoWSDL.SetRequestSefazFactory(() => new RequestSefazDefault());
            }
        }

        /// <summary>
        /// Substitui o envio à SEFAZ: guarda o destino da requisição e devolve sempre a mesma resposta
        /// </summary>
        private sealed class RequestSefazComRespostaFixa : IRequestSefaz
        {
            private readonly string _resposta;

            public RequestSefazComRespostaFixa(string resposta)
            {
                _resposta = resposta;
            }

            public string Url { get; private set; }

            public string ActionUrn { get; private set; }

            public XmlDocument SerealizeDocument<T>(T soapEnvelope)
            {
                return new RequestSefazHttpClientHandler().SerealizeDocument(soapEnvelope);
            }

            public string SendRequest(XmlDocument xmlEnvelop, X509Certificate2 certificadoDigital, string url, int timeOut, TipoEvento? tipoEvento = null, string actionUrn = "")
            {
                Url = url;
                ActionUrn = actionUrn;
                return _resposta;
            }

            public Task<string> SendRequestAsync(XmlDocument xmlEnvelop, X509Certificate2 certificadoDigital, string url, int timeOut, TipoEvento? tipoEvento = null, string actionUrn = "")
            {
                return Task.FromResult(SendRequest(xmlEnvelop, certificadoDigital, url, timeOut, tipoEvento, actionUrn));
            }
        }
#endif

        private static ConfiguracaoServico Configuracao(Estado ufEmitente, TipoAmbiente tipoAmbiente)
        {
            return new ConfiguracaoServico
            {
                DefineVersaoServicosAutomaticamente = true,
                ModeloDocumento = ModeloDocumento.NFe,
                tpEmis = TipoEmissao.teNormal,
                VersaoLayout = VersaoServico.Versao400,
                cUF = ufEmitente,
                tpAmb = tipoAmbiente,
                TimeOut = 30000,
                ValidarSchemas = false,
                SalvarXmlServicos = false
            };
        }

        private static void ValidarRetornoMg(retConsCad retorno)
        {
            Assert.Equal("2.00", retorno.versao);

            var infCons = retorno.infCons;
            Assert.NotNull(infCons);
            Assert.Equal(111, infCons.cStat);
            Assert.Equal(Estado.MG, infCons.cUF);
            Assert.Equal("11222333000181", infCons.CNPJ);
            Assert.Equal("0012345670089", infCons.infCad.IE);
            Assert.Equal(SituacaoContribuinte.Habilitado, infCons.infCad.cSit);
            Assert.Equal("EMPRESA FICTICIA DE TESTES LTDA", infCons.infCad.xNome);
            Assert.Equal("RUA DOS TESTES", infCons.infCad.ender.xLgr);
            Assert.Equal("30110000", infCons.infCad.ender.CEP);
        }
    }
}
