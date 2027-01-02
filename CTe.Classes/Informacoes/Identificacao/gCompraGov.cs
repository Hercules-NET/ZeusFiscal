using System.Collections.Generic;
using System.Xml.Serialization;
using CTe.Classes.Informacoes.Tipos;
using DFe.Classes;

namespace CTe.Classes.Informacoes.Identificacao
{
    public class gCompraGov
    {
        private decimal _pRedutor;

        public TipoEnteGov tpEnteGov { get; set; }

        public decimal pRedutor
        {
            get => _pRedutor.Arredondar(4);
            set => _pRedutor = value.Arredondar(4);
        }

        public TipoOperGov tpOperGov { get; set; }

        // Chaves de acesso dos documentos fiscais anteriores, de 0 a 99. Pelo schema, informada no tpOperGov 2
        // (uma só) e 3, e vedada no 1 e no 4. Nula ou vazia não é serializada.
        [XmlElement("refDFeAnt")]
        public List<string> refDFeAnt { get; set; }
    }
}
