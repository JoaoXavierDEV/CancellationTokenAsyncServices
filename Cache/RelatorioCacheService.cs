using HeavyCode.Api.Models;
using System.Collections.Concurrent;

namespace HeavyCode.Api.Cache
{
    public class RelatorioCacheService
    {
        // Uma Task compartilhada por relatorioId — todos os clientes aguardam a mesma Task
        private readonly ConcurrentDictionary<int, TaskCompletionSource<Relatorio>> _cache = new();

        /// <summary>
        /// Retorna a Task existente ou cria uma nova.
        /// isNew=true indica que o trabalho deve ser enfileirado.
        /// </summary>
        public (bool isNew, Task<Relatorio> task) GetOrCreate(int relatorioId)
        {
            var newTcs = new TaskCompletionSource<Relatorio>(TaskCreationOptions.RunContinuationsAsynchronously);
            var existing = _cache.GetOrAdd(relatorioId, newTcs);
            return (ReferenceEquals(existing, newTcs), existing.Task);
        }

        public void Complete(int relatorioId, Relatorio relatorio)
        {
            if (_cache.TryGetValue(relatorioId, out var tcs))
                tcs.TrySetResult(relatorio);
        }

        public void Fail(int relatorioId, Exception ex)
        {
            if (_cache.TryGetValue(relatorioId, out var tcs))
                tcs.TrySetException(ex);

            // Remove da cache para permitir nova tentativa
            _cache.TryRemove(relatorioId, out _);
        }

        public bool JaConcluido(int relatorioId)
            => _cache.TryGetValue(relatorioId, out var tcs) && tcs.Task.IsCompletedSuccessfully;
    }
}
