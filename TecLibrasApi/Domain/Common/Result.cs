using System.Collections.Generic;

namespace TecLibrasApi.Domain.Common
{
    public class Result
    {
        public bool Sucesso { get; protected set; }
        public string Mensagem { get; protected set; } = string.Empty;
        public List<string> Erros { get; protected set; } = new();

        public static Result Ok(string mensagem = "Operação realizada com sucesso.")
            => new() { Sucesso = true, Mensagem = mensagem };

        public static Result Falha(string mensagem, List<string>? erros = null)
            => new() { Sucesso = false, Mensagem = mensagem, Erros = erros ?? new List<string>() };
    }

    public class Result<T> : Result
    {
        public T? Dados { get; private set; }

        public static Result<T> Ok(T dados, string mensagem = "Operação realizada com sucesso.")
            => new() { Sucesso = true, Dados = dados, Mensagem = mensagem };

        public new static Result<T> Falha(string mensagem, List<string>? erros = null)
            => new() { Sucesso = false, Mensagem = mensagem, Erros = erros ?? new List<string>() };
    }
}