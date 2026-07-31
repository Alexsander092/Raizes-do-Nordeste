using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RaizesDoNordeste.Aplicacao.DTOs.Requisicoes;
using RaizesDoNordeste.Aplicacao.DTOs.Respostas;
using RaizesDoNordeste.Aplicacao.Interfaces;
using RaizesDoNordeste.Dominio.Entidades;
using RaizesDoNordeste.Dominio.Enums;
using RaizesDoNordeste.Dominio.Excecoes;
using RaizesDoNordeste.Dominio.Interfaces;

namespace RaizesDoNordeste.Aplicacao.Servicos
{
    public class ServicoAutenticacao : IServicoAutenticacao
    {
        private readonly IRepositorioUsuario _repositorioUsuario;
        private readonly IRepositorioFidelidade _repositorioFidelidade;
        private readonly IConfiguration _configuracao;

        public ServicoAutenticacao(
            IRepositorioUsuario repositorioUsuario,
            IRepositorioFidelidade repositorioFidelidade,
            IConfiguration configuracao)
        {
            _repositorioUsuario = repositorioUsuario;
            _repositorioFidelidade = repositorioFidelidade;
            _configuracao = configuracao;
        }

        public async Task<UsuarioResposta> RegistrarAsync(CriarUsuarioRequisicao requisicao)
        {
            if (requisicao.Perfil != PerfilUsuario.CLIENTE)
            {
                throw new RegraNegocioException(
                    403,
                    "PERFIL_NAO_PERMITIDO",
                    "O cadastro público permite apenas usuários com o perfil CLIENTE.");
            }

            if (!requisicao.ConsentimentoLgpd)
            {
                throw new ArgumentException("Consentimento LGPD é obrigatório para cadastro.");
            }

            var usuarioExistente = await _repositorioUsuario.ObterPorEmailAsync(requisicao.Email);
            if (usuarioExistente != null)
            {
                throw new ArgumentException("E-mail já cadastrado.");
            }

            var senhaHash = BCrypt.Net.BCrypt.HashPassword(requisicao.Senha);

            var usuario = new Usuario
            {
                Nome = requisicao.Nome,
                Email = requisicao.Email,
                SenhaHash = senhaHash,
                Perfil = requisicao.Perfil!.Value,
                ConsentimentoLgpd = true,
                DataConsentimento = DateTime.UtcNow,
                CriadoEm = DateTime.UtcNow
            };

            await _repositorioUsuario.AdicionarAsync(usuario);
            await _repositorioUsuario.SalvarAlteracoesAsync();

            var fidelidade = new Fidelidade
            {
                UsuarioId = usuario.Id,
                PontosAcumulados = 0,
                PontosUtilizados = 0,
                SaldoPontos = 0,
                AtualizadoEm = DateTime.UtcNow
            };

            await _repositorioFidelidade.AdicionarAsync(fidelidade);
            await _repositorioFidelidade.SalvarAlteracoesAsync();

            return new UsuarioResposta(
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.Perfil.ToString(),
                usuario.CriadoEm
            );
        }

        public async Task<TokenResposta> LoginAsync(LoginRequisicao requisicao)
        {
            var usuario = await _repositorioUsuario.ObterPorEmailAsync(requisicao.Email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(requisicao.Senha, usuario.SenhaHash))
            {
                throw new UnauthorizedAccessException("E-mail ou senha inválidos.");
            }

            var segredo = _configuracao["Jwt:Secret"] ?? "ChaveSecretaRaizesDoNordeste2026MuitoSegura!@#";
            var emissor = _configuracao["Jwt:Issuer"] ?? "RaizesDoNordeste.API";
            var destinatario = _configuracao["Jwt:Audience"] ?? "RaizesDoNordeste.Client";
            var expMinutos = int.TryParse(_configuracao["Jwt:ExpiracaoEmMinutos"], out var min) ? min : 60;

            var manipuladorToken = new JwtSecurityTokenHandler();
            var chave = Encoding.ASCII.GetBytes(segredo);

            var descricaoToken = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.Role, usuario.Perfil.ToString())
                }),
                Expires = DateTime.UtcNow.AddMinutes(expMinutos),
                Issuer = emissor,
                Audience = destinatario,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(chave), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenObj = manipuladorToken.CreateToken(descricaoToken);
            var tokenString = manipuladorToken.WriteToken(tokenObj);

            var usuarioResp = new UsuarioResposta(
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.Perfil.ToString(),
                usuario.CriadoEm
            );

            return new TokenResposta(tokenString, "Bearer", expMinutos * 60, usuarioResp);
        }
    }
}
