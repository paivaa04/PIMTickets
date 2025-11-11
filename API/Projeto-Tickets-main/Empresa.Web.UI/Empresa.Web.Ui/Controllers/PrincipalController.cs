using System;
using System.Web.Mvc;
using Empresa.Web.Ui.DTOs;
using Empresa.Web.Ui.Services;
using System.Threading.Tasks;

namespace Empresa.Web.Ui.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService = new ApiService();

        // =================================================================
        // ROTAS DE LOGIN/CADASTRO
        // =================================================================

        [AllowAnonymous]
        public ActionResult Index()
        {
            return View("Login");
        }

        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(UsuarioCadastroDTO usuario, string ConfirmarSenha)
        {
            if (usuario.Senha != ConfirmarSenha)
            {
                ViewBag.ErrorMessage = "A confirmação de senha não corresponde.";
                return View("Register");
            }

            bool sucesso = await _apiService.CadastrarUsuario(usuario);

            if (sucesso)
            {
                TempData["SuccessMessage"] = "Conta criada com sucesso! Faça login abaixo.";
                return RedirectToAction("Login", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Erro ao criar conta. Usuário ou e-mail já podem estar em uso.";
                return View("Register");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(string NomeUsuario, string Senha)
        {
            var dadosLogin = new LoginDTO { NomeUsuario = NomeUsuario, Senha = Senha };
            string perfil = await _apiService.Login(dadosLogin);

            if (!string.IsNullOrEmpty(perfil))
            {
                // Salva na sessão
                Session["UserProfile"] = perfil;
                Session["UserName"] = NomeUsuario;
                Session["IsAuthenticated"] = true;

                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.ErrorMessage = "Usuário ou senha inválidos. Tente novamente.";
            return View("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            TempData["SuccessMessage"] = "Você saiu do sistema com segurança.";
            return RedirectToAction("Login", "Home");
        }

        // =================================================================
        // ROTAS PROTEGIDAS - COM VERIFICAÇÃO MANUAL
        // =================================================================

        public ActionResult Dashboard()
        {
            // 🔒 VERIFICAÇÃO MANUAL DE AUTENTICAÇÃO
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.Perfil = Session["UserProfile"] as string ?? "Colaborador";
            ViewBag.UserName = Session["UserName"] as string ?? "Usuário";
            ViewBag.Tittle = "Dashboard";

            return View();
        }

        public ActionResult NovoTicket()
        {
            // 🔒 VERIFICAÇÃO MANUAL
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.Perfil = Session["UserProfile"] as string;
            ViewBag.UserName = Session["UserName"] as string;
            return View();
        }

        public ActionResult MeusTickets()
        {
            // 🔒 VERIFICAÇÃO MANUAL
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.Perfil = Session["UserProfile"] as string;
            ViewBag.UserName = Session["UserName"] as string;
            return View();
        }

        public ActionResult TodosTickets()
        {
            // 🔒 VERIFICAÇÃO MANUAL
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.Perfil = Session["UserProfile"] as string;
            ViewBag.UserName = Session["UserName"] as string;
            ViewBag.Tittle = "Todos os Tickets";
            return View();
        }

        public ActionResult Administracao()
        {
            // 🔒 VERIFICAÇÃO MANUAL
            if (Session["IsAuthenticated"] == null || !(bool)Session["IsAuthenticated"])
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.Perfil = Session["UserProfile"] as string;
            ViewBag.UserName = Session["UserName"] as string;
            ViewBag.tittle = "Administração";
            return View();
        }
    }
}