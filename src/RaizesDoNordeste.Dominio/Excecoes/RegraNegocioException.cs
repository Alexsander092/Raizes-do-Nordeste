using System;
using System.Collections.Generic;

namespace RaizesDoNordeste.Dominio.Excecoes
{
    public class RegraNegocioException : Exception
    {
        public int StatusCode { get; }
        public string CodigoErro { get; }
        public List<(string Campo, string Mensagem)> Detalhes { get; }

        public RegraNegocioException(int statusCode, string codigoErro, string mensagem, List<(string Campo, string Mensagem)>? detalhes = null)
            : base(mensagem)
        {
            StatusCode = statusCode;
            CodigoErro = codigoErro;
            Detalhes = detalhes ?? new List<(string Campo, string Mensagem)>();
        }
    }
}
