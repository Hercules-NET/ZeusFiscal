namespace NFe.Classes.Informacoes.Detalhe.ProdEspecifico
{
    public class identProd : ProdutoEspecifico
    {
        public string tpIdentProd { get; set; }

        public string cIdentProd { get; set; }

        public int? indAutomotor { get; set; }

        public bool ShouldSerializeindAutomotor() => indAutomotor.HasValue;
    }
}
