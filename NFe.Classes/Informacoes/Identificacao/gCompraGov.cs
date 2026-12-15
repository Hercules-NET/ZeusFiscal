using System.Collections.Generic;
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Identificacao.Tipos;

namespace NFe.Classes.Informacoes.Identificacao
{
    public class gCompraGov
    {
        private decimal _pRedutor;

        // B32
        public TipoEnteGov tpEnteGov { get; set; }

        // B33
        public decimal pRedutor
        {
            get => _pRedutor.Arredondar(4);
            set => _pRedutor = value.Arredondar(4);
        }

        // B34
        public TipoOperGov tpOperGov { get; set; }

        // BB05 (NT 2025.002 v1.36): chaves de acesso dos documentos anteriores da mesma operação com o ente
        // governamental, de 0 a 99. Obrigatória no tpOperGov 2 e 3 (rejeições 1196 e 1198) e proibida no 1 e no 4
        // (1195 e 1199). Nula ou vazia não é serializada.
        [XmlElement("refDFeAnt")]
        public List<string> refDFeAnt { get; set; }
    }
}