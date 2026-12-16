namespace NFe.Classes.Informacoes.Detalhe
{
    public class DFeReferenciado
    {
        // VC02
        public string chaveAcesso { get; set; }

        // VC03
        public int? nItem { get; set; }

        // VC04 - 1 IBS/CBS, 2 ICMS, 3 ambos.
        public int? indRefPerda { get; set; }

        public bool ShouldSerializenItem()
        {
            return nItem.HasValue;
        }

        public bool ShouldSerializeindRefPerda() => indRefPerda.HasValue;
    }
}
