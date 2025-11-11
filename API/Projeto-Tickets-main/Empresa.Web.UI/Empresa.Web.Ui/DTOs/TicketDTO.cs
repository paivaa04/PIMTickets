using System;

namespace Empresa.Web.Ui.DTOs // (SEU NAMESPACE)
{
    // Usado para listar tickets na tabela
    public class TicketDTO
    {
        public int Id { get; set; }
        public string Assunto { get; set; }
        public string Status { get; set; }
        public string Prioridade { get; set; }
        public string NomeColaborador { get; set; }
        public DateTime DataAbertura { get; set; }
    }
}