using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.API.Extensoes;
using RaizesDoNordeste.API.Middlewares;
using RaizesDoNordeste.Infraestrutura.Dados;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opcoes =>
    {
        opcoes.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.Configure<ApiBehaviorOptions>(opcoes =>
{
    opcoes.InvalidModelStateResponseFactory = contexto =>
    {
        var detalhes = contexto.ModelState
            .Where(entrada => entrada.Value != null && entrada.Value.Errors.Count > 0)
            .SelectMany(entrada => entrada.Value!.Errors.Select(erro =>
                new ErroDetalheResposta(
                    entrada.Key,
                    string.IsNullOrWhiteSpace(erro.ErrorMessage)
                        ? "Valor inválido."
                        : erro.ErrorMessage)))
            .ToList();

        var resposta = new ErroResposta(
            "VALIDACAO_INVALIDA",
            "Um ou mais campos são inválidos ou estão ausentes.",
            detalhes,
            DateTime.UtcNow,
            contexto.HttpContext.Request.Path,
            contexto.HttpContext.TraceIdentifier);

        return new UnprocessableEntityObjectResult(resposta);
    };
});

builder.Services.AdicionarServicosDoSistema(builder.Configuration);
builder.Services.AdicionarAutenticacaoJwt(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Raízes do Nordeste API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Autenticação JWT usando o cabeçalho Authorization. Exemplo: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

using (var escopo = app.Services.CreateScope())
{
    var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
    contexto.Database.Migrate();
}

app.UseMiddleware<TratamentoErrosMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Raízes do Nordeste API v1");
    c.RoutePrefix = "swagger";
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
