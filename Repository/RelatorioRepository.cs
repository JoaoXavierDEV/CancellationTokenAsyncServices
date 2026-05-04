using HeavyCode.Api.Models;

namespace HeavyCode.Api.Repository
{
    public class RelatorioRepository
    {
        private static readonly List<Relatorio> _relatorios =
        [
            new() { Id = 1, Nome = "Relatório Mensal",   DataGeracao = DateTime.Now },
            new() { Id = 2, Nome = "Relatório Anual",    DataGeracao = DateTime.Now }
        ];

        public async Task<Relatorio> ObterRelatorio(int id, CancellationToken cancellationToken)
        {
            Console.WriteLine("Estou no repository");

            cancellationToken.Register(() => Console.WriteLine("Cancelamento recebido no RelatorioRepository."));

            await Task.Delay(TimeSpan.FromSeconds(6), cancellationToken);

            return _relatorios.First(r => r.Id == id);
        }
    }
}
