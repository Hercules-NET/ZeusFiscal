using System.Xml.Serialization;
using DFe.Classes.Entidades;
using DFe.Classes.Extensoes;

namespace CTe.Classes.Informacoes.infCTeNormal.infModals.rodoviario
{
    public class emiOcc
    {
        public string CNPJ { get; set; }

        public string cInt { get; set; }

        public string IE { get; set; }

        [XmlIgnore]
        public Estado UF { get; set; }

        [XmlElement(ElementName = "UF")]
        public string ProxyUF
        {
            get
            {
                return UF.GetSiglaUfString();
            }
            set
            {
                UF = UF.SiglaParaEstado(value);
            }
        }

        public string fone { get; set; }
    }
}