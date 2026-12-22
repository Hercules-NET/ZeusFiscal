using CTe.Classes;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Servicos.Tipos;
using CTe.CTeSimplificado;
using CTe.CTeSimplificado.Retorno;
using CTe.Servicos.Enderecos.Helpers;
using CTe.Servicos.Factory;
using CTe.Utils.CTe;
using DFe.Classes.Flags;
using System;
using System.Text;
using System.Xml;

namespace CTe.Servicos.Recepcao
{
    /// <summary>
    /// Autorização do CT-e Simplificado (modelo 57, tpCTe 5 e 6) pelo web service síncrono CTeRecepcaoSimpV4
    /// </summary>
    public class ServicoCTeSimpRecepcao
    {
        /// <summary>
        /// Tamanho máximo da mensagem: 512 KB (NT 2024.002, regra B01, rejeição 214)
        /// </summary>
        private const int TamanhoMaximoMensagem = 512 * 1024;

        /// <summary>
        /// Gera a chave, assina, monta o QR Code, valida os schemas e envia o CT-e Simplificado.
        /// O tpEmis é o da configuração e, em homologação, o nome do tomador é trocado pelo texto exigido pela SEFAZ.
        /// O QR Code é gerado sempre, mesmo com IsAdicionaQrCode = false (o padrão da configuração), porque a SEFAZ rejeita
        /// o CT-e Simplificado sem ele (NT 2024.002, regra G117, rejeição 850)
        /// </summary>
        /// <param name="cte"></param>
        /// <param name="configuracaoServico"></param>
        /// <returns>Retorno da SEFAZ. Se autorizado, o protocolo está em protCTe</returns>
        public retCTeSimp CTeRecepcaoSincronoV4(CTeSimp cte, ConfiguracaoServico configuracaoServico = null)
        {
            if (cte == null) throw new ArgumentNullException("cte");

            var instanciaConfiguracao = configuracaoServico ?? ConfiguracaoServico.Instancia;

            ValidaContingenciaSvc(cte, instanciaConfiguracao.TipoEmissao);

            //Rejeição 938: no CT-e Simplificado não há destinatário, o texto vai no tomador
            if (instanciaConfiguracao.tpAmb == TipoAmbiente.Homologacao && cte.infCte.toma != null)
                cte.infCte.toma.xNome = "CTE EMITIDO EM AMBIENTE DE HOMOLOGACAO - SEM VALOR FISCAL";

            //Mesmo em contingência SVC, a url do QR Code é a da UF do emitente
            var urlQrCode = UrlHelper.ObterUrlServico(instanciaConfiguracao, tpEmis.teNormal, versaoLayout: versao.ve400).QrCode;

            cte.infCte.ide.tpEmis = instanciaConfiguracao.TipoEmissao;
            cte.Assina(instanciaConfiguracao);
            cte.infCTeSupl = cte.QrCode(instanciaConfiguracao.X509Certificate2, Encoding.UTF8, true, urlQrCode);
            cte.SalvarXmlEmDisco(instanciaConfiguracao); //salva em disco antes de validar os schemas, facilitando encontrar possíveis erros
            cte.ValidaSchema(instanciaConfiguracao);

            var request = cte.CriaRequestWs();
            ValidaTamanho(request);

            var webService = WsdlFactory.CriaWsdlCteRecepcaoSincronoSimpV4(instanciaConfiguracao);

            var retornoXml = webService.CTeRecepcaoSimpV4(request);

            if (retornoXml == null)
                throw new InvalidOperationException(
                    "A resposta da SEFAZ não contém o elemento retCTeSimp, o serviço pode ter devolvido um erro SOAP (Fault). " +
                    "Consulte a chave " + cte.Chave() + " antes de reenviar.");

            var retorno = retCTeSimp.LoadXml(retornoXml.OuterXml, cte);

            retorno.SalvarXmlEmDisco(cte.Chave(), instanciaConfiguracao);

            return retorno;
        }

        /// <summary>
        /// A SEFAZ Virtual de Contingência só autoriza o tpCTe 5 (NT 2024.002, regra G008, rejeição 940)
        /// </summary>
        private static void ValidaContingenciaSvc(CTeSimp cte, tpEmis tipoEmissao)
        {
            var isSvc = tipoEmissao == tpEmis.teSVCRS || tipoEmissao == tpEmis.teSVCSP;

            if (isSvc && cte.infCte.ide.tpCTe == tpCTe.SubstitutoSimplificado)
                throw new InvalidOperationException(
                    "O CT-e Simplificado de substituição (tpCTe 6) não pode ser emitido em contingência SVC (tpEmis 7 ou 8), que só aceita o tpCTe 5.");
        }

        /// <summary>
        /// Acima do limite a SEFAZ pode encerrar a conexão sem responder, por isso o tamanho é conferido antes do envio.
        /// A NT não diz se o limite vale para a mensagem compactada: é conferido o XML assinado, sem compactação
        /// </summary>
        private static void ValidaTamanho(XmlDocument request)
        {
            var tamanho = Encoding.UTF8.GetByteCount(request.OuterXml);

            if (tamanho > TamanhoMaximoMensagem)
                throw new InvalidOperationException(string.Format(
                    "O XML do CT-e Simplificado tem {0} bytes e ultrapassa o limite de 512 KB ({1} bytes) por mensagem. Divida as prestações em mais de um CT-e.",
                    tamanho, TamanhoMaximoMensagem));
        }
    }
}
