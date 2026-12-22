using DFe.Classes;
using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Impostos.IBSCBS
{
    /// <summary>
    /// Grupo de operações em áreas incentivadas (ALC/ZFM) com alíquota zero da CBS (arts. 451 e 466 da LC 214/2025)
    /// </summary>
    public class gALCZFMCBS
    {
        private decimal _pAliqEfetRegCbs;
        private decimal _vTribRegCbs;

        /// <summary>
        /// Alíquota efetiva da CBS aplicável à operação fora de áreas ou regimes incentivados
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal pAliqEfetRegCBS
        {
            get => _pAliqEfetRegCbs.Arredondar(4);
            set => _pAliqEfetRegCbs = value.Arredondar(4);
        }

        /// <summary>
        /// Valor da CBS calculado para a operação fora de áreas ou regimes incentivados
        /// </summary>
        [XmlElement(Order = 2)]
        public decimal vTribRegCBS
        {
            get => _vTribRegCbs.Arredondar(2);
            set => _vTribRegCbs = value.Arredondar(2);
        }
    }
}
