using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Total
{
    public class gIBSMunTotal
    {
        private decimal _vDif = 0.00m;
        private decimal _vDevTrib = 0.00m;
        private decimal _vIBSMun = 0.00m;

        // W43
        [XmlElement(Order = 1)]
        public decimal vDif
        {
            get => _vDif;
            set => _vDif = value.Arredondar(2);
        }

        // W44
        [XmlElement(Order = 2)]
        public decimal vDevTrib
        {
            get => _vDevTrib;
            set => _vDevTrib = value.Arredondar(2);
        }

        // W46
        [XmlElement(Order = 3)]
        public decimal vIBSMun
        {
            get => _vIBSMun;
            set => _vIBSMun = value.Arredondar(2);
        }
    }
}