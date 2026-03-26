using Dapper;
using Npgsql;
using PriceApi.Models;

namespace PriceApi.Repositories;

public sealed class EvolucaoContratoRepository
{
    private readonly string _connectionString;

    public EvolucaoContratoRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string não encontrada");
    }

    

    public async Task<bool> JaProcessadoAsync(string hash)
    {
        const string sql = "SELECT 1 FROM evolucao_contrato WHERE hash_contrato = @hash LIMIT 1";

        await using var connection = new NpgsqlConnection(_connectionString);

        var result = await connection.QueryFirstOrDefaultAsync<int?>(sql, new { hash });

        return result.HasValue;
    }
    public async Task InserirLoteAsync(IEnumerable<PriceResponseItem> itens, string hash)
    {
        const string sql = @"
            INSERT INTO evolucao_contrato
            (dia, prestacao, juros_periodo, amortizacao, saldo_apos_pagar, hash_contrato, data_processamento)
            VALUES
            (@Dia, @Prestacao, @JurosPeriodo, @Amortizacao, @SaldoAposPagar, @Hash, NOW());
        ";

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        var data = itens.Select(x => new
        {
            x.Dia,
            x.Prestacao,
            x.JurosPeriodo,
            x.Amortizacao,
            x.SaldoAposPagar,
            Hash = hash
        });

        await connection.ExecuteAsync(sql, data, transaction);

        await transaction.CommitAsync();
    }
}