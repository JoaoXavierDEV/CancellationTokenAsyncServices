using HeavyCode.Api.Models;

namespace HeavyCode.Api.Jobs
{
    public interface IJobStore
    {
        Guid Criar(int relatorioId);
        JobResult? Obter(Guid jobId);
        void AtualizarStatus(Guid jobId, JobStatus status);
        void Concluir(Guid jobId, Relatorio relatorio);
        void Falhar(Guid jobId, string erro);
        /// <summary>
        /// Adicionar log personalizado para um job específico, útil para rastrear o progresso e diagnosticar problemas durante o processamento.
        /// Exemplo de uso: "Iniciando processamento", "Conectando ao banco de dados", "Processamento concluído com sucesso", "Erro ao processar: detalhes do erro", etc.
        /// </summary>
        /// <param name="jobId">O ID do job para o qual o log será adicionado.</param>
        /// <param name="mensagem">A mensagem de log a ser adicionada.</param>
        void AdicionarLog(Guid jobId, string mensagem);
    }
}
