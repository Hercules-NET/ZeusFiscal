using System.Collections.Generic;
using System.Xml.Serialization;
using CTe.Classes.Informacoes;
using CTe.Classes.Informacoes.Complemento;
using CTe.Classes.Informacoes.Emitente;
using CTe.Classes.Informacoes.infCTeNormal;
using CTe.Classes.Informacoes.infRespTec;
using CTe.Classes.Servicos.Tipos;
using CTe.CTeSimplificado.Informacoes.Detalhe;
using CTe.CTeSimplificado.Informacoes.Identificacao;
using CTe.CTeSimplificado.Informacoes.Impostos;
using CTe.CTeSimplificado.Informacoes.Pagamento;
using CTe.CTeSimplificado.Informacoes.Tomador;
using CTe.CTeSimplificado.Informacoes.Total;

namespace CTe.CTeSimplificado.Informacoes
{
    /// <summary>
    /// Informações do CT-e Simplificado
    /// </summary>
    public class infCteSimp
    {
        public infCteSimp()
        {
            versao = versao.ve400;
        }

        /// <summary>
        /// Versão do leiaute. O CT-e Simplificado só existe na versão 4.00
        /// </summary>
        [XmlAttribute]
        public versao versao { get; set; }

        /// <summary>
        /// Chave de acesso precedida do literal "CTe"
        /// </summary>
        [XmlAttribute]
        public string Id { get; set; }

        /// <summary>
        /// Identificação do CT-e
        /// </summary>
        public ideSimp ide { get; set; }

        /// <summary>
        /// Dados complementares do CT-e.
        /// Os campos xEmi, Entrega, origCalc e destCalc não existem no CT-e Simplificado e não devem ser preenchidos
        /// </summary>
        public compl compl { get; set; }

        /// <summary>
        /// Identificação do emitente
        /// </summary>
        public emit emit { get; set; }

        /// <summary>
        /// Identificação do tomador do serviço
        /// </summary>
        public tomaSimp toma { get; set; }

        /// <summary>
        /// Informações da carga, uma para o documento todo.
        /// O campo vCarga, opcional na classe, é obrigatório no CT-e Simplificado.
        /// Os campos infDoc e docAnt não existem no CT-e Simplificado e não devem ser preenchidos
        /// </summary>
        public infCarga infCarga { get; set; }

        /// <summary>
        /// Detalhamento das entregas / prestações.
        /// O schema aceita até 999 ocorrências, mas o nItem vai de 1 a 990 e não pode se repetir: o limite prático é 990 itens
        /// </summary>
        [XmlElement("det")]
        public List<detSimp> det { get; set; }

        /// <summary>
        /// Informações do modal: rodo, aereo ou aquav
        /// </summary>
        public infModal infModal { get; set; }

        /// <summary>
        /// Dados da cobrança do CT-e
        /// </summary>
        public cobr cobr { get; set; }

        /// <summary>
        /// Informações do CT-e de substituição (tpCTe = 6).
        /// Somente chCte e indAlteraToma existem no CT-e Simplificado
        /// </summary>
        public infCteSub infCteSub { get; set; }

        /// <summary>
        /// Informações relativas aos impostos. O IBS e a CBS são informados por item, em det
        /// </summary>
        public impSimp imp { get; set; }

        /// <summary>
        /// Vinculação com a transação de pagamento
        /// </summary>
        public pgtoVinc pgtoVinc { get; set; }

        /// <summary>
        /// Valores totais do CT-e
        /// </summary>
        public totalSimp total { get; set; }

        /// <summary>
        /// Autorizados para download do XML (0 a 10)
        /// </summary>
        [XmlElement("autXML")]
        public List<autXML> autXML { get; set; }

        /// <summary>
        /// Informações do responsável técnico pela emissão
        /// </summary>
        public infRespTec infRespTec { get; set; }

        /// <summary>
        /// Pedido de emissão da Nota Fiscal Fácil
        /// </summary>
        public infSolicNFF infSolicNFF { get; set; }

        /// <summary>
        /// Provedor de Assinatura e Autorização
        /// </summary>
        public infPAA infPAA { get; set; }
    }
}
