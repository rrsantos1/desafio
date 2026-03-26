# 💼 Desafio Técnico — Worker + API PRICE + Event Hub

## 📌 Visão Geral

Esta solução implementa o processamento assíncrono de contratos de crédito utilizando o método de amortização PRICE, com arquitetura desacoplada baseada em:

* API HTTP para cálculo financeiro e persistência
* Worker Service para orquestração e resiliência
* Azure Service Bus (fila)
* Banco de dados relacional
* Azure Event Hub (telemetria/logs)

A solução também incorpora idempotência, correlação de requisições e resposta semântica da API, elevando o nível de robustez e rastreabilidade.

---

## 🧱 Arquitetura

```
Service Bus (Fila)
        ↓
     Worker (.NET)
        ↓ (HTTP)
     API PRICE
        ↓
     Banco de Dados
        ↓
     Event Hub (Logs)
```

---

## ⚙️ Tecnologias Utilizadas

* .NET 8
* ASP.NET Core Web API
* Worker Service (.NET)
* Dapper
* PostgreSQL
* Azure Service Bus
* Azure Event Hub
* Polly (resiliência e retry)

---

## 🚀 Como Executar o Projeto

### 🔧 Pré-requisitos

* .NET 8 SDK
* PostgreSQL
* Acesso ao Azure Service Bus e Event Hub
* PowerShell ou terminal compatível

---

## 📦 1. Clonar o projeto

```powershell
git clone https://github.com/rrsantos1/desafio.git
cd PriceSolution
```

---

## 🗄️ 2. Configurar Banco de Dados

### Criar banco

```sql
CREATE DATABASE price_db;
```

### Criar tabela

```sql
CREATE TABLE evolucao_contrato (
    id BIGSERIAL PRIMARY KEY,
    dia INT NOT NULL,
    prestacao DECIMAL(18,2) NOT NULL,
    juros_periodo DECIMAL(18,2) NOT NULL,
    amortizacao DECIMAL(18,2) NOT NULL,
    saldo_apos_pagar DECIMAL(18,2) NOT NULL,
    data_processamento TIMESTAMP NOT NULL DEFAULT NOW()
);
```

---

## 🔌 3. Configurar Connection String

### PriceApi/appsettings.json

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=price_db;Username=postgres;Password=postgres"
  }
}
```

---

## ☁️ 4. Configurar Azure

### PriceWorker/appsettings.json

```json
{
  "ServiceBus": {
    "ConnectionString": "<SUA_CONNECTION_STRING>",
    "QueueName": "queue-contrato-price"
  },
  "EventHub": {
    "ConnectionString": "<SUA_CONNECTION_STRING>",
    "EventHubName": "eh-credito-log"
  },
  "Api": {
    "BaseUrl": "http://localhost:5000"
  }
}
```

---

## ▶️ 5. Executar a API

```powershell
cd PriceApi
dotnet run
```

A API estará disponível em:

```
http://localhost:5000/swagger
```

---

## ▶️ 6. Executar o Worker

```powershell
cd PriceWorker
dotnet run
```

---

## 📩 7. Enviar mensagem para fila

Payload esperado:

```json
{
  "valorEmprestimo": 10000,
  "taxaJurosMensal": 1.8,
  "prazoMeses": 30
}
```

---

## 🔄 Fluxo de Processamento

1. Mensagem é publicada na fila (Service Bus)
2. Worker consome a mensagem
3. Worker valida os dados
4. Worker gera hash para idempotência
5. Worker chama a API de cálculo (com correlationId)
6. API valida idempotência e calcula a evolução diária (método PRICE)
7. API persiste os dados no banco (uma linha por dia)
8. API retorna resposta semântica (processed / ignored + dados)
9. Worker interpreta a resposta
10. Worker envia log estruturado para Event Hub
11. Mensagem é confirmada na fila

---

## 📊 Estrutura dos Dados

Cada contrato gera:

* 30 meses → 900 dias
* 900 registros no banco

Exemplo de registro:

```json
{
  "dia": 30,
  "prestacao": 434.31,
  "jurosPeriodo": 180.00,
  "amortizacao": 254.31,
  "saldoAposPagar": 9745.69
}
```

---

## 🔁 Resposta da API

A API retorna uma resposta estruturada:

```json
{
  "processed": true,
  "correlationId": "abc-123",
  "message": "Processado com sucesso",
  "data": [ ...900 registros... ]
}
```

Ou, em caso de reprocessamento:

```json
{
  "processed": false,
  "correlationId": "abc-123",
  "message": "Já processado anteriormente"
}
```

---

## 🧠 Decisões Técnicas

* Dapper: alta performance para inserção em lote
* Worker Service: processamento assíncrono desacoplado
* API separada: isolamento da regra de negócio e persistência
* Event Hub: observabilidade e rastreabilidade
* HTTP entre serviços: simplicidade e clareza arquitetural
* Idempotência via hash: evita reprocessamento
* CorrelationId: rastreabilidade ponta a ponta
* Resposta semântica da API: comunicação clara com o Worker

---

## ⚠️ Tratamento de Erros

* Validação de payload no Worker
* Try/catch com envio de logs para Event Hub
* Retry com Polly para chamadas HTTP
* Idempotência evita duplicidade de dados
* Mensagens inválidas são descartadas com log
* Falhas na API geram retry via política configurada

---

## 🔍 Possíveis Melhorias

* Docker Compose para ambiente completo
* Uso de COPY no PostgreSQL para alta performance
* Dead-letter queue para mensagens inválidas
* Monitoramento com Application Insights
* Circuit breaker com Polly
* Versionamento da API

---

## ✅ Conclusão

A solução atende aos requisitos do desafio, com:

* Arquitetura desacoplada
* Processamento assíncrono robusto
* Persistência eficiente
* Observabilidade via eventos
* Resiliência e idempotência
* Rastreabilidade completa

---

## 👨‍💻 Autor

Robson Santos