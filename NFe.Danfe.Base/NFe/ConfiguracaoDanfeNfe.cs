using System;

namespace NFe.Danfe.Base.NFe
{
    public enum ImprimirUnidQtdeValor
    {
        Comercial,
        Tributavel,
        Ambos
    }

    public class ConfiguracaoDanfeNfe : ConfiguracaoDanfe
    {
        public ConfiguracaoDanfeNfe(byte[] logomarca = null, bool duasLinhas = true, bool documentoCancelado = false, bool quebrarLinhasObservacao = false) : this()
        {
            Logomarca = logomarca;
            DuasLinhas = duasLinhas;
            DocumentoCancelado = documentoCancelado;
            QuebrarLinhasObservacao = quebrarLinhasObservacao;
        }

        /// <summary>
        /// Construtor sem parâmetros para serialização
        /// </summary>
        private ConfiguracaoDanfeNfe()
        {
            Logomarca = null;
            DuasLinhas = true;
            DocumentoCancelado = false;
            QuebrarLinhasObservacao = true;
            ExibirResumoCanhoto = true;
            ResumoCanhoto = string.Empty;
            ChaveContingencia = string.Empty;
            ExibeCampoFatura = false;
            ExibeRetencoes = false;
            ImprimirISSQN = true;
            ImprimirDescPorc = false;
            ImprimirTotalLiquido = false;
            ImprimirUnidQtdeValor = ImprimirUnidQtdeValor.Comercial;
            ExibirTotalTributos = false;
            DecimaisValorUnitario = 2;
            DecimaisQuantidadeItem = 2;
            DataHoraImpressao = null;
            ExibirCanhoto = true;
            ExibirValoresComerciaisRtc = true;
            NfeModelo = NfeModelo.Padrao;
        }

        public bool DuasLinhas { get; set; }

        public bool QuebrarLinhasObservacao { get; set; }

        public bool ExibeCampoFatura { get; set; }

        public bool ExibirResumoCanhoto { get; set; }

        public bool ExibeRetencoes { get; set; }

        /// <summary> Exibe o canhoto do DANFE. O canhoto pode ser suprimido quando o emitente não utilizar o bloco (NT 2026.010 - item 4.4). </summary>
        public bool ExibirCanhoto { get; set; }

        /// <summary>
        /// Somente para o modelo <see cref="Base.NfeModelo.RTC"/> (NT 2026.010 v1.10 - itens 4.8 a 4.13, regras transitórias).
        /// Quando verdadeiro e o vNFTot (W60) estiver informado no XML, o DANFE apresenta os valores comerciais já com IBS, CBS e IS:
        /// VLR UNIT, VLR TOTAL, frete, seguro, desconto, outras despesas e total dos produtos incorporam o IBS, a CBS e o IS de cada item
        /// e o VALOR TOTAL DA NOTA coincide com o vNFTot. Se os tributos dos itens não conciliarem com vNFTot - vNF, essa diferença é rateada
        /// entre os itens. Quando falso, são impressos os valores fiscais do XML (vUnCom, vProd, vNF...).
        /// O XML autorizado não é alterado. Opcional, o valor padrão é verdadeiro.
        /// </summary>
        public bool ExibirValoresComerciaisRtc { get; set; }

        public string ResumoCanhoto { get; set; }

        public string ChaveContingencia { get; set; }

        public bool ImprimirISSQN { get; set; }

        public bool ImprimirDescPorc { get; set; }

        public bool ImprimirTotalLiquido { get; set; }

        public ImprimirUnidQtdeValor ImprimirUnidQtdeValor { get; set; }

        public bool ExibirTotalTributos { get; set; }

        public int DecimaisValorUnitario { get; set; }

        public int DecimaisQuantidadeItem { get; set; }

        public DateTime? DataHoraImpressao { get; set; }

        /// <summary>
        /// Modelo do DANFE a ser impresso: Padrao (NFeRetrato.frx) ou RTC (NFeRetratoRtc.frx).
        /// Opcional, o valor padrão é <see cref="Base.NfeModelo.Padrao"/>.
        /// </summary>
        public NfeModelo NfeModelo { get; set; }
    }
}