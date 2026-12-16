using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Total
{
    public class gMonoTotal
    {
        private decimal _vIBSMono = 0.00m;
        private decimal _vCBSMono = 0.00m;
        private decimal _vIBSMonoReten = 0.00m;
        private decimal _vCBSMonoReten = 0.00m;
        private decimal _vIBSMonoRet = 0.00m;
        private decimal _vCBSMonoRet = 0.00m;

        // W58
        [XmlElement(Order = 1)]
        public decimal vIBSMono
        {
            get => _vIBSMono;
            set => _vIBSMono = value.Arredondar(2);
        }

        // W59
        [XmlElement(Order = 2)]
        public decimal vCBSMono
        {
            get => _vCBSMono;
            set => _vCBSMono = value.Arredondar(2);
        }

        // W59a
        [XmlElement(Order = 3)]
        public decimal vIBSMonoReten
        {
            get => _vIBSMonoReten;
            set => _vIBSMonoReten = value.Arredondar(2);
        }

        // W59b
        [XmlElement(Order = 4)]
        public decimal vCBSMonoReten
        {
            get => _vCBSMonoReten;
            set => _vCBSMonoReten = value.Arredondar(2);
        }

        // W59c
        [XmlElement(Order = 5)]
        public decimal vIBSMonoRet
        {
            get => _vIBSMonoRet;
            set => _vIBSMonoRet = value.Arredondar(2);
        }

        // W59d
        [XmlElement(Order = 6)]
        public decimal vCBSMonoRet
        {
            get => _vCBSMonoRet;
            set => _vCBSMonoRet = value.Arredondar(2);
        }
    }
}