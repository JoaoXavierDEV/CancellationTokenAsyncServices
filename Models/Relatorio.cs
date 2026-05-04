namespace HeavyCode.Api.Models;

public class Relatorio
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataGeracao { get; set; }
}
