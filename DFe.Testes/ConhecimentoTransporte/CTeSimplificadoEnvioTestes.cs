using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using CTe.Classes;
using CTe.Classes.Informacoes.infCTeNormal;
using CTe.Classes.Informacoes.infCTeNormal.infModals;
using CTe.Classes.Informacoes.infCTeNormal.infModals.aereos;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Servicos.Tipos;
using CTe.CTeOSDocumento.Common;
using CTe.CTeOSDocumento.Soap;
using CTe.CTeSimplificado;
using CTe.CTeSimplificado.Informacoes.Detalhe;
using CTe.CTeSimplificado.Retorno;
using CTe.Servicos.DistribuicaoDFe;
using CTe.Servicos.Enderecos.Helpers;
using CTe.Servicos.Recepcao;
using CTe.Utils.CTe;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using DFe.Wsdl.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DFe.Testes.ConhecimentoTransporte
{
    /// <summary>
    /// Envio do CT-e Simplificado pelo CTeRecepcaoSimpV4: endereços, envelope, assinatura, QR Code, validação e retorno.
    /// A requisição é capturada por um IRequestSefaz falso: nada sai para a rede
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public class CTeSimplificadoEnvioTestes
    {
        private const string NamespaceServico = "http://www.portalfiscal.inf.br/cte/wsdl/CTeRecepcaoSimpV4";
        private const string TextoHomologacao = "CTE EMITIDO EM AMBIENTE DE HOMOLOGACAO - SEM VALOR FISCAL";

        private const string SvrsHomologacao = "https://cte-homologacao.svrs.rs.gov.br/ws/CTeRecepcaoSimpV4/CTeRecepcaoSimpV4.asmx";
        private const string SvrsProducao = "https://cte.svrs.rs.gov.br/ws/CTeRecepcaoSimpV4/CTeRecepcaoSimpV4.asmx";
        private const string SvspHomologacao = "https://homologacao.nfe.fazenda.sp.gov.br/CTeWS/WS/CTeRecepcaoSimpV4.asmx";
        private const string SvspProducao = "https://nfe.fazenda.sp.gov.br/CTeWS/WS/CTeRecepcaoSimpV4.asmx";

        private static readonly XNamespace Ns = "http://www.portalfiscal.inf.br/cte";
        private static readonly XNamespace NsSoap = "http://www.w3.org/2003/05/soap-envelope";

        private IRequestSefaz _requestOriginal;
        private RequestSefazFalso _sefaz;

        [TestInitialize]
        public void Inicializar()
        {
            _requestOriginal = ConfiguracaoServicoWSDL.GetRequestSefaz();
            _sefaz = new RequestSefazFalso();
            ConfiguracaoServicoWSDL.SetRequestSefazFactory(() => _sefaz);
        }

        [TestCleanup]
        public void Finalizar()
        {
            var original = _requestOriginal;
            ConfiguracaoServicoWSDL.SetRequestSefazFactory(() => original);
        }

        [TestMethod]
        public void Url_DeCadaUfEAmbiente_IgualAoPortalNacional()
        {
            var proprias = new Dictionary<Estado, string[]>
            {
                { Estado.MT, new[] { "https://homologacao.sefaz.mt.gov.br/cte-ws/services/CTeRecepcaoSimpV4", "https://cte.sefaz.mt.gov.br/cte-ws/services/CTeRecepcaoSimpV4" } },
                { Estado.MS, new[] { "https://homologacao.cte.ms.gov.br/ws/CTeRecepcaoSimpV4", "https://producao.cte.ms.gov.br/ws/CTeRecepcaoSimpV4" } },
                { Estado.MG, new[] { "https://hcte.fazenda.mg.gov.br/cte/services/CTeRecepcaoSimpV4", "https://cte.fazenda.mg.gov.br/cte/services/CTeRecepcaoSimpV4" } },
                { Estado.PR, new[] { "https://homologacao.cte.fazenda.pr.gov.br/cte4/CTeRecepcaoSimpV4", "https://cte.fazenda.pr.gov.br/cte4/CTeRecepcaoSimpV4" } }
            };
            var svrs = new[]
            {
                Estado.AC, Estado.AL, Estado.AM, Estado.BA, Estado.CE, Estado.DF, Estado.ES, Estado.GO, Estado.MA, Estado.PA,
                Estado.PB, Estado.PI, Estado.RJ, Estado.RN, Estado.RO, Estado.RS, Estado.SC, Estado.SE, Estado.TO
            };
            var svsp = new[] { Estado.SP, Estado.AP, Estado.PE, Estado.RR };

            var esperadas = new Dictionary<Estado, string[]>(proprias);
            foreach (var uf in svrs) esperadas.Add(uf, new[] { SvrsHomologacao, SvrsProducao });
            foreach (var uf in svsp) esperadas.Add(uf, new[] { SvspHomologacao, SvspProducao });
            Assert.AreEqual(27, esperadas.Count);

            foreach (var esperada in esperadas)
            {
                Assert.AreEqual(esperada.Value[0], ObterUrl(esperada.Key, TipoAmbiente.Homologacao, tpEmis.teNormal), esperada.Key.ToString());
                Assert.AreEqual(esperada.Value[1], ObterUrl(esperada.Key, TipoAmbiente.Producao, tpEmis.teNormal), esperada.Key.ToString());
            }
        }

        [TestMethod]
        public void Url_EmContingenciaSVC_IgualAoPortalNacional()
        {
            Assert.AreEqual(SvrsHomologacao, ObterUrl(Estado.SP, TipoAmbiente.Homologacao, tpEmis.teSVCRS));
            Assert.AreEqual(SvrsProducao, ObterUrl(Estado.SP, TipoAmbiente.Producao, tpEmis.teSVCRS));
            Assert.AreEqual(SvspHomologacao, ObterUrl(Estado.RS, TipoAmbiente.Homologacao, tpEmis.teSVCSP));
            Assert.AreEqual(SvspProducao, ObterUrl(Estado.RS, TipoAmbiente.Producao, tpEmis.teSVCSP));
        }

        [TestMethod]
        public void SoapAction_SegueOWsdl()
        {
            Assert.AreEqual(NamespaceServico + "/cteRecepcaoSimp", new SoapUrls().GetSoapUrl(TipoEvento.CTeRecepcaoSimpV4));
        }

        [TestMethod]
        public void Envio_MontaEnvelopeCompactadoComOXmlAssinado()
        {
            var cte = CTeSimplificadoTestes.CriarCompleto();
            _sefaz.Resposta = RespostaAutorizada();

            Enviar(cte, ApoioCTeTestes.CriarConfiguracao(Estado.MT));

            Assert.AreEqual(1, _sefaz.Requisicoes);
            Assert.AreEqual("https://homologacao.sefaz.mt.gov.br/cte-ws/services/CTeRecepcaoSimpV4", _sefaz.Url);
            Assert.AreEqual(TipoEvento.CTeRecepcaoSimpV4, _sefaz.TipoEvento);
            Assert.IsTrue(_sefaz.Certificado.HasPrivateKey);

            var envelope = _sefaz.Envelope;
            Assert.AreEqual(NsSoap + "Envelope", envelope.Name);
            var corpo = envelope.Elements().Single();
            Assert.AreEqual(NsSoap + "Body", corpo.Name);
            var dados = corpo.Elements().Single();
            Assert.AreEqual(XName.Get("cteDadosMsg", NamespaceServico), dados.Name);
            Assert.IsFalse(dados.HasElements);

            Assert.AreEqual(cte.ObterXmlString(), _sefaz.XmlEnviado);
            StringAssert.StartsWith(_sefaz.XmlEnviado, "<CTeSimp xmlns=\"http://www.portalfiscal.inf.br/cte\">");
        }

        [TestMethod]
        public void Envio_XmlAssinado_ValidoNoSchemaEComAssinaturaVerificada()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarCompleto();
            cte.Signature = null;

            Enviar(cte);

            var erros = CTeSimplificadoTestes.Validar(_sefaz.XmlEnviado);
            Assert.AreEqual(string.Empty, erros, erros);
            Assert.IsTrue(AssinaturaConfere(_sefaz.XmlEnviado));
            Assert.IsFalse(AssinaturaConfere(_sefaz.XmlEnviado.Replace("<vTPrest>1000.00</vTPrest>", "<vTPrest>1000.01</vTPrest>")));
        }

        [TestMethod]
        public void Envio_ComAcentosEEComercial_MantemAAssinaturaValida()
        {
            const string nome = "TRANSPORTES JOÃO & FILHOS <AÇÃO>";
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarCompleto();
            cte.infCte.emit.xNome = nome;
            cte.infCte.compl.xObs = "Observação: peças \"frágeis\" & líquidos, 25º C";

            Enviar(cte);

            StringAssert.Contains(_sefaz.XmlEnviado, "JOÃO &amp; FILHOS");
            var erros = CTeSimplificadoTestes.Validar(_sefaz.XmlEnviado);
            Assert.AreEqual(string.Empty, erros, erros);
            Assert.IsTrue(AssinaturaConfere(_sefaz.XmlEnviado));
            Assert.AreEqual(nome, CTeSimp.LoadXmlString(_sefaz.XmlEnviado).infCte.emit.xNome);
        }

        [TestMethod]
        public void Envio_RespostaComSoapFault_LancaErroClaro()
        {
            _sefaz.Resposta = _ =>
                "<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body><soap:Fault>" +
                "<soap:Code><soap:Value>soap:Receiver</soap:Value></soap:Code>" +
                "<soap:Reason><soap:Text xml:lang=\"pt-BR\">Erro interno</soap:Text></soap:Reason>" +
                "</soap:Fault></soap:Body></soap:Envelope>";
            var cte = CTeSimplificadoTestes.CriarMinimo();

            var erro = CapturarErro(() => Enviar(cte));

            Assert.IsInstanceOfType(erro, typeof(InvalidOperationException));
            StringAssert.Contains(erro.Message, "retCTeSimp");
            StringAssert.Contains(erro.Message, cte.Chave());
        }

        [TestMethod]
        public void Envio_ComQrCodeDesligadoNaConfiguracao_GeraOQrCode()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var configuracao = ApoioCTeTestes.CriarConfiguracao();
            configuracao.IsAdicionaQrCode = false;
            var cte = CTeSimplificadoTestes.CriarMinimo();

            Enviar(cte, configuracao);

            StringAssert.EndsWith(QrCodeEnviado(), "?chCTe=" + cte.Chave() + "&tpAmb=2");
        }

        [TestMethod]
        public void Envio_SemTomador_AcusaErroDeSchema()
        {
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.toma = null;

            var erro = CapturarErro(() => Enviar(cte));

            StringAssert.Contains(erro.Message, "Erros da validação");
            StringAssert.Contains(erro.Message, "toma");
            Assert.AreEqual(0, _sefaz.Requisicoes);
        }

        [TestMethod]
        public void Envio_SubstituicaoEmSVC_RecusaAntesDeAssinar()
        {
            foreach (var tipoEmissao in new[] { tpEmis.teSVCRS, tpEmis.teSVCSP })
            {
                var cte = CTeSimplificadoTestes.CriarMinimo();
                cte.infCte.ide.tpCTe = tpCTe.SubstitutoSimplificado;
                cte.Signature = null;

                var erro = CapturarErro(() => Enviar(cte, ApoioCTeTestes.CriarConfiguracao(tipoEmissao: tipoEmissao)));

                Assert.IsInstanceOfType(erro, typeof(InvalidOperationException));
                StringAssert.Contains(erro.Message, "tpCTe 6");
                Assert.IsNull(cte.Signature);
                Assert.AreEqual(0, _sefaz.Requisicoes);
            }
        }

        [TestMethod]
        public void Envio_Autorizado_CarregaORetornoEMontaOProc()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarMinimo();

            var retorno = Enviar(cte);

            Assert.AreEqual(100, retorno.cStat);
            Assert.AreEqual(100, retorno.protCTe.infProt.cStat);
            Assert.AreEqual("135260000000001", retorno.protCTe.infProt.nProt);
            Assert.AreEqual(cte.Chave(), retorno.protCTe.infProt.chCTe);
            Assert.AreEqual(_sefaz.XmlEnviado, retorno.EnvioXmlString);
            StringAssert.StartsWith(retorno.RetornoXmlString, "<retCTeSimp");

            var xmlProc = new procCTeSimp { CTeSimp = cte, protCTe = retorno.protCTe }.ObterXmlString();

            var erros = CTeSimplificadoTestes.Validar(xmlProc);
            Assert.AreEqual(string.Empty, erros, erros);
            var lido = new procCTeSimp().CarregarDeXmlString(xmlProc);
            Assert.AreEqual(cte.Chave(), lido.CTeSimp.Chave());
            Assert.AreEqual("135260000000001", lido.protCTe.infProt.nProt);
        }

        [TestMethod]
        public void Envio_RespostaComPrefixo_CarregaORetorno()
        {
            _sefaz.Resposta = xmlEnviado => ComPrefixo(RespostaAutorizada()(xmlEnviado));
            var cte = CTeSimplificadoTestes.CriarMinimo();

            var retorno = Enviar(cte);

            StringAssert.StartsWith(retorno.RetornoXmlString, "<cte:retCTeSimp");
            Assert.AreEqual(100, retorno.cStat);
            Assert.AreEqual(100, retorno.protCTe.infProt.cStat);
            Assert.AreEqual(cte.Chave(), retorno.protCTe.infProt.chCTe);
        }

        [TestMethod]
        public async Task Distribuicao_RespostaComPrefixo_CarregaORetorno()
        {
            _sefaz.Resposta = _ => ComPrefixo(Envelopar(
                "<retDistDFeInt xmlns=\"http://www.portalfiscal.inf.br/cte\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>TESTE</verAplic>" +
                "<cStat>137</cStat><xMotivo>Nenhum documento localizado</xMotivo><dhResp>2026-12-15T10:35:00-03:00</dhResp>" +
                "<ultNSU>000000000000000</ultNSU><maxNSU>000000000000000</maxNSU></retDistDFeInt>"));
            var servico = new ServicoCTeDistribuicaoDFe(ApoioCTeTestes.CriarConfiguracao());

            Assert.AreEqual(137, servico.CTeDistDFeInteresse("35", "11222333000181").Retorno.cStat);
            Assert.AreEqual(137, (await servico.CTeDistDFeInteresseAsync("35", "11222333000181")).Retorno.cStat);
        }

        [TestMethod]
        public void Envio_Rejeitado_CarregaORetornoSemProtocolo()
        {
            _sefaz.Resposta = _ => Envelopar(
                "<retCTeSimp xmlns=\"http://www.portalfiscal.inf.br/cte\" versao=\"4.00\"><tpAmb>2</tpAmb><cUF>35</cUF>" +
                "<verAplic>TESTE</verAplic><cStat>215</cStat><xMotivo>Rejeicao: Falha no schema XML</xMotivo></retCTeSimp>");

            var retorno = Enviar(CTeSimplificadoTestes.CriarMinimo());

            Assert.AreEqual(215, retorno.cStat);
            Assert.AreEqual("Rejeicao: Falha no schema XML", retorno.xMotivo);
            Assert.IsNull(retorno.protCTe);
        }

        [TestMethod]
        public void Envio_EmHomologacao_TrocaONomeDoTomador()
        {
            _sefaz.Resposta = RespostaAutorizada();

            Enviar(CTeSimplificadoTestes.CriarMinimo());

            Assert.AreEqual(TextoHomologacao, NomeDoTomadorEnviado());
        }

        [TestMethod]
        public void Envio_EmProducao_MantemONomeDoTomador()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.ide.tpAmb = TipoAmbiente.Producao;

            Enviar(cte, ApoioCTeTestes.CriarConfiguracao(ambiente: TipoAmbiente.Producao));

            Assert.AreEqual("TOMADOR TESTE", NomeDoTomadorEnviado());
            Assert.AreEqual(SvspProducao, _sefaz.Url);
        }

        [TestMethod]
        public void Envio_ComLayout300NaConfiguracao_UsaOsEnderecosV400()
        {
            _sefaz.Resposta = RespostaAutorizada();

            Enviar(CTeSimplificadoTestes.CriarMinimo(), ApoioCTeTestes.CriarConfiguracao(Estado.MG, versaoLayout: versao.ve300));

            Assert.AreEqual("https://hcte.fazenda.mg.gov.br/cte/services/CTeRecepcaoSimpV4", _sefaz.Url);
            StringAssert.StartsWith(QrCodeEnviado(), "https://portalcte.fazenda.mg.gov.br/portalcte/sistema/qrcode.xhtml?chCTe=");
        }

        [TestMethod]
        public void Envio_EmitenteComCPF_CompletaAChaveComZeros()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.emit.CNPJ = null;
            cte.infCte.emit.CPF = "11144477735";
            cte.infCte.ide.serie = 920;

            Enviar(cte);

            Assert.AreEqual("00011144477735", cte.Chave().Substring(6, 14));
            Assert.IsTrue(ChaveFiscal.ChaveValida(cte.Chave()));
        }

        [TestMethod]
        public void QrCode_EmissaoNormal_NaoTemSign()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarMinimo();

            Enviar(cte);

            Assert.AreEqual(
                "https://homologacao.nfe.fazenda.sp.gov.br/CTeConsulta/qrCode?chCTe=" + cte.Chave() + "&tpAmb=2",
                QrCodeEnviado());
        }

        [TestMethod]
        public void QrCode_EmSVC_UsaAUrlDaUfDoEmitenteSemSign()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarMinimo();

            Enviar(cte, ApoioCTeTestes.CriarConfiguracao(tipoEmissao: tpEmis.teSVCRS));

            Assert.AreEqual(SvrsHomologacao, _sefaz.Url);
            Assert.AreEqual("7", cte.Chave().Substring(34, 1));
            Assert.AreEqual(
                "https://homologacao.nfe.fazenda.sp.gov.br/CTeConsulta/qrCode?chCTe=" + cte.Chave() + "&tpAmb=2",
                QrCodeEnviado());
        }

        [TestMethod]
        public void QrCode_EmContingenciaOffline_TemSignDaChave()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.ide.dhCont = cte.infCte.ide.dhEmi;
            cte.infCte.ide.xJust = "FALHA DE COMUNICACAO COM A SEFAZ";

            Enviar(cte, ApoioCTeTestes.CriarConfiguracao(tipoEmissao: tpEmis.teOffLine));

            var erros = CTeSimplificadoTestes.Validar(_sefaz.XmlEnviado);
            Assert.AreEqual(string.Empty, erros, erros);
            Assert.AreEqual("2", cte.Chave().Substring(34, 1));

            var partes = QrCodeEnviado().Split(new[] { "&sign=" }, StringSplitOptions.None);
            Assert.AreEqual(2, partes.Length);
            StringAssert.EndsWith(partes[0], "?chCTe=" + cte.Chave() + "&tpAmb=2");
            using (var chavePublica = _sefaz.Certificado.GetRSAPublicKey())
                Assert.IsTrue(chavePublica.VerifyData(
                    System.Text.Encoding.UTF8.GetBytes(cte.Chave()), Convert.FromBase64String(partes[1]), HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1));
        }

        [TestMethod]
        public void QrCode_Desligado_NaoGeraOGrupo()
        {
            Assert.IsNull(CTeSimplificadoTestes.CriarMinimo().QrCode(null, null, false, "https://exemplo.gov.br"));
        }

        [TestMethod]
        public void ValidaSchema_ComCadaModal_AceitaOValido()
        {
            var configuracao = ApoioCTeTestes.CriarConfiguracao();
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.ValidaSchema(configuracao);

            cte.infCte.ide.modal = modal.aereo;
            cte.infCte.infModal.ContainerModal = new aereo
            {
                dPrevAereo = new DateTime(2026, 12, 20),
                natCarga = new natCarga { cInfManu = new List<string> { "01" } },
                tarifa = new tarifa { CL = CL.TarifaGeral, vTar = 10m }
            };
            cte.ValidaSchema(configuracao);

            cte.infCte.ide.modal = modal.aquaviario;
            cte.infCte.infModal.ContainerModal =
                new aquav { vPrest = 1000m, vAFRMM = 80m, xNavio = "NAVIO TESTE", direc = "N", irin = "IRIN1", tpNav = tpNav.Cabotagem };
            cte.ValidaSchema(configuracao);
        }

        [TestMethod]
        public void ValidaSchema_ModalInvalido_Recusa()
        {
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.infModal.ContainerModal = new rodo { RNTRC = "INVALIDO" };

            // O schema do CT-e aceita: só o schema do modal acusa o erro
            Assert.AreEqual(string.Empty, CTeSimplificadoTestes.Validar(cte.ObterXmlString()));
            var erro = CapturarErro(() => cte.ValidaSchema(ApoioCTeTestes.CriarConfiguracao()));

            StringAssert.Contains(erro.Message, "RNTRC");
        }

        [TestMethod]
        public void ValidaSchema_ModalInexistenteNoSimplificado_Recusa()
        {
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.infModal.ContainerModal = new multimodal();

            var erro = CapturarErro(() => cte.ValidaSchema(ApoioCTeTestes.CriarConfiguracao()));

            Assert.IsInstanceOfType(erro, typeof(InvalidOperationException));
        }

        [TestMethod]
        public void Envio_ComErroDeSchema_NaoChamaOWebService()
        {
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.total = null;

            var erro = CapturarErro(() => Enviar(cte));

            StringAssert.Contains(erro.Message, "Erros da validação");
            Assert.AreEqual(0, _sefaz.Requisicoes);
        }

        [TestMethod]
        public void Envio_AcimaDe512KB_NaoChamaOWebService()
        {
            _sefaz.Resposta = RespostaAutorizada();

            Enviar(CriarComNotas(6000));
            Assert.AreEqual(1, _sefaz.Requisicoes);
            var tamanho = System.Text.Encoding.UTF8.GetByteCount(_sefaz.XmlEnviado);
            Assert.IsTrue(tamanho > 400 * 1024 && tamanho <= 512 * 1024, tamanho.ToString());

            var erro = CapturarErro(() => Enviar(CriarComNotas(8000)));

            Assert.IsInstanceOfType(erro, typeof(InvalidOperationException));
            StringAssert.Contains(erro.Message, "512 KB");
            Assert.AreEqual(1, _sefaz.Requisicoes);
        }

        [TestMethod]
        public void Envio_SalvandoXml_GravaEnvioRetornoEProcEmArquivosDiferentes()
        {
            _sefaz.Resposta = RespostaAutorizada();
            var pasta = Directory.CreateTempSubdirectory("cteSimp").FullName;
            try
            {
                var configuracao = ApoioCTeTestes.CriarConfiguracao();
                configuracao.IsSalvarXml = true;
                configuracao.DiretorioSalvarXml = pasta;
                var cte = CTeSimplificadoTestes.CriarMinimo();

                var retorno = Enviar(cte, configuracao);
                new procCTeSimp { CTeSimp = cte, protCTe = retorno.protCTe }.SalvarXmlEmDisco(configuracao);

                Assert.AreEqual(cte.Chave(), CTeSimp.LoadXmlArquivo(Path.Combine(pasta, cte.Chave() + "-cte.xml")).Chave());
                Assert.AreEqual(100, retCTeSimp.LoadXml(File.ReadAllText(Path.Combine(pasta, cte.Chave() + "-ret-cte.xml"))).cStat);
                Assert.AreEqual(
                    cte.Chave(),
                    new procCTeSimp().CarregarDeArquivoXml(Path.Combine(pasta, cte.Chave() + "-cteSimpProc.xml")).protCTe.infProt.chCTe);
            }
            finally
            {
                Directory.Delete(pasta, true);
            }
        }

        [TestMethod]
        public async Task Distribuicao_ComCteSimpProc_PreencheOObjetoDoLote()
        {
            var configuracao = ApoioCTeTestes.CriarConfiguracao();
            var cte = CTeSimplificadoTestes.CriarMinimo();
            _sefaz.Resposta = RespostaAutorizada();
            var xmlProc = new procCTeSimp { CTeSimp = cte, protCTe = Enviar(cte).protCTe }.ObterXmlString();
            _sefaz.Resposta = _ => Envelopar(
                "<retDistDFeInt xmlns=\"http://www.portalfiscal.inf.br/cte\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>TESTE</verAplic>" +
                "<cStat>138</cStat><xMotivo>Documento localizado</xMotivo><dhResp>2026-12-15T10:35:00-03:00</dhResp>" +
                "<ultNSU>000000000000001</ultNSU><maxNSU>000000000000001</maxNSU><loteDistDFeInt>" +
                "<docZip NSU=\"000000000000001\" schema=\"procCTeSimp_v4.00.xsd\">" + Convert.ToBase64String(Compressao.Zip(xmlProc)) + "</docZip>" +
                "</loteDistDFeInt></retDistDFeInt>");
            var servico = new ServicoCTeDistribuicaoDFe(configuracao);

            var lote = servico.CTeDistDFeInteresse("35", "11222333000181").Retorno.loteDistDFeInt.Single();

            Assert.AreEqual(cte.Chave(), lote.cteSimpProc.protCTe.infProt.chCTe);
            Assert.AreEqual(cte.Chave(), lote.cteSimpProc.CTeSimp.Chave());
            Assert.IsNull(lote.cteProc);

            var pasta = Directory.CreateTempSubdirectory("cteSimpDist").FullName;
            try
            {
                configuracao.IsSalvarXml = true;
                configuracao.DiretorioSalvarXml = pasta;

                lote = (await servico.CTeDistDFeInteresseAsync("35", "11222333000181")).Retorno.loteDistDFeInt.Single();

                Assert.AreEqual(cte.Chave(), lote.cteSimpProc.protCTe.infProt.chCTe);
                Assert.AreEqual(cte.Chave(), lote.cteSimpProc.CTeSimp.Chave());
                Assert.IsTrue(Directory.GetFiles(pasta, "*" + cte.Chave() + "-procCTeSimp.xml", SearchOption.AllDirectories).Length == 1);
            }
            finally
            {
                Directory.Delete(pasta, true);
            }
        }

        private static string ObterUrl(Estado uf, TipoAmbiente ambiente, tpEmis tipoEmissao)
        {
            return UrlHelper.ObterUrlServico(ApoioCTeTestes.CriarConfiguracao(uf, ambiente, tipoEmissao)).CteRecepcaoSimp;
        }

        private static retCTeSimp Enviar(CTeSimp cte, ConfiguracaoServico configuracao = null)
        {
            return new ServicoCTeSimpRecepcao().CTeRecepcaoSincronoV4(cte, configuracao ?? ApoioCTeTestes.CriarConfiguracao());
        }

        private static CTeSimp CriarComNotas(int quantidade)
        {
            var cte = CTeSimplificadoTestes.CriarMinimo();
            cte.infCte.det[0].infNFe = Enumerable.Range(1, quantidade)
                .Select(numero => new infNFeSimp { chNFe = CTeSimplificadoTestes.Chave(ModeloDocumento.NFe, numero) })
                .ToList();

            return cte;
        }

        private static Exception CapturarErro(Action acao)
        {
            try
            {
                acao();
            }
            catch (Exception erro)
            {
                return erro;
            }

            throw new AssertFailedException("Era esperada uma exceção");
        }

        private string NomeDoTomadorEnviado()
        {
            return XElement.Parse(_sefaz.XmlEnviado).Element(Ns + "infCte").Element(Ns + "toma").Element(Ns + "xNome").Value;
        }

        private string QrCodeEnviado()
        {
            return XElement.Parse(_sefaz.XmlEnviado).Element(Ns + "infCTeSupl").Element(Ns + "qrCodCTe").Value;
        }

        private static bool AssinaturaConfere(string xml)
        {
            var documento = new XmlDocument { PreserveWhitespace = true };
            documento.LoadXml(xml);
            var assinatura = new SignedXml(documento);
            assinatura.LoadXml((XmlElement)documento.GetElementsByTagName("Signature", SignedXml.XmlDsigNamespaceUrl)[0]);

            return assinatura.CheckSignature();
        }

        /// <summary>
        /// Autoriza o documento recebido, com o digest da assinatura enviada
        /// </summary>
        private static Func<string, string> RespostaAutorizada()
        {
            return xmlEnviado =>
            {
                var cte = CTeSimp.LoadXmlString(xmlEnviado);
                return Envelopar(
                    "<retCTeSimp xmlns=\"http://www.portalfiscal.inf.br/cte\" versao=\"4.00\"><tpAmb>2</tpAmb><cUF>35</cUF>" +
                    "<verAplic>TESTE</verAplic><cStat>100</cStat><xMotivo>Autorizado o uso do CT-e</xMotivo>" +
                    "<protCTe versao=\"4.00\"><infProt><tpAmb>2</tpAmb><verAplic>TESTE</verAplic><chCTe>" + cte.Chave() + "</chCTe>" +
                    "<dhRecbto>2026-12-15T10:31:00-03:00</dhRecbto><nProt>135260000000001</nProt>" +
                    "<digVal>" + cte.Signature.SignedInfo.Reference.DigestValue + "</digVal>" +
                    "<cStat>100</cStat><xMotivo>Autorizado o uso do CT-e</xMotivo></infProt></protCTe></retCTeSimp>");
            };
        }

        private static string Envelopar(string retorno)
        {
            return "<soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope\"><soap:Body>" +
                   "<cteRecepcaoSimpResult xmlns=\"" + NamespaceServico + "\">" + retorno + "</cteRecepcaoSimpResult>" +
                   "</soap:Body></soap:Envelope>";
        }

        /// <summary>
        /// Troca o namespace padrão do CT-e pelo prefixo cte
        /// </summary>
        private static string ComPrefixo(string envelope)
        {
            var documento = XDocument.Parse(envelope);
            foreach (var elemento in documento.Descendants().Where(e => e.Name.Namespace == Ns).ToList())
                elemento.Attributes("xmlns").Remove();
            documento.Root.Add(new XAttribute(XNamespace.Xmlns + "cte", Ns.NamespaceName));

            return documento.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Guarda o que seria enviado e responde com o XML configurado no teste
        /// </summary>
        private class RequestSefazFalso : IRequestSefaz
        {
            private readonly RequestSefazHttpClientHandler _serializador = new RequestSefazHttpClientHandler();

            public Func<string, string> Resposta { get; set; }
            public int Requisicoes { get; private set; }
            public XElement Envelope { get; private set; }
            public string XmlEnviado { get; private set; }
            public string Url { get; private set; }
            public TipoEvento? TipoEvento { get; private set; }
            public X509Certificate2 Certificado { get; private set; }

            public XmlDocument SerealizeDocument<T>(T soapEnvelope)
            {
                return _serializador.SerealizeDocument(soapEnvelope);
            }

            public Task<string> SendRequestAsync(XmlDocument xmlEnvelop, X509Certificate2 certificadoDigital, string url, int timeOut,
                TipoEvento? tipoEvento = null, string actionUrn = "")
            {
                return Task.FromResult(SendRequest(xmlEnvelop, certificadoDigital, url, timeOut, tipoEvento, actionUrn));
            }

            public string SendRequest(XmlDocument xmlEnvelop, X509Certificate2 certificadoDigital, string url, int timeOut,
                TipoEvento? tipoEvento = null, string actionUrn = "")
            {
                Requisicoes++;
                Envelope = XElement.Parse(xmlEnvelop.OuterXml);
                Url = url;
                TipoEvento = tipoEvento;
                Certificado = certificadoDigital;

                if (tipoEvento == CTe.CTeOSDocumento.Common.TipoEvento.CTeRecepcaoSimpV4)
                    XmlEnviado = Compressao.Unzip(Convert.FromBase64String(Envelope.Value));

                return Resposta(XmlEnviado);
            }
        }
    }
}
