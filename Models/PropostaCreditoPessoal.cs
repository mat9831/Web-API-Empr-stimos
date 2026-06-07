using System.Text.Json.Serialization;

namespace ConsignadoApi.Models
{
    public class PropostaCreditoPessoal
    {
        [JsonIgnore]
        public int Id { get; set; }

        // Dados do Cliente
        public string NomeCompleto { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

        // Dados do Empréstimo
        public decimal ValorSolicitado { get; set; }
        public int PrazoMeses { get; set; }
        public decimal TaxaJurosMensal { get; set; }
        public decimal ValorParcela { get; set; }
        public string Finalidade { get; set; } = string.Empty;

        // Dados Financeiros
        public decimal RendaMensal { get; set; }
        public decimal ValorPatrimonio { get; set; }
        public bool PossuiRestricao { get; set; }
        public int ScoreCredito { get; set; }

        // Status
        public string Status { get; set; } = "Pendente";
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataAtualizacao { get; set; }
        public string? Observacao { get; set; }
    }
    public class ConsultaPropostaRequest
    {
        public int? Id { get; set; }
        public string? CPF { get; set; }
    }

    public class DeletarPropostaRequest
    {
        public int Id { get; set; }
    }
}

