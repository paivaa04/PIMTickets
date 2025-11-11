using Microsoft.AspNetCore.Mvc;
using Empresa.Models;
using SistemaChamadosAPI.Data;     // Para usar o AppDbContext
using Microsoft.EntityFrameworkCore; // Para usar o .AnyAsync() e .FirstOrDefaultAsync()
using System.Threading.Tasks;     // Para usar 'async Task'
using Microsoft.Extensions.Logging; // <-- 1. ADICIONE ESTE 'using' PARA LOGS
using SistemaChamadosAPI.Models;
using BCrypt.Net;

namespace SistemaChamadosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        // 2. Nossas duas dependências: o banco e o logger
        
        private readonly ILogger<LoginController> _logger;
        private readonly SistemaChamadosAPI.Data.AppDbContext _context;

        // 3. Peça os dois no construtor
        public LoginController(SistemaChamadosAPI.Data.AppDbContext context, ILogger<LoginController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // REMOVEMOS A LISTA ESTÁTICA 'logins' DAQUI

        [HttpPost("cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] UsuarioCadastroDTO dados)
        {
            try
            {
                // Validação básica
                if (string.IsNullOrEmpty(dados.Email) || string.IsNullOrEmpty(dados.Senha))
                {
                    return BadRequest("Email e Senha são obrigatórios.");
                }

                // Verifica se o e-mail já existe
                if (await _context.Logins.AnyAsync(l => l.Email == dados.Email))
                {
                    _logger.LogWarning("Falha no cadastro: E-mail {Email} já existe.", dados.Email);
                    return BadRequest("Já existe um usuário com esse e-mail.");
                }

                // 🔧 CORREÇÃO: Converter TipoUsuario de forma inteligente
                int tipoUsuarioInt = 2; // Padrão: Colaborador

                if (!string.IsNullOrEmpty(dados.TipoUsuario))
                {
                    // Tenta converter se for número ("1" ou "2")
                    if (int.TryParse(dados.TipoUsuario, out int numero))
                    {
                        tipoUsuarioInt = numero;
                    }
                    // Se for texto ("Administrador" ou "Colaborador")
                    else if (dados.TipoUsuario.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                    {
                        tipoUsuarioInt = 1;
                    }
                    else if (dados.TipoUsuario.Equals("Colaborador", StringComparison.OrdinalIgnoreCase))
                    {
                        tipoUsuarioInt = 2;
                    }
                }

                // Mapeia o DTO para o modelo Login
                var novoLogin = new Login
                {
                    Nome = dados.NomeCompleto,
                    Email = dados.Email,
                    Usuario = dados.NomeUsuario,
                    Senha = dados.Senha,
                    
                    TipoUsuario = tipoUsuarioInt // Agora sempre será um número válido
                };

                _context.Logins.Add(novoLogin);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Usuário {Email} cadastrado com sucesso. ID: {Id}", novoLogin.Email, novoLogin.Id);
                return Ok(new { mensagem = "Usuário cadastrado com sucesso!", id = novoLogin.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar usuário.");
                return StatusCode(500, "Erro interno no servidor.");
            }
        }

        // POST: api/login
        [HttpPost]
        public async Task<IActionResult> Autenticar([FromBody] LoginDTO login)
        {
            try
            {
                // 🔍 LOG 1: Ver o que chegou
                _logger.LogInformation("===== INICIANDO LOGIN =====");
                _logger.LogInformation("NomeUsuario recebido: '{Usuario}'", login.NomeUsuario ?? "NULL");
                _logger.LogInformation("Senha recebida: '{Senha}'", login.Senha ?? "NULL");

                // 🔍 LOG 2: Ver todos os usuários no banco
                var todosUsuarios = await _context.Logins.ToListAsync();
                _logger.LogInformation("Total de usuários no banco: {Total}", todosUsuarios.Count);

                foreach (var u in todosUsuarios)
                {
                    _logger.LogInformation("Usuário DB -> Id:{Id}, Email:'{Email}', NomeUsuario:'{Usuario}', Senha:'{Senha}'",
                        u.Id, u.Email, u.Usuario ?? "NULL", u.Senha);
                }

                // Busca por Email OU NomeUsuario
                var usuario = await _context.Logins
                    .FirstOrDefaultAsync(l =>
                        l.Email == login.NomeUsuario ||
                        l.Usuario == login.NomeUsuario);

                // 🔍 LOG 3: Ver se encontrou
                if (usuario == null)
                {
                    _logger.LogWarning("❌ USUÁRIO NÃO ENCONTRADO NO BANCO!");
                    return Unauthorized("Usuário ou senha inválidos.");
                }

                _logger.LogInformation("✅ Usuário ENCONTRADO -> Id:{Id}, Email:'{Email}', NomeUsuario:'{Usuario}'",
                    usuario.Id, usuario.Email, usuario.Usuario ?? "NULL");

                // 🔍 LOG 4: Comparar senhas
                _logger.LogInformation("Comparando senhas:");
                _logger.LogInformation("  Senha digitada: '{SenhaDigitada}'", login.Senha);
                _logger.LogInformation("  Senha no banco: '{SenhaBanco}'", usuario.Senha);
                _logger.LogInformation("  São iguais? {Iguais}", login.Senha == usuario.Senha);

                if (usuario.Senha != login.Senha)
                {
                    _logger.LogWarning("❌ SENHA INCORRETA!");
                    return Unauthorized("Usuário ou senha inválidos.");
                }

                _logger.LogInformation("✅ LOGIN BEM-SUCEDIDO!");
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 ERRO FATAL ao autenticar!");
                return StatusCode(500, "Erro interno no servidor.");
            }
        }
        // GET: api/login
        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            try
            {
                var todosLogins = await _context.Logins.ToListAsync();
                return Ok(todosLogins);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todos os logins.");
                return StatusCode(500, "Erro interno no servidor.");
            }
        }
    }
}