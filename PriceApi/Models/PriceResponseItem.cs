namespace PriceApi.Models;

public sealed class PriceResponseItem
{
    public int Dia { get; set; }
    public decimal Prestacao { get; set; }
    public decimal JurosPeriodo { get; set; }
    public decimal Amortizacao { get; set; }
    public decimal SaldoAposPagar { get; set; }
}