using System;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Tipos;
using DFe.Classes.Entidades;
using DFe.Classes.Extensoes;
using DFe.Classes.Flags;
using DFe.Utils;

namespace CTe.CTeSimplificado.Informacoes.Identificacao
{
    /// <summary>
    /// Identificação do CT-e Simplificado. Os municípios de início e fim são informados por item, em det
    /// </summary>
    public class ideSimp
    {
        public ideSimp()
        {
            mod = ModeloDocumento.CTe;
            tpCTe = tpCTe.Simplificado;
        }

        /// <summary>
        /// Código da UF do emitente do CT-e
        /// </summary>
        public Estado cUF { get; set; }

        /// <summary>
        /// Código numérico que compõe a chave de acesso
        /// </summary>
        [XmlIgnore]
        public int cCT { get; set; }

        /// <summary>
        /// Proxy para cCT com 8 posições
        /// </summary>
        [XmlElement(ElementName = "cCT")]
        public string ProxycCT
        {
            get { return cCT.ToString("00000000"); }
            set { cCT = int.Parse(value); }
        }

        /// <summary>
        /// Código Fiscal de Operações e Prestações, único para todas as prestações do documento
        /// </summary>
        public int CFOP { get; set; }

        /// <summary>
        /// Natureza da operação
        /// </summary>
        public string natOp { get; set; }

        /// <summary>
        /// Modelo do documento fiscal: 57
        /// </summary>
        public ModeloDocumento mod { get; set; }

        /// <summary>
        /// Série do CT-e. Preencher com 0 no caso de série única
        /// </summary>
        public short serie { get; set; }

        /// <summary>
        /// Número do CT-e
        /// </summary>
        public long nCT { get; set; }

        /// <summary>
        /// Data e hora de emissão do CT-e
        /// </summary>
        [XmlIgnore]
        public DateTimeOffset dhEmi { get; set; }

        /// <summary>
        /// Proxy para dhEmi no formato AAAA-MM-DDTHH:MM:SS TZD
        /// </summary>
        [XmlElement(ElementName = "dhEmi")]
        public string ProxydhEmi
        {
            get { return dhEmi.ParaDataHoraStringUtc(); }
            set { dhEmi = DateTimeOffset.Parse(value); }
        }

        /// <summary>
        /// Formato de impressão do DACTE
        /// </summary>
        public tpImp tpImp { get; set; }

        /// <summary>
        /// Forma de emissão do CT-e. O valor 5 (FS-DA) não é aceito no CT-e Simplificado
        /// </summary>
        public tpEmis tpEmis { get; set; }

        /// <summary>
        /// Dígito verificador da chave de acesso
        /// </summary>
        public int cDV { get; set; }

        /// <summary>
        /// Tipo do ambiente
        /// </summary>
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>
        /// Tipo do CT-e Simplificado: Simplificado (5) ou SubstitutoSimplificado (6)
        /// </summary>
        public tpCTe tpCTe { get; set; }

        /// <summary>
        /// Identificador do processo de emissão do CT-e: 0, 3 ou 4
        /// </summary>
        public procEmi procEmi { get; set; }

        /// <summary>
        /// Versão do processo de emissão
        /// </summary>
        public string verProc { get; set; }

        /// <summary>
        /// Código do município de envio do CT-e (de onde o documento foi transmitido)
        /// </summary>
        public long cMunEnv { get; set; }

        /// <summary>
        /// Nome do município de envio do CT-e
        /// </summary>
        public string xMunEnv { get; set; }

        /// <summary>
        /// UF de envio do CT-e
        /// </summary>
        [XmlIgnore]
        public Estado UFEnv { get; set; }

        /// <summary>
        /// Proxy para a sigla de UFEnv
        /// </summary>
        [XmlElement(ElementName = "UFEnv")]
        public string ProxyUFEnv
        {
            get { return UFEnv.GetSiglaUfString(); }
            set { UFEnv = UFEnv.SiglaParaEstado(value); }
        }

        /// <summary>
        /// Modal: rodoviário (01), aéreo (02) ou aquaviário (03)
        /// </summary>
        public modal modal { get; set; }

        /// <summary>
        /// Tipo do serviço: normal (0), subcontratação (1) ou redespacho (2)
        /// </summary>
        public tpServ tpServ { get; set; }

        /// <summary>
        /// UF do início da prestação, única para o documento
        /// </summary>
        [XmlIgnore]
        public Estado UFIni { get; set; }

        /// <summary>
        /// Proxy para a sigla de UFIni
        /// </summary>
        [XmlElement(ElementName = "UFIni")]
        public string ProxyUFIni
        {
            get { return UFIni.GetSiglaUfString(); }
            set { UFIni = UFIni.SiglaParaEstado(value); }
        }

        /// <summary>
        /// UF do término da prestação, única para o documento
        /// </summary>
        [XmlIgnore]
        public Estado UFFim { get; set; }

        /// <summary>
        /// Proxy para a sigla de UFFim
        /// </summary>
        [XmlElement(ElementName = "UFFim")]
        public string ProxyUFFim
        {
            get { return UFFim.GetSiglaUfString(); }
            set { UFFim = UFFim.SiglaParaEstado(value); }
        }

        /// <summary>
        /// Indicador se o recebedor retira no aeroporto, filial, porto ou estação de destino
        /// </summary>
        public retira retira { get; set; }

        /// <summary>
        /// Detalhes do retira
        /// </summary>
        public string xDetRetira { get; set; }

        /// <summary>
        /// Data e hora da entrada em contingência. Informar apenas para tpEmis diferente de 1, junto com xJust
        /// </summary>
        [XmlIgnore]
        public DateTimeOffset? dhCont { get; set; }

        /// <summary>
        /// Proxy para dhCont no formato AAAA-MM-DDTHH:MM:SS TZD
        /// </summary>
        [XmlElement(ElementName = "dhCont")]
        public string ProxydhCont
        {
            get
            {
                if (dhCont == null) return null;

                return dhCont.Value.ParaDataHoraStringUtc();
            }
            set { dhCont = DateTimeOffset.Parse(value); }
        }

        /// <summary>
        /// Justificativa da entrada em contingência
        /// </summary>
        public string xJust { get; set; }

        /// <summary>
        /// Grupo de compras governamentais
        /// </summary>
        public gCompraGovSimp gCompraGov { get; set; }

        /// <summary>
        /// Tipo de pagamento antecipado. Informar somente em caso de antecipação de pagamento e no CT-e de fornecimento
        /// associado a ela. Se null, não aparece no xml
        /// </summary>
        public tpPagAnt? tpPagAnt { get; set; }

        public bool tpPagAntSpecified { get { return tpPagAnt.HasValue; } }

        /// <summary>
        /// Grupo de antecipação de pagamento. Informar apenas quando tpPagAnt = 3
        /// </summary>
        public gPagAntecipado gPagAntecipado { get; set; }

        /// <summary>
        /// Grupo de informações de multa e juros.
        /// A regra 1082 da NT 2026.004 v1.02 exige que o CT-e de multa e juros seja do tipo Normal: embora o grupo exista no
        /// schema do CT-e Simplificado, a tendência é que o documento seja rejeitado
        /// </summary>
        public gMultaJuros gMultaJuros { get; set; }
    }
}
