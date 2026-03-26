using Microsoft.AspNetCore.Mvc;
using PriceApi.Models;
using PriceApi.Services;
using PriceApi.Repositories;

namespace PriceApi.Controllers;

[ApiController]
[Route("api/price")]
public class PriceController : ControllerBase
{
    private readonly PriceService _service;
    private readonly EvolucaoContratoRepository _repo;

    public PriceController(PriceService service, EvolucaoContratoRepository repo) {
        _service = service;
        _repo = repo;
    }

    [HttpPost("calcular")]
    public async Task<IActionResult> Calcular([FromBody] PriceRequest request, [FromHeader(Name = "x-correlation-id")] string? correlationId)
    {
        correlationId ??= Guid.NewGuid().ToString();

        if (string.IsNullOrEmpty(request.Hash))
        {
            return BadRequest(new PriceApiResponse
            {
                Processed = false,
                CorrelationId = correlationId,
                Message = "Hash não informado"
            });
        }

        var jaExiste = await _repo.JaProcessadoAsync(request.Hash);

        if (jaExiste)
        {
            return Ok(new PriceApiResponse
            {
                Processed = false,
                CorrelationId = correlationId,
                Message = "Já processado anteriormente"
            });
        }

        var result = _service.Calcular(request);

        await _repo.InserirLoteAsync(result, request.Hash);

        return Ok(new PriceApiResponse
        {
            Processed = true,
            CorrelationId = correlationId,
            Message = "Processado com sucesso",
            Data = result
        });
    }
}