# Zelda Integration API (.NET 9)

Este projeto é uma Web API desenvolvida em **.NET 9** que realiza a integração com a [Zelda API](https://github.com/deliton/zelda-api) para buscar informações sobre personagens da franquia "The Legend of Zelda".

## Funcionalidades

- Listagem de personagens com suporte a paginação (`limit` e `page`).
- Busca de personagens por nome.
- Busca de personagem por ID específico.
- Documentação interativa com **Swagger**.

## Tecnologias Utilizadas

- **.NET 9 SDK**
- **ASP.NET Core Web API**
- **HttpClient** para consumo de API externa.
- **Swashbuckle (Swagger)** para documentação.

## Como Executar

1. Certifique-se de ter o [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) instalado.
2. Clone ou baixe este repositório.
3. Navegue até a pasta do projeto:
   ```bash
   cd ZeldaIntegrationApi/ZeldaIntegrationApi
   ```
4. Execute o projeto:
   ```bash
   dotnet run
   ```
5. Acesse o Swagger no navegador:
   - `http://localhost:5000/` (ou a porta indicada no terminal)

## Estrutura do Projeto

- `Controllers/CharactersController.cs`: Endpoints da API.
- `Services/ZeldaService.cs`: Lógica de consumo da API externa.
- `Models/ZeldaModels.cs`: Classes de dados para mapeamento do JSON.
- `Program.cs`: Configurações de injeção de dependência e middleware.
