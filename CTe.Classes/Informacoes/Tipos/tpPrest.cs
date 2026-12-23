using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Tipos
{
    /// <summary>
    ///     Abrangência da prestação em relação às notas do documento anterior (CT-e Simplificado)
    ///     <para>1 - Total</para>
    ///     <para>2 - Parcial</para>
    /// </summary>
    public enum tpPrest
    {
        [XmlEnum("1")]
        Total = 1,
        [XmlEnum("2")]
        Parcial = 2
    }
}
