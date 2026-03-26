namespace PriceApi.Models;

public sealed class PriceRequest
{
    public decimal ValorEmprestimo { get; set; }
    public decimal TaxaJurosMensal { get; set; }
    public int PrazoMeses { get; set; }
    public string? Hash { get; set; }
}