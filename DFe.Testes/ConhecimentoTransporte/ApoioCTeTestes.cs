using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using CTe.Classes;
using CTe.Classes.Informacoes.Tipos;
using CTe.Classes.Servicos.Tipos;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;

namespace DFe.Testes.ConhecimentoTransporte
{
    /// <summary>
    /// Configuração, certificado e schemas usados nos testes de CT-e, sem rede e sem certificado real
    /// </summary>
    internal static class ApoioCTeTestes
    {
        private const string SenhaPfx = "teste";

        private static readonly Lazy<byte[]> Pfx = new Lazy<byte[]>(GerarPfx);

        internal static ConfiguracaoServico CriarConfiguracao(
            Estado uf = Estado.SP,
            TipoAmbiente ambiente = TipoAmbiente.Homologacao,
            tpEmis tipoEmissao = tpEmis.teNormal,
            versao versaoLayout = versao.ve400)
        {
            return new ConfiguracaoServico
            {
                cUF = uf,
                tpAmb = ambiente,
                TipoEmissao = tipoEmissao,
                VersaoLayout = versaoLayout,
                TimeOut = 5000,
                IsAdicionaQrCode = true,
                IsSalvarXml = false,
                DiretorioSchemas = LocalizarPastaSchemas(),
                ConfiguracaoCertificado = new ConfiguracaoCertificado
                {
                    TipoCertificado = TipoCertificado.A1ByteArray,
                    ArrayBytesArquivo = Pfx.Value,
                    Senha = SenhaPfx,
                    KeyStorageFlags = X509KeyStorageFlags.DefaultKeySet
                }
            };
        }

        internal static string LocalizarPastaSchemas()
        {
            var pasta = new DirectoryInfo(AppContext.BaseDirectory);
            while (pasta != null)
            {
                var candidata = Path.Combine(pasta.FullName, "CTe.AppTeste", "schemas");
                if (Directory.Exists(candidata))
                    return candidata;
                pasta = pasta.Parent;
            }

            throw new DirectoryNotFoundException("Pasta CTe.AppTeste/schemas não encontrada a partir de " + AppContext.BaseDirectory);
        }

        /// <summary>
        /// Certificado autoassinado, gerado em memória
        /// </summary>
        private static byte[] GerarPfx()
        {
            using (var chave = RSA.Create(2048))
            {
                var requisicao = new CertificateRequest("CN=EMITENTE TESTE", chave, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                using (var certificado = requisicao.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1)))
                    return certificado.Export(X509ContentType.Pfx, SenhaPfx);
            }
        }
    }
}
