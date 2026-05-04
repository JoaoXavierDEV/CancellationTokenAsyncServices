using HeavyCode.Api.Models;
using HeavyCode.Api.Repository;

namespace HeavyCode.Api.Service
{
    public class RelatorioService
    {
        private readonly RelatorioRepository _relatorioRepository;

        public RelatorioService(RelatorioRepository relatorioRepository)
        {
            _relatorioRepository = relatorioRepository;
        }

        public async Task<Relatorio> GerarRelatorioSemToken(int id)
        {
            await Task.Delay(TimeSpan.FromSeconds(3));

            Console.WriteLine("Estou na RelatorioService — sem token.");

            return await _relatorioRepository.ObterRelatorio(id, CancellationToken.None);
        }

        public async Task<Relatorio> GerarRelatorio(int id, CancellationToken cancellationToken)
        {
            Console.WriteLine("Estou na RelatorioService.");
            cancellationToken.Register(() => Console.WriteLine("Cancelamento recebido na RelatorioService."));
            return await _relatorioRepository.ObterRelatorio(id, cancellationToken);
        }
    }
}
