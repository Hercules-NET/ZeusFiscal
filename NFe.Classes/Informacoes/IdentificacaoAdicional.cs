using System;

namespace NFe.Classes.Informacoes
{
    public class IdentificacaoAdicional
    {
        private string _cpf;
        private string _cnpj;

        public string CPFAdicional
        {
            get => _cpf;
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(_cnpj))
                    throw new ArgumentException("Informe apenas CPFAdicional ou CNPJAdicional.");
                _cpf = value;
            }
        }

        public string CNPJAdicional
        {
            get => _cnpj;
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(_cpf))
                    throw new ArgumentException("Informe apenas CPFAdicional ou CNPJAdicional.");
                _cnpj = value;
            }
        }
    }
}
