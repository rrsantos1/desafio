using PriceApi.Models;

namespace PriceApi.Services;

public sealed class PriceService
{
    public List<PriceResponseItem> Calcular(PriceRequest request)
    {
        var dias = request.PrazoMeses * 30;
        var taxaMensal = request.TaxaJurosMensal / 100m;

        var taxaDiaria = (decimal)Math.Pow((double)(1 + taxaMensal), 1.0 / 30.0) - 1;

        var prestacao = request.ValorEmprestimo *
            taxaMensal * (decimal)Math.Pow((double)(1 + taxaMensal), request.PrazoMeses) /
            ((decimal)Math.Pow((double)(1 + taxaMensal), request.PrazoMeses) - 1);

        var saldo = request.ValorEmprestimo;

        var lista = new List<PriceResponseItem>();

        for (int dia = 1; dia <= dias; dia++)
        {
            var jurosDia = saldo * taxaDiaria;

            decimal amortizacao = 0;
            decimal prestacaoDia = 0;

            if (dia % 30 == 0)
            {
                prestacaoDia = prestacao;
                amortizacao = prestacao - jurosDia;
                saldo -= amortizacao;
            }
            else
            {
                saldo += jurosDia;
            }

            lista.Add(new PriceResponseItem
            {
                Dia = dia,
                Prestacao = Math.Round(prestacaoDia, 2),
                JurosPeriodo = Math.Round(jurosDia, 2),
                Amortizacao = Math.Round(amortizacao, 2),
                SaldoAposPagar = Math.Round(saldo, 2)
            });
        }

        return lista;
    }
}