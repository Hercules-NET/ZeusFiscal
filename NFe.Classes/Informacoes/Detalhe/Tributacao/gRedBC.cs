using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    public class gRedBC
    {
        private decimal? _vRedBCIBS;
        private decimal? _vRedBCCBS;

        [XmlElement(Order = 1)]
        public decimal? vRedBCIBS
        {
            get => _vRedBCIBS;
            set => _vRedBCIBS = value.Arredondar(2);
        }

        [XmlElement(Order = 2)]
        public decimal? vRedBCCBS
        {
            get => _vRedBCCBS;
            set => _vRedBCCBS = value.Arredondar(2);
        }

        public bool ShouldSerializevRedBCIBS() => vRedBCIBS.HasValue;
        public bool ShouldSerializevRedBCCBS() => vRedBCCBS.HasValue;
    }
}
