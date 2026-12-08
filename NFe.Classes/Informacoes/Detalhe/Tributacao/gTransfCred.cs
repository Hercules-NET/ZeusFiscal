using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    public class gTransfCred
    {
        private decimal _vIbs;
        private decimal _vCbs;

        // UB106a (NT 2025.002 v1.60): ano e mês do período de apuração (AAAA-MM).
        // Obrigatório no XSD do PL 010i; nulo não é serializado.
        [XmlElement(Order = 1)]
        public string competApur { get; set; }

        // UB107
        [XmlElement(Order = 2)]
        public decimal vIBS
        {
            get => _vIbs.Arredondar(2);
            set => _vIbs = value.Arredondar(2);
        }

        // UB108
        [XmlElement(Order = 3)]
        public decimal vCBS
        {
            get => _vCbs.Arredondar(2);
            set => _vCbs = value.Arredondar(2);
        }
    }
}