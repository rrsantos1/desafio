namespace PriceWorker.Models;

public sealed class ContratoMessage
{
    public decimal ValorEmprestimo { get; set; }
    public decimal TaxaJurosMensal { get; set; }
    public int PrazoMeses { get; set; }
}