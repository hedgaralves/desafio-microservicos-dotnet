# Desafio Microserviços - Plataforma E-commerce

## Visão Geral

Este projeto simula uma arquitetura de microserviços para uma plataforma de e-commerce, utilizando .NET 8, Docker, RabbitMQ, SQL Server, autenticação JWT e API Gateway.

### Microserviços
- **EstoqueService**: Cadastro, consulta e atualização de produtos.
- **VendasService**: Criação e consulta de pedidos, integração com estoque e RabbitMQ.
- **ApiGateway**: Autenticação JWT, roteamento centralizado e proxy para os microserviços.
- **Infra**: Integração RabbitMQ, utilitários e infraestrutura compartilhada.
- **Shared**: DTOs e contratos compartilhados.

## Como Executar

1. **Suba os containers do SQL Server e RabbitMQ:**
   ```sh
   docker-compose up -d
   ```

2. **Execute as migrations:**
   ```sh
   dotnet ef database update --project ./EstoqueService/EstoqueService.csproj --startup-project ./EstoqueService/EstoqueService.csproj
   dotnet ef database update --project ./VendasService/VendasService.csproj --startup-project ./VendasService/VendasService.csproj
   ```

3. **Rode os microserviços:**
   ```sh
   dotnet run --project ./EstoqueService/EstoqueService.csproj --urls=http://localhost:5001
   dotnet run --project ./VendasService/VendasService.csproj --urls=http://localhost:5002
   dotnet run --project ./ApiGateway/ApiGateway.csproj --urls=http://localhost:5000
   ```

## Fluxo de Autenticação
- Faça login em `POST /api/auth/login` no ApiGateway com:
  ```json
  { "username": "admin", "password": "admin" }
  ```
- Use o token JWT retornado para acessar os endpoints protegidos dos microserviços e do proxy.


## Exemplos de Proxy
- `GET /api/proxy/produtos` → EstoqueService
- `POST /api/proxy/produtos` → EstoqueService
- `PUT /api/proxy/produtos/{id}` → EstoqueService
- `DELETE /api/proxy/produtos/{id}` → EstoqueService
- `GET /api/proxy/pedidos` → VendasService
- `POST /api/proxy/pedidos` → VendasService

## Testes Automatizados
Para rodar todos os testes automatizados:
```sh
dotnet test ./EstoqueService/EstoqueService.csproj
dotnet test ./VendasService/VendasService.csproj
dotnet test ./ApiGateway/Tests/ApiGateway.Tests.csproj
```

## Publicação no GitHub
1. Faça commit de todas as alterações:
   ```sh
   git add .
   git commit -m "Finalização do desafio: microserviços, proxy, testes e documentação"
   git push origin main
   ```
2. Crie um README detalhado (já incluso neste repositório).
3. (Opcional) Crie um post ou gist explicando a arquitetura e os aprendizados.

## Observações
- RabbitMQ Management: http://localhost:15672 (usuário/senha: guest/guest)
- SQL Server: localhost:1433 (usuário: sa, senha: Your_password123)
- Todos os endpoints principais estão protegidos por JWT.

## Expansão
- Adicione novos microserviços facilmente.
- Implemente testes, logs e monitoramento conforme desejado.

---

Este projeto é um exemplo didático e pode ser expandido para cenários reais de produção.
