# Loja API Desafio

API REST desenvolvida em **.NET 6** organizada em camadas (`API`, `Application`, `Domain`, `Dto`, `Repository`, `Service` e `Data`), conteinerizada com **Docker**.

## Estrutura da Solution

- `LojaApiDesafio/` — Camada de apresentação (Controllers, configuração da API e `Program.cs`)
- `LojaApiDesafio.Dominain/` — Entidades e regras de domínio
- `LojaApiDesafio.Dto/` — Objetos de transferência de dados (DTOs e requests)
- `LojaApiDesafio.Service/` — Regras de serviço e interfaces
- `LojaApiDesafio.Repository/` — Acesso a dados e repositórios
- `LojaApiDesafio.Data/` — Contexto e persistência com banco de dados

## Pré-requisitos

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) (para execução local fora do Docker)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para build e execução em contêiner)

## Como rodar com Docker

Na pasta raiz da solução (`C:\LojaApiDesafio`), construa a imagem a partir do `Dockerfile`:

```powershell
docker build -t loja-api-desafio .
