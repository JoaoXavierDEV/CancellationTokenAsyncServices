using HeavyCode.Api.Models;
using System.Collections.Concurrent;

namespace HeavyCode.Api.Jobs
{
    public class JobStore : IJobStore
    {
        private readonly ConcurrentDictionary<Guid, JobResult> _jobs = new();

        public Guid Criar(int relatorioId)
        {
            var id = Guid.NewGuid();
            _jobs[id] = new JobResult
            {
                Id = id,
                RelatorioId = relatorioId,
                Status = JobStatus.Pendente,
                CriadoEm = DateTime.UtcNow
            };
            return id;
        }

        public JobResult? Obter(Guid jobId)
            => _jobs.TryGetValue(jobId, out var job) ? job : null;

        public void AtualizarStatus(Guid jobId, JobStatus status)
        {
            if (_jobs.TryGetValue(jobId, out var job))
                job.Status = status;
        }

        public void Concluir(Guid jobId, Relatorio relatorio)
        {
            if (_jobs.TryGetValue(jobId, out var job))
            {
                job.Status = JobStatus.Concluido;
                job.Relatorio = relatorio;
                job.ConcluidoEm = DateTime.UtcNow;
            }
        }

        public void Falhar(Guid jobId, string erro)
        {
            if (_jobs.TryGetValue(jobId, out var job))
            {
                job.Status = JobStatus.Falhou;
                job.Erro = erro;
                job.ConcluidoEm = DateTime.UtcNow;
            }
        }

        public void AdicionarLog(Guid jobId, string mensagem)
        {
            if (_jobs.TryGetValue(jobId, out var job))
            {
                job.AdicionarLog(mensagem);
            }
        }
    }
}
