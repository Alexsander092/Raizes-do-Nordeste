using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;

namespace RaizesDoNordeste.API.Extensoes
{
    public static class ConfiguracaoAutenticacao
    {
        public static IServiceCollection AdicionarAutenticacaoJwt(this IServiceCollection servicos, IConfiguration configuracao)
        {
            var segredo = configuracao["Jwt:Secret"] ?? "ChaveSecretaRaizesDoNordeste2026MuitoSegura!@#";
            var emissor = configuracao["Jwt:Issuer"] ?? "RaizesDoNordeste.API";
            var destinatario = configuracao["Jwt:Audience"] ?? "RaizesDoNordeste.Client";

            var chave = Encoding.ASCII.GetBytes(segredo);

            servicos.AddAuthentication(opcoes =>
            {
                opcoes.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opcoes.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(opcoes =>
            {
                opcoes.RequireHttpsMetadata = false;
                opcoes.SaveToken = true;
                opcoes.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(chave),
                    ValidateIssuer = true,
                    ValidIssuer = emissor,
                    ValidateAudience = true,
                    ValidAudience = destinatario,
                    ValidateLifetime = true
                };
                opcoes.Events = new JwtBearerEvents
                {
                    OnChallenge = async contexto =>
                    {
                        contexto.HandleResponse();
                        await EscreverErroAsync(
                            contexto.HttpContext,
                            StatusCodes.Status401Unauthorized,
                            "NAO_AUTENTICADO",
                            "Token de acesso ausente ou inválido.");
                    },
                    OnForbidden = async contexto =>
                    {
                        await EscreverErroAsync(
                            contexto.HttpContext,
                            StatusCodes.Status403Forbidden,
                            "ACESSO_NEGADO",
                            "Seu perfil não tem permissão para este recurso.");
                    }
                };
            });

            return servicos;
        }

        private static Task EscreverErroAsync(
            HttpContext contexto,
            int statusCode,
            string codigo,
            string mensagem)
        {
            contexto.Response.StatusCode = statusCode;
            contexto.Response.ContentType = "application/json";

            var resposta = new ErroResposta(
                codigo,
                mensagem,
                new List<ErroDetalheResposta>(),
                DateTime.UtcNow,
                contexto.Request.Path,
                contexto.TraceIdentifier);

            var json = JsonSerializer.Serialize(resposta, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return contexto.Response.WriteAsync(json);
        }
    }
}
