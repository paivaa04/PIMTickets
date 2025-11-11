

namespace Empresa.Web.Ui.DTOs
{
    // O objeto que será enviado no POST para a API de Login
    public class LoginDTO
    {
        public string NomeUsuario { get; set; }
        public string Senha { get; set; }
    }
}