namespace HeavyCode.Api.Queue
{
    public interface IRelatorioFireAndForgetQueue
    {
        void Enqueue(Guid jobId, int relatorioId);
        Task<(Guid JobId, int RelatorioId)> DequeueAsync(CancellationToken cancellationToken);
    }
}
