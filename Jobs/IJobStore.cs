using HeavyCode.Api.Models;

namespace HeavyCode.Api.Jobs
{
    public interface IJobStore
    {
        Guid Criar(int relatorioId);
        JobResult? Obter(Guid jobId);
        void AtualizarStatus(Guid jobId, JobStatus status);
        void Concluir(Guid jobId, Relatorio relatorio);
        void Falhar(Guid jobId, string erro);
    }
}
