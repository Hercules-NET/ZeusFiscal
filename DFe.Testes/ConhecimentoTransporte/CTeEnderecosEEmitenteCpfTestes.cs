using System;
using CTe.Classes;
using CTe.Classes.Informacoes;
using CTe.Classes.Informacoes.Emitente;
using CTe.Classes.Informacoes.Identificacao;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Servicos.Evento.Flags;
using CTe.Classes.Servicos.Tipos;
using CTe.Servicos.Enderecos.Helpers;
using CTe.Servicos.Eventos;
using CTe.Servicos.Factory;
using CTe.Utils.CTe;
using CTe.Utils.Evento;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CteEletronico = CTe.Classes.CTe;

namespace DFe.Testes.ConhecimentoTransporte
{
    /// <summary>
    /// Endereços v4.00 de homologação do RS e do MS, e emitente pessoa física na chave de acesso e nos eventos
    /// </summary>
    [TestClass]
    public class CTeEnderecosEEmitenteCpfTestes
    {
        private const string Cnpj = "11222333000181";
        private const string Cpf = "11144477735";

        [TestMethod]
        public void UrlHomologacaoRS_V400_UsaOsServicosDaSvrs()
        {
            var url = UrlHelper.ObterUrlServico(ApoioCTeTestes.CriarConfiguracao(Estado.RS));

            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/CTeRecepcaoSincV4/CTeRecepcaoSincV4.asmx", url.CteRecepcaoSinc);
            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/CTeRecepcaoEventoV4/CTeRecepcaoEventoV4.asmx", url.CteRecepcaoEvento);
            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/CTeConsultaV4/CTeConsultaV4.asmx", url.CteConsulta);
            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/CTeStatusServicoV4/CTeStatusServicoV4.asmx", url.CteStatusServico);
            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/CTeRecepcaoOSV4/CTeRecepcaoOSV4.asmx", url.CteRecepcaoOs);
            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/CTeRecepcaoGTVeV4/CTeRecepcaoGTVeV4.asmx", url.CteRecepcaoGtve);
            Assert.AreEqual("https://dfe-portal.svrs.rs.gov.br/cte/qrCode", url.QrCode);
            Assert.AreEqual("https://hom1.cte.fazenda.gov.br/CTeDistribuicaoDFe/CTeDistribuicaoDFe.asmx", url.CTeDistribuicaoDFe);
        }

        [TestMethod]
        public void UrlHomologacaoRS_V300_NaoMudou()
        {
            var url = UrlHelper.ObterUrlServico(ApoioCTeTestes.CriarConfiguracao(Estado.RS, versaoLayout: versao.ve300));

            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/cterecepcao/CteRecepcao.asmx", url.CteRecepcao);
            Assert.AreEqual("https://cte-homologacao.svrs.rs.gov.br/ws/cteconsulta/CteConsulta.asmx", url.CteConsulta);
        }

        [TestMethod]
        public void UrlHomologacaoMS_V400_TemCTeOSEGtve()
        {
            var url = UrlHelper.ObterUrlServico(ApoioCTeTestes.CriarConfiguracao(Estado.MS));

            Assert.AreEqual("https://homologacao.cte.ms.gov.br/ws/CTeRecepcaoOSV4", url.CteRecepcaoOs);
            Assert.AreEqual("https://homologacao.cte.ms.gov.br/ws/CTeRecepcaoGTVeV4", url.CteRecepcaoGtve);
        }

        [TestMethod]
        public void Assina_EmitenteComCPF_CompletaAChaveComZeros()
        {
            var cte = CriarCTe(new emit { CPF = Cpf }, 920);

            cte.Assina(ApoioCTeTestes.CriarConfiguracao());

            Assert.AreEqual("3526120001114447773557920000000123112345678", cte.Chave().Substring(0, 43));
            Assert.IsTrue(ChaveFiscal.ChaveValida(cte.Chave()));
            Assert.AreEqual(cte.Chave().Substring(43), cte.infCte.ide.cDV.ToString());
            Assert.AreEqual("#CTe" + cte.Chave(), cte.Signature.SignedInfo.Reference.URI);
        }

        [TestMethod]
        public void EmitenteComCNPJVazio_UsaOCPFNaChaveENoEvento()
        {
            var configuracao = ApoioCTeTestes.CriarConfiguracao();
            var cte = CriarCTe(new emit { CNPJ = "", CPF = Cpf }, 920);

            cte.Assina(configuracao);
            var evento = FactoryEvento.CriaEvento(cte, CTeTipoEvento.Cancelamento, 1, CriarCancelamento(), configuracao);

            Assert.AreEqual("000" + Cpf, cte.Chave().Substring(6, 14));
            Assert.IsNull(evento.infEvento.CNPJ);
            Assert.AreEqual(Cpf, evento.infEvento.CPF);
        }

        [TestMethod]
        public void Assina_EmitenteComCNPJ_MantemAChave()
        {
            var cte = CriarCTe(new emit { CNPJ = Cnpj }, 1);

            cte.Assina(ApoioCTeTestes.CriarConfiguracao());

            Assert.AreEqual("35261211222333000181570010000001231123456788", cte.Chave());
        }

        [TestMethod]
        public void Evento_EmitenteComCPF_InformaCPFEValidaNoSchema()
        {
            var configuracao = ApoioCTeTestes.CriarConfiguracao();
            var cte = CriarCTe(new emit { CPF = Cpf }, 920);
            cte.Assina(configuracao);

            var evento = FactoryEvento.CriaEvento(cte, CTeTipoEvento.Cancelamento, 1, CriarCancelamento(), configuracao);

            Assert.IsNull(evento.infEvento.CNPJ);
            Assert.AreEqual(Cpf, evento.infEvento.CPF);
            evento.Assina(configuracao);
            evento.ValidarSchema(configuracao);
        }

        [TestMethod]
        public void Evento_EmitenteComCNPJ_ContinuaInformandoCNPJ()
        {
            var configuracao = ApoioCTeTestes.CriarConfiguracao();
            var cte = CriarCTe(new emit { CNPJ = Cnpj }, 1);
            cte.Assina(configuracao);

            var evento = FactoryEvento.CriaEvento(cte, CTeTipoEvento.Cancelamento, 1, CriarCancelamento(), configuracao);

            Assert.AreEqual(Cnpj, evento.infEvento.CNPJ);
            Assert.IsNull(evento.infEvento.CPF);
            evento.Assina(configuracao);
            evento.ValidarSchema(configuracao);
        }

        private static CTe.Classes.Servicos.Evento.EventoContainer CriarCancelamento()
        {
            return ClassesFactory.CriaEvCancCTe("CANCELAMENTO DE TESTE", "135260000000001");
        }

        private static CteEletronico CriarCTe(emit emitente, short serie)
        {
            return new CteEletronico
            {
                infCte = new infCte
                {
                    versao = versao.ve400,
                    ide = new ide(ApoioCTeTestes.CriarConfiguracao())
                    {
                        cUF = Estado.SP,
                        cCT = 12345678,
                        mod = ModeloDocumento.CTe,
                        serie = serie,
                        nCT = 123,
                        dhEmi = new DateTimeOffset(2026, 12, 15, 10, 30, 0, TimeSpan.FromHours(-3)),
                        tpImp = tpImp.Retrado,
                        tpEmis = tpEmis.teNormal,
                        tpAmb = TipoAmbiente.Homologacao,
                        UFEnv = Estado.SP,
                        modal = modal.rodoviario,
                        UFIni = Estado.SP,
                        UFFim = Estado.SP
                    },
                    emit = emitente
                }
            };
        }
    }
}
