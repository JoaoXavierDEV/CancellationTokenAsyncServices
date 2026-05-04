using System.Threading.Channels;

namespace HeavyCode.Api.Queue
{
    public class RelatorioFireAndForgetQueue : IRelatorioFireAndForgetQueue
    {
        private readonly Channel<(Guid JobId, int RelatorioId)> _channel =
            Channel.CreateUnbounded<(Guid, int)>();

        public void Enqueue(Guid jobId, int relatorioId)
            => _channel.Writer.TryWrite((jobId, relatorioId));

        public async Task<(Guid JobId, int RelatorioId)> DequeueAsync(CancellationToken cancellationToken)
            => await _channel.Reader.ReadAsync(cancellationToken);
    }
}
