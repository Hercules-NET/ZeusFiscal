using CTe.CTeOSDocumento.Common;
using DFe.Utils;
using System;
using System.Xml;
using System.Xml.Serialization;

namespace CTe.Wsdl.Recepcao.Sincrono
{
    /// <summary>
    /// Web service síncrono CTeRecepcaoSimpV4, exclusivo para a autorização do CT-e Simplificado
    /// </summary>
    public class CteRecepcaoSincronoSimpV4
    {
        //Envelope SOAP para envio
        private SoapEnvelope soapEnvelope;

        //Configurações do WSDL para estabelecimento da comunicação
        private WsdlConfiguracao configuracao;

        /// <summary>
        /// Cria o envelope a ser enviado e atribui as configurações do WSDL.
        /// </summary>
        /// <param name="configuracao"></param>
        public CteRecepcaoSincronoSimpV4(WsdlConfiguracao configuracao)
        {
            if (configuracao == null)
                throw new ArgumentNullException(nameof(configuracao));

            this.configuracao = configuracao;
            soapEnvelope = new SoapEnvelope();
            DFe.Wsdl.Common.ConfiguracaoServicoWSDL.AplicarProtocoloSegurancaLegado();
        }

        /// <summary>
        /// Encapsula os dados da requisição no envelope, compactados em GZip e codificados em Base64, e realiza a requisição ao Web Service.
        /// </summary>
        /// <param name="cteDadosMsg">XML do CTeSimp assinado</param>
        /// <returns>Elemento retCTeSimp</returns>
        public XmlNode CTeRecepcaoSimpV4(XmlNode cteDadosMsg)
        {
            soapEnvelope.body = new ResponseBody<string>
            {
                cteDadosMsg = Convert.ToBase64String(Compressao.Zip(cteDadosMsg.OuterXml))
            };
            return RequestBuilderAndSender.Execute(soapEnvelope, configuracao, TipoEvento.CTeRecepcaoSimpV4, "retCTeSimp");
        }

        /// <summary>
        /// Classe base para a serialização no formato do envelope SOAP.
        /// </summary>
        [XmlRoot(ElementName = "Envelope", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
        public class SoapEnvelope : CommonSoapEnvelope
        {
            [XmlElement(ElementName = "Body", Namespace = "http://www.w3.org/2003/05/soap-envelope")]
            public ResponseBody<string> body { get; set; }
        }

        /// <summary>
        /// Classe para o corpo do Envelope SOAP
        /// </summary>
        public class ResponseBody<T> : CommonResponseBody
        {
            [XmlElement(Namespace = "http://www.portalfiscal.inf.br/cte/wsdl/CTeRecepcaoSimpV4")]
            public T cteDadosMsg { get; set; }
        }
    }
}
