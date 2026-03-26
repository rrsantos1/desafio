using System.Text;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using PriceWorker.Models;
using System.Net.Http.Json;
using System.Security.Cryptography;

namespace PriceWorker;

public sealed class Worker : BackgroundService
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _httpClientFactory;

    public Worker(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _config = config;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var serviceBusClient = new ServiceBusClient(
            _config["ServiceBus:ConnectionString"]);

        var processor = serviceBusClient.CreateProcessor(
            _config["ServiceBus:QueueName"],
            new ServiceBusProcessorOptions());

        processor.ProcessMessageAsync += ProcessMessage;
        processor.ProcessErrorAsync += ErrorHandler;

        await processor.StartProcessingAsync(stoppingToken);
    }

    private async Task ProcessMessage(ProcessMessageEventArgs args)
    {
        var body = args.Message.Body.ToString();

        // 🔥 1. Gera correlationId por mensagem
        var correlationId = Guid.NewGuid().ToString();

        try
        {
            var message = JsonSerializer.Deserialize<ContratoMessage>(body);

            if (message == null ||
                message.ValorEmprestimo <= 0 ||
                message.TaxaJurosMensal <= 0 ||
                message.PrazoMeses <= 0)
            {
                throw new InvalidOperationException("Mensagem inválida");
            }

            var client = _httpClientFactory.CreateClient("price-api");

            // 🔥 2. Envia correlationId no header
            client.DefaultRequestHeaders.Remove("x-correlation-id"); // evita duplicação
            client.DefaultRequestHeaders.Add("x-correlation-id", correlationId);

            var hash = GerarHash(body);

            var response = await client.PostAsJsonAsync(
                "/api/price/calcular",
                new
                {
                    message.ValorEmprestimo,
                    message.TaxaJurosMensal,
                    message.PrazoMeses,
                    Hash = hash
                });

            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<PriceApiResponse>() ?? throw new InvalidOperationException("Resposta inválida da API");

            // 🔥 3. Log com correlationId
            await SendEvent(
                apiResponse.Processed ? "SUCESSO" : "IGNORADO",
                $"{body} | {apiResponse.Message}",
                apiResponse.CorrelationId
            );

            await args.CompleteMessageAsync(args.Message);
        }
        catch (Exception ex)
        {
            await SendEvent("ERRO", $"{body} | {ex.Message}", correlationId);

            await args.AbandonMessageAsync(args.Message);
        }
    }

    private static Task ErrorHandler(ProcessErrorEventArgs args)
    {
        Console.WriteLine(args.Exception.Message);
        return Task.CompletedTask;
    }

    private static string GerarHash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    private async Task SendEvent(string status, string mensagem, string correlationId)
    {
        await using var producer = new EventHubProducerClient(
            _config["EventHub:ConnectionString"],
            _config["EventHub:EventHubName"]);

        using var batch = await producer.CreateBatchAsync();

        var payload = JsonSerializer.Serialize(new
        {
            status,
            mensagem,
            correlationId,
            timestamp = DateTime.UtcNow
        });

        batch.TryAdd(new EventData(Encoding.UTF8.GetBytes(payload)));

        await producer.SendAsync(batch);
    }
}