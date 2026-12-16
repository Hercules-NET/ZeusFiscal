namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Federal
{
    public class II
    {
        private decimal _vBc = 0.00m;
        private decimal _vDespAdu = 0.00m;
        private decimal _vIi = 0.00m;
        private decimal _vIof = 0.00m;

        /// <summary>
        ///     P02 - Valor BC do Imposto de Importação
        /// </summary>
        public decimal vBC
        {
            get { return _vBc; }
            set { _vBc = value.Arredondar(2); }
        }

        /// <summary>
        ///     P03 - Valor despesas aduaneiras
        /// </summary>
        public decimal vDespAdu
        {
            get { return _vDespAdu; }
            set { _vDespAdu = value.Arredondar(2); }
        }

        /// <summary>
        ///     P04 - Valor Imposto de Importação
        /// </summary>
        public decimal vII
        {
            get { return _vIi; }
            set { _vIi = value.Arredondar(2); }
        }

        /// <summary>
        ///     P05 - Valor Imposto sobre Operações Financeiras
        /// </summary>
        public decimal vIOF
        {
            get { return _vIof; }
            set { _vIof = value.Arredondar(2); }
        }
    }
}