using HeavyCode.Api.Models;

namespace HeavyCode.Api.Jobs
{
    public enum JobStatus { Pendente, Processando, Concluido, Falhou }

    public class JobResult
    {
        public Guid Id { get; set; }
        public int RelatorioId { get; set; }
        public JobStatus Status { get; set; }
        public Relatorio? Relatorio { get; set; }
        public string? Erro { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? ConcluidoEm { get; set; }
    }
}
