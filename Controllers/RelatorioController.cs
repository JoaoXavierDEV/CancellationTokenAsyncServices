using HeavyCode.Api.Cache;
using HeavyCode.Api.Jobs;
using HeavyCode.Api.Models;
using HeavyCode.Api.Queue;
using HeavyCode.Api.Service;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;

namespace HeavyCode.Api.Controllers
{
    [ApiController]
    [Route("Relatorio")]
    public class RelatorioController : ControllerBase
    {
        private readonly RelatorioService _relatorioService;
        private readonly IRelatorioQueue _queue;
        private readonly RelatorioCacheService _relatorioCache;
        private readonly IRelatorioFireAndForgetQueue _fireAndForgetQueue;
        private readonly IJobStore _jobStore;

        public RelatorioController(
            RelatorioService relatorioService,
            IRelatorioQueue queue,
            RelatorioCacheService relatorioCache,
            IRelatorioFireAndForgetQueue fireAndForgetQueue,
            IJobStore jobStore)
        {
            _relatorioService = relatorioService;
            _queue = queue;
            _relatorioCache = relatorioCache;
            _fireAndForgetQueue = fireAndForgetQueue;
            _jobStore = jobStore;
        }

        // 1. Sem token — operação não pode ser cancelada pelo cliente
        [HttpGet("SemToken")]
        public async Task<ActionResult<Relatorio>> SemToken(int id)
        {
            try
            {
                Console.WriteLine("Estou na controller - sem token.");

                await Task.Delay(TimeSpan.FromSeconds(4));

                return await _relatorioService.GerarRelatorioSemToken(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Erro ao gerar relatório.");
            }
            finally
            {
                Console.WriteLine("==================== Finalizado ====================");
            }
        }

        // 2. Com token — ASP.NET Core injeta o token da requisição automaticamente
        [HttpGet("ComToken")]
        public async Task<ActionResult<Relatorio>> ComToken(int id, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine("Estou na controller.");

                await Task.Delay(TimeSpan.FromSeconds(4), cancellationToken);

                return await _relatorioService.GerarRelatorio(id, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operação cancelada pelo cliente.");
                return StatusCode(499, "Operação cancelada pelo cliente.");
            }
            finally
            {
                Console.WriteLine("==================== Finalizado ====================");
            }
        }

        // 3. Com timeout via CancelAfter — cancela automaticamente após 3s
        [HttpGet("ComTimeout")]
        public async Task<ActionResult<Relatorio>> ComTimeout(int id, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine("Estou na controller.");


                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(TimeSpan.FromSeconds(3));

                await Task.Delay(TimeSpan.FromSeconds(4), cts.Token);

                return await _relatorioService.GerarRelatorio(id, cts.Token);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("Cancelamento do cliente.");
                return StatusCode(499, "Operação cancelada pelo cliente.");
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("Timeout.");
                return StatusCode(499, "Operação cancelada por timeout.");
            }
            finally
            {
                Console.WriteLine("==================== Finalizado ====================");
            }
        }


        // 4. Com timeout via atributo — middleware cancela o token após o tempo definido
        // F5(com depurador)  Timeout middleware desativado — o atributo não tem efeito
        // Ctrl+F5 / dotnet run    Timeout middleware ativo — funciona normalmente
        [RequestTimeout(3000)]
        [HttpGet("ComTimeoutAtributo")]
        public async Task<ActionResult<Relatorio>> ComTimeoutAtributo(int id, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine("Estou na controller.");

                await Task.Delay(TimeSpan.FromSeconds(4), cancellationToken);

                return await _relatorioService.GerarRelatorio(id, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Timeout pelo atributo [RequestTimeout].");
                return StatusCode(499, "Operação cancelada por timeout (atributo).");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Erro ao gerar relatório.");
            }
            finally
            {
                Console.WriteLine("==================== Finalizado ====================");
            }
        }

        // 5. Com callback — cts.Token.Register executa ação ao cancelar
        [HttpGet("ComCallback")]
        public async Task<ActionResult<Relatorio>> ComCallback(int id, CancellationToken cancellationToken)
        {
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(TimeSpan.FromSeconds(3));

                cts.Token.Register(() =>
                {
                    // Executado ao cancelar: liberar recursos, logar, notificar, etc.
                    Console.WriteLine("Callback executado: operação cancelada.");
                });

                Console.WriteLine("Estou na controller.");

                await Task.Delay(TimeSpan.FromSeconds(4), cts.Token);

                return await _relatorioService.GerarRelatorio(id, cts.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operação cancelada (com callback).");
                return StatusCode(499, "Operação cancelada.");
            }
            finally
            {
                Console.WriteLine("==================== Finalizado ====================");
            }
        }

        // 6. Com background service — cache compartilhada por relatorioId
        //    1ª chamada: enfileira e aguarda; cliente pode fechar, background service continua
        //    2ª chamada: retorna imediatamente se já concluído, ou aguarda se ainda processando
        [HttpGet("ComBackgroundService")]
        public async Task<ActionResult<Relatorio>> ComBackgroundService(int id, CancellationToken cancellationToken)
        {
            try
            {
                var (isNew, task) = _relatorioCache.GetOrCreate(id);

                if (isNew)
                {
                    Console.WriteLine($"[ComBackgroundService] Relatório {id} enfileirado para processamento.");
                    _queue.Enqueue(id);
                }
                else if (task.IsCompletedSuccessfully)
                {
                    Console.WriteLine($"[ComBackgroundService] Relatório {id} retornado do cache.");
                }
                else
                {
                    Console.WriteLine($"[ComBackgroundService] Relatório {id} já está sendo processado — aguardando...");
                }

                // WaitAsync cancela só este cliente; a task compartilhada continua rodando
                return await task.WaitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"[ComBackgroundService] Cliente cancelou — background service continua processando {id}.");
                return StatusCode(499, "Cancelado enquanto aguardava o processamento.");
            }
            finally
            {
                Console.WriteLine("==================== Finalizado ====================");
            }
        }

        // 7. Exceção global — sem try/catch; o GlobalExceptionHandler middleware trata
        [HttpGet("ExcecaoGlobal")]
        public async Task<ActionResult<Relatorio>> ExcecaoGlobal(int id, CancellationToken cancellationToken)
        {
            return await _relatorioService.GerarRelatorio(id, cancellationToken);
        }

        // 8a. Fire and Forget — retorna 202 imediatamente; cliente não aguarda o resultado
        [HttpGet("FireAndForget")]
        public ActionResult<object> FireAndForget(int relatorioId)
        {
            Guid jobId = _jobStore.Criar(relatorioId);
            _fireAndForgetQueue.Enqueue(jobId, relatorioId);

            Console.WriteLine($"[FireAndForget] Job {jobId} enfileirado — respondendo 202 imediatamente.");

            return Accepted(new { jobId });
        }

        // 8b. Consulta status e resultado do job pelo jobId
        [HttpGet("Job/{jobId}")]
        public ActionResult<JobResult> ConsultarJob(Guid jobId)
        {
            JobResult? job = _jobStore.Obter(jobId);
            if (job is null)
                return NotFound($"Job {jobId} não encontrado.");

            return Ok(job);
        }
    }
}

