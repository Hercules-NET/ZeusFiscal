using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    public class gIBSCredPres
    {
        private decimal _pCredPres;
        private decimal _vCredPres;
        private decimal? _vCredPresCondSus;

        // UB124
        [XmlElement(Order = 1)]
        public decimal pCredPres
        {
            get => _pCredPres.Arredondar(4);
            set => _pCredPres = value.Arredondar(4);
        }

        // UB125
        [XmlElement(Order = 2)]
        public decimal vCredPres
        {
            get => _vCredPres.Arredondar(2);
            set => _vCredPres = value.Arredondar(2);
        }

        // UB126
        [XmlElement(Order = 3)]
        public decimal? vCredPresCondSus
        {
            get => _vCredPresCondSus.Arredondar(2);
            set => _vCredPresCondSus = value?.Arredondar(2);
        }

        // TCredPres (UB125/UB126): o XSD permite apenas um dos dois valores.
        public bool ShouldSerializevCredPres()
        {
            if (vCredPresCondSus.HasValue && vCredPres != 0m)
                throw new System.InvalidOperationException("Informe apenas vCredPres ou vCredPresCondSus.");
            return !vCredPresCondSus.HasValue;
        }

        public bool ShouldSerializevCredPresCondSus() => vCredPresCondSus.HasValue;
    }
}