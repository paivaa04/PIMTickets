using System.Web.Helpers;

namespace Empresa.Web.Ui.DTOs
{
    // DTO para receber a resposta da API após login
    public class UsuarioRespostaDTO
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; }
        public string Email { get; set; }
        public string NomeUsuario { get; set; }
        public string Senha { get; set; }
        public int TipoUsuario { get; set; }
    }
}
