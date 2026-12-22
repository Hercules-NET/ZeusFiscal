using CTe.Classes;
using CTe.Classes.Informacoes;
using CTe.Classes.Informacoes.infCTeNormal.infModals;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Servicos.Tipos;
using CTe.CTeSimplificado;
using CTe.CTeSimplificado.Retorno;
using CTe.Utils.Validacao;
using DFe.Utils;
using DFe.Utils.Assinatura;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;

namespace CTe.Utils.CTe
{
    public static class ExtCTeSimp
    {
        /// <summary>
        ///     Gera a chave de acesso (Id e cDV) e assina o CT-e Simplificado
        /// </summary>
        /// <param name="cte"></param>
        /// <param name="configuracaoServico"></param>
        public static void Assina(this CTeSimp cte, ConfiguracaoServico configuracaoServico = null)
        {
            if (cte == null) throw new ArgumentNullException("cte");

            var configServico = configuracaoServico ?? ConfiguracaoServico.Instancia;

            var modeloDocumentoFiscal = cte.infCte.ide.mod;
            var tipoEmissao = (int)cte.infCte.ide.tpEmis;
            var codigoNumerico = cte.infCte.ide.cCT;
            var estado = cte.infCte.ide.cUF;
            var dataEHoraEmissao = cte.infCte.ide.dhEmi;
            var documentoEmitente = cte.infCte.emit.ObterCnpjOuCpf();
            var numeroDocumento = cte.infCte.ide.nCT;
            int serie = cte.infCte.ide.serie;

            var dadosChave = ChaveFiscal.ObterChave(estado, dataEHoraEmissao, documentoEmitente, modeloDocumentoFiscal, serie, numeroDocumento, tipoEmissao, codigoNumerico);

            cte.infCte.Id = "CTe" + dadosChave.Chave;
            cte.infCte.versao = versao.ve400;
            cte.infCte.ide.cDV = dadosChave.DigitoVerificador;

            var assinatura = AssinaturaDigital.Assina(cte, cte.infCte.Id, configServico.X509Certificate2);

            cte.Signature = assinatura;
        }

        /// <summary>
        ///     Monta o QR Code do CT-e Simplificado. A url é a mesma do CT-e
        /// </summary>
        /// <returns>Retorna null se isAdicionaQrCode for false</returns>
        public static infCTeSupl QrCode(this CTeSimp cte, X509Certificate2 certificadoDigital,
            Encoding encoding, bool isAdicionaQrCode, string url)
        {
            if (isAdicionaQrCode == false) return null;

            if (encoding == null)
                encoding = Encoding.UTF8;

            var chave = cte.Chave();

            var qrCode = new StringBuilder(url);
            qrCode.Append("?");
            qrCode.Append("chCTe=").Append(chave);
            qrCode.Append("&");
            qrCode.Append("tpAmb=").Append((int)cte.infCte.ide.tpAmb);

            if (cte.infCte.ide.tpEmis != tpEmis.teNormal
                && cte.infCte.ide.tpEmis != tpEmis.teSVCRS
                && cte.infCte.ide.tpEmis != tpEmis.teSVCSP
                )
            {
                var assinatura = Convert.ToBase64String(CertificadoDigital.ObterAssinaturaPkcs1(certificadoDigital, encoding.GetBytes(chave)));
                qrCode.Append("&sign=");
                qrCode.Append(assinatura);
            }

            return new infCTeSupl
            {
                qrCodCTe = qrCode.ToString()
            };
        }

        public static string Chave(this CTeSimp cte)
        {
            var chave = cte.infCte.Id.Substring(3, 44);
            return chave;
        }

        public static void SalvarXmlEmDisco(this CTeSimp cte, ConfiguracaoServico configuracaoServico = null)
        {
            var instanciaServico = configuracaoServico ?? ConfiguracaoServico.Instancia;

            if (instanciaServico.NaoSalvarXml()) return;

            var caminhoXml = instanciaServico.DiretorioSalvarXml;

            var arquivoSalvar = Path.Combine(caminhoXml, cte.Chave() + "-cte.xml");

            FuncoesXml.ClasseParaArquivoXml(cte, arquivoSalvar);
        }

        /// <summary>
        ///     Converte o objeto CTeSimp para uma string no formato XML
        /// </summary>
        /// <param name="cte"></param>
        /// <returns>Retorna uma string no formato XML com os dados do CT-e Simplificado</returns>
        public static string ObterXmlString(this CTeSimp cte)
        {
            return FuncoesXml.ClasseParaXmlString(cte);
        }

        public static XmlDocument CriaRequestWs(this CTeSimp cte)
        {
            var request = new XmlDocument();

            request.LoadXml(cte.ObterXmlString());

            return request;
        }

        /// <summary>
        ///     Valida o CT-e Simplificado contra o cteSimp_v4.00.xsd e o modal contra o schema do modal
        /// </summary>
        /// <param name="cte"></param>
        /// <param name="configuracaoServico"></param>
        public static void ValidaSchema(this CTeSimp cte, ConfiguracaoServico configuracaoServico = null)
        {
            if (cte == null) throw new ArgumentNullException("cte");

            var servicoInstancia = configuracaoServico ?? ConfiguracaoServico.Instancia;

            if (!servicoInstancia.IsValidaSchemas)
                return;

            Validador.Valida(cte.ObterXmlString(), "cteSimp_v4.00.xsd", servicoInstancia);

            //O cteSimp_v4.00.xsd não valida o conteúdo de infModal
            var infModal = cte.infCte.infModal;

            if (infModal.versaoModal != versaoModal.veM400)
                throw new InvalidOperationException("Versão do modal inválida, o CT-e Simplificado somente permite a versão 4.00");

            Validador.Valida(FuncoesXml.ClasseParaXmlString(infModal), ObterSchemaModal(infModal.ContainerModal), servicoInstancia);
        }

        private static string ObterSchemaModal(ContainerModal modal)
        {
            if (modal is rodo)
                return "cteModalRodoviario_v4.00.xsd";

            if (modal is aereo)
                return "cteModalAereo_v4.00.xsd";

            if (modal is aquav)
                return "cteModalAquaviario_v4.00.xsd";

            throw new InvalidOperationException("Modal inválido, o CT-e Simplificado somente permite os modais rodoviário, aéreo e aquaviário");
        }

        public static void SalvarXmlEmDisco(this retCTeSimp retorno, string chave, ConfiguracaoServico configuracaoServico = null)
        {
            var instanciaServico = configuracaoServico ?? ConfiguracaoServico.Instancia;

            if (instanciaServico.NaoSalvarXml()) return;

            var caminhoXml = instanciaServico.DiretorioSalvarXml;

            var arquivoSalvar = Path.Combine(caminhoXml, chave + "-ret-cte.xml");

            FuncoesXml.ClasseParaArquivoXml(retorno, arquivoSalvar);
        }
    }
}
