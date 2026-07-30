using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Dominio.Excecoes;

namespace RaizesDoNordeste.API.Middlewares
{
    public class TratamentoErrosMiddleware
    {
        private readonly RequestDelegate _next;

        public TratamentoErrosMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await TratarExcecaoAsync(context, ex);
            }
        }

        private static Task TratarExcecaoAsync(HttpContext context, Exception ex)
        {
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var codigoErro = "ERRO_INTERNO";
            var mensagem = "Ocorreu um erro interno inesperado no servidor.";
            var detalhes = new List<ErroDetalheResposta>();

            if (ex is RegraNegocioException regraEx)
            {
                statusCode = regraEx.StatusCode;
                codigoErro = regraEx.CodigoErro;
                mensagem = regraEx.Message;
                detalhes = regraEx.Detalhes.Select(d => new ErroDetalheResposta(d.Campo, d.Mensagem)).ToList();
            }
            else if (ex is UnauthorizedAccessException)
            {
                statusCode = (int)HttpStatusCode.Unauthorized;
                codigoErro = "NAO_AUTENTICADO";
                mensagem = ex.Message;
            }
            else if (ex is KeyNotFoundException)
            {
                statusCode = (int)HttpStatusCode.NotFound;
                codigoErro = "NAO_ENCONTRADO";
                mensagem = ex.Message;
            }
            else if (ex is ArgumentException || ex is InvalidOperationException)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                codigoErro = "VALIDACAO_INVALIDA";
                mensagem = ex.Message;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var requestId = context.TraceIdentifier;
            var path = context.Request.Path;
            var timestamp = DateTime.UtcNow;

            var erroResposta = new ErroResposta(
                codigoErro,
                mensagem,
                detalhes,
                timestamp,
                path,
                requestId
            );

            var json = JsonSerializer.Serialize(erroResposta, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return context.Response.WriteAsync(json);
        }
    }
}
