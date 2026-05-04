using HeavyCode.Api.BackgroundServices;
using HeavyCode.Api.Cache;
using HeavyCode.Api.Jobs;
using HeavyCode.Api.Middlewares;
using HeavyCode.Api.Queue;
using HeavyCode.Api.Repository;
using HeavyCode.Api.Service;

namespace HeavyCode.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Timeout via atributo [RequestTimeout]
            builder.Services.AddRequestTimeouts();

            // Handler global de exceções
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            builder.Services.AddScoped<RelatorioService>();
            builder.Services.AddScoped<RelatorioRepository>();

            // Fila, cache e background service — Fire and Wait com cache por relatorioId
            builder.Services.AddSingleton<RelatorioCacheService>();
            builder.Services.AddSingleton<IRelatorioQueue, RelatorioQueue>();
            builder.Services.AddHostedService<RelatorioBackgroundService>();

            // Fila, job store e background service — Fire and Forget
            builder.Services.AddSingleton<IRelatorioFireAndForgetQueue, RelatorioFireAndForgetQueue>();
            builder.Services.AddSingleton<IJobStore, JobStore>();
            builder.Services.AddHostedService<RelatorioFireAndForgetBackgroundService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseExceptionHandler();
            app.UseHttpsRedirection();
            app.UseRequestTimeouts();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
