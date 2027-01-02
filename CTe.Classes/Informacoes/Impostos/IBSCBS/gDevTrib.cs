using DFe.Classes;

namespace CTe.Classes.Informacoes.Impostos.IBSCBS
{
    public class gDevTrib
    {
        private decimal? _pDevTrib;
        private decimal _vDevTrib { get; set; }

        /// <summary>
        /// Percentual de devolução do tributo (LC 214/2025, art. 118). Se null, não aparece no xml
        /// </summary>
        public decimal? pDevTrib
        {
            get => _pDevTrib.Arredondar(4);
            set => _pDevTrib = value.Arredondar(4);
        }

        public decimal vDevTrib
        {
            get => _vDevTrib.Arredondar(2);
            set => _vDevTrib = value.Arredondar(2);
        }

        public bool ShouldSerializepDevTrib()
        {
            return pDevTrib.HasValue;
        }
    }
}
