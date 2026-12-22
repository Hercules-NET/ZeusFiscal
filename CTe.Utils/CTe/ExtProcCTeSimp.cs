using System.IO;
using CTe.Classes;
using CTe.CTeSimplificado.Retorno;
using DFe.Utils;

namespace CTe.Utils.CTe
{
    public static class ExtProcCTeSimp
    {
        /// <summary>
        ///     Carrega um arquivo XML para um objeto da classe procCTeSimp
        /// </summary>
        /// <param name="procCTeSimp"></param>
        /// <param name="arquivoXml">arquivo XML</param>
        /// <returns>Retorna um procCTeSimp carregado com os dados do XML</returns>
        public static procCTeSimp CarregarDeArquivoXml(this procCTeSimp procCTeSimp, string arquivoXml)
        {
            return FuncoesXml.ArquivoXmlParaClasse<procCTeSimp>(arquivoXml);
        }

        /// <summary>
        ///     Converte o objeto procCTeSimp para uma string no formato XML
        /// </summary>
        /// <param name="procCTeSimp"></param>
        /// <returns>Retorna uma string no formato XML com os dados do cteSimpProc</returns>
        public static string ObterXmlString(this procCTeSimp procCTeSimp)
        {
            return FuncoesXml.ClasseParaXmlString(procCTeSimp);
        }

        /// <summary>
        ///     Converte uma string XML que contenha o elemento cteSimpProc para um objeto procCTeSimp
        /// </summary>
        /// <param name="procCTeSimp"></param>
        /// <param name="xmlString"></param>
        /// <returns>Retorna um objeto do tipo procCTeSimp</returns>
        public static procCTeSimp CarregarDeXmlString(this procCTeSimp procCTeSimp, string xmlString)
        {
            var s = FuncoesXml.ObterNodeDeStringXml("cteSimpProc", xmlString);
            return FuncoesXml.XmlStringParaClasse<procCTeSimp>(s);
        }

        /// <summary>
        ///     Grava os dados do objeto procCTeSimp em um arquivo XML
        /// </summary>
        /// <param name="procCTeSimp">Objeto procCTeSimp</param>
        /// <param name="arquivoXml">Diretório com nome do arquivo a ser gravado</param>
        public static void SalvarArquivoXml(this procCTeSimp procCTeSimp, string arquivoXml)
        {
            FuncoesXml.ClasseParaArquivoXml(procCTeSimp, arquivoXml);
        }

        public static void SalvarXmlEmDisco(this procCTeSimp procCTeSimp, ConfiguracaoServico configuracaoServico = null)
        {
            if (procCTeSimp == null) return;

            var instanciaServico = configuracaoServico ?? ConfiguracaoServico.Instancia;

            if (instanciaServico.NaoSalvarXml()) return;

            var caminhoXml = instanciaServico.DiretorioSalvarXml;

            var arquivoSalvar = Path.Combine(caminhoXml, procCTeSimp.CTeSimp.Chave() + "-cteSimpProc.xml");

            FuncoesXml.ClasseParaArquivoXml(procCTeSimp, arquivoSalvar);
        }
    }
}
