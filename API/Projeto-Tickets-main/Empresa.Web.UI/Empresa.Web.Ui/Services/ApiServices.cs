using Empresa.Web.Ui.DTOs;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Empresa.Web.Ui.Services
{
    public class ApiService
    {
        private readonly string _baseUrl = "http://localhost:5288";
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        // =================================================================
        // MÉTODO DE CADASTRO
        // =================================================================
        public async Task<bool> CadastrarUsuario(UsuarioCadastroDTO dadosCadastro)
        {
            var endpoint = _baseUrl + "/api/login/cadastrar";
            var jsonContent = JsonConvert.SerializeObject(dadosCadastro);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);

            return response.IsSuccessStatusCode;
        }

        // =================================================================
        // MÉTODO DE LOGIN - CORRIGIDO
        // =================================================================
        public async Task<string> Login(LoginDTO dadosLogin)
        {
            try
            {
                string endpoint = _baseUrl + "/api/login";

                var jsonContent = JsonConvert.SerializeObject(dadosLogin);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);

                // 🔍 LOG: Ver o status code
                System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync();

                    // 🔍 LOG: Ver o JSON retornado
                    System.Diagnostics.Debug.WriteLine($"JSON Retornado: {jsonString}");

                    // 🔧 CORREÇÃO: Deserializar para um DTO tipado ao invés de dynamic
                    var usuarioApi = JsonConvert.DeserializeObject<UsuarioRespostaDTO>(jsonString);

                    if (usuarioApi != null)
                    {
                        // Converte o (int) 1 ou 2 para (string) "Administrador" ou "Colaborador"
                        string perfil = (usuarioApi.TipoUsuario == 1) ? "Administrador" : "Colaborador";

                        System.Diagnostics.Debug.WriteLine($"Perfil: {perfil}");
                        return perfil;
                    }
                }
                else
                {
                    // 🔍 LOG: Ver erro da API
                    string erro = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Erro da API: {erro}");
                }

                return null; // Falha no login
            }
            catch (Exception ex)
            {
                // 🔍 LOG: Ver exceções
                System.Diagnostics.Debug.WriteLine($"Exceção no Login: {ex.Message}");
                return null;
            }
        }
    }
}