using System.Collections.Generic;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Tipos;
using DFe.Classes;

namespace CTe.CTeSimplificado.Informacoes.Identificacao
{
    /// <summary>
    /// Grupo de compras governamentais, tipo TCompraGovReduzido do DFeTiposBasicos_v1.00.xsd
    /// </summary>
    public class gCompraGovSimp
    {
        private decimal _pRedutor;

        /// <summary>
        /// Tipo do ente governamental
        /// </summary>
        public TipoEnteGov tpEnteGov { get; set; }

        /// <summary>
        /// Percentual de redução de alíquota em compra governamental
        /// </summary>
        public decimal pRedutor
        {
            get { return _pRedutor.Arredondar(4); }
            set { _pRedutor = value.Arredondar(4); }
        }

        /// <summary>
        /// Tipo da operação com o ente governamental
        /// </summary>
        public TipoOperGov tpOperGov { get; set; }

        /// <summary>
        /// Chaves de acesso dos documentos fiscais anteriores (0 a 99).
        /// Informar para tpOperGov 2 (uma chave) e 3 (uma ou mais); vedado para 1 e 4
        /// </summary>
        [XmlElement("refDFeAnt")]
        public List<string> refDFeAnt { get; set; }
    }
}
