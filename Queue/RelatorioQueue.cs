using System.Threading.Channels;

namespace HeavyCode.Api.Queue
{
    public class RelatorioQueue : IRelatorioQueue
    {
        private readonly Channel<int> _channel = Channel.CreateUnbounded<int>();

        public void Enqueue(int relatorioId)
            => _channel.Writer.TryWrite(relatorioId);

        public async Task<int> DequeueAsync(CancellationToken cancellationToken)
            => await _channel.Reader.ReadAsync(cancellationToken);
    }
}
