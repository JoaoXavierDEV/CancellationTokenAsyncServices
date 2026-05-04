using HeavyCode.Api.Jobs;
using HeavyCode.Api.Queue;
using HeavyCode.Api.Repository;

namespace HeavyCode.Api.BackgroundServices
{
    public class RelatorioFireAndForgetBackgroundService : BackgroundService
    {
        private readonly IRelatorioFireAndForgetQueue _queue;
        private readonly IJobStore _jobStore;
        private readonly IServiceScopeFactory _scopeFactory;

        public RelatorioFireAndForgetBackgroundService(
            IRelatorioFireAndForgetQueue queue,
            IJobStore jobStore,
            IServiceScopeFactory scopeFactory)
        {
            _queue = queue;
            _jobStore = jobStore;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("RelatorioFireAndForgetBackgroundService iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var (jobId, relatorioId) = await _queue.DequeueAsync(stoppingToken);

                _jobStore.AtualizarStatus(jobId, JobStatus.Processando);

                _jobStore.AdicionarLog(jobId, "Iniciando processamento do job.");

                try
                {
                    Console.WriteLine($"[FireAndForget] Processando job {jobId}...");

                    // Cliente já recebeu 202 e não está mais aguardando — usa só stoppingToken
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

                    using var scope = _scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<RelatorioRepository>();
                    var relatorio = await repository.ObterRelatorio(relatorioId, stoppingToken);

                    _jobStore.Concluir(jobId, relatorio);
                    _jobStore.AdicionarLog(jobId, "Job concluído com sucesso.");
                    Console.WriteLine($"[FireAndForget] Job {jobId} concluído.");
                }
                catch (OperationCanceledException)
                {
                    _jobStore.Falhar(jobId, "Aplicação encerrando.");
                    _jobStore.AdicionarLog(jobId, "Job cancelado — aplicação encerrando.");
                    Console.WriteLine($"[FireAndForget] Job {jobId} cancelado — app encerrando.");
                }
                catch (Exception ex)
                {
                    _jobStore.Falhar(jobId, ex.Message);
                    _jobStore.AdicionarLog(jobId, $"Job falhou: {ex.Message}");
                    Console.WriteLine($"[FireAndForget] Job {jobId} falhou: {ex.Message}");
                }
            }
        }
    }
}
