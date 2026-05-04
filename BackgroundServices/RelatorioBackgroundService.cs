using HeavyCode.Api.Cache;
using HeavyCode.Api.Queue;
using HeavyCode.Api.Repository;

namespace HeavyCode.Api.BackgroundServices
{
    public class RelatorioBackgroundService : BackgroundService
    {
        private readonly IRelatorioQueue _queue;
        private readonly RelatorioCacheService _cache;
        private readonly IServiceScopeFactory _scopeFactory;

        public RelatorioBackgroundService(
            IRelatorioQueue queue,
            RelatorioCacheService cache,
            IServiceScopeFactory scopeFactory)
        {
            _queue = queue;
            _cache = cache;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("RelatorioBackgroundService iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var relatorioId = await _queue.DequeueAsync(stoppingToken);

                try
                {
                    Console.WriteLine($"[BackgroundService] Gerando relatório {relatorioId} com stoppingToken...");

                    // Usa stoppingToken — independente do token do cliente
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

                    using var scope = _scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<RelatorioRepository>();
                    var relatorio = await repository.ObterRelatorio(relatorioId, stoppingToken);

                    // Completa a Task compartilhada — todos os clientes aguardando são notificados
                    _cache.Complete(relatorioId, relatorio);
                    Console.WriteLine($"[BackgroundService] Relatório {relatorioId} concluído e armazenado em cache.");
                }
                catch (OperationCanceledException)
                {
                    _cache.Fail(relatorioId, new OperationCanceledException("Aplicação encerrando."));
                    Console.WriteLine("[BackgroundService] Cancelado — aplicação encerrando.");
                }
                catch (Exception ex)
                {
                    _cache.Fail(relatorioId, ex);
                }
            }
        }
    }
}
