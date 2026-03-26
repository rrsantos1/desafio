namespace PriceApi.Models;

public sealed class PriceApiResponse
{
    public bool Processed { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public List<PriceResponseItem>? Data { get; set; }
}