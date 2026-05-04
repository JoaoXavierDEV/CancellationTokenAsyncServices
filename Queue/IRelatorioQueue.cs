namespace HeavyCode.Api.Queue
{
    public interface IRelatorioQueue
    {
        void Enqueue(int relatorioId);
        Task<int> DequeueAsync(CancellationToken cancellationToken);
    }
}
