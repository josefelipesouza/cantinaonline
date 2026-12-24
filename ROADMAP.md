# 🗺️ Roadmap: CantinaOnline

Legenda: ✅ feito · 🔲 a fazer · ⭐ prioridade alta para as vagas .NET

Todos os comandos partem da raiz do repositório.

## Ordem sugerida

| Fase | Tema | Status | Por que nessa ordem |
|------|------|--------|---------------------|
| 0 | Base pronta | ✅ | Concluída |
| 1 | Fechar a base | ✅ | Concluída (só o item 1.8 foi adiado) |
| 2 | Carrinho e Pedido | 🔲 próxima | Núcleo do negócio, e o melhor caso de DDD e transação |
| 3 | SQL avançado e Dapper | 🔲 | Skill obrigatória, entra sobre dados reais de pedidos |
| 4 | Eventos e mensageria | 🔲 | Depende de o Pedido existir |
| 5 | Tempo real e jobs | 🔲 | Depende dos eventos de pedido |
| 6 | Qualidade e CI/CD | 🔲 | Testes de integração e pipeline, com a API já rica |
| 7 | Observabilidade e segurança | 🔲 | Melhor medir e proteger o que já existe |
| 8 | Cloud (Azure) | 🔲 | Deploy do conjunto pronto |
| 9 | Opcional: microsserviços e front-end | 🔲 | Só depois de o monolito estar sólido |

---

## ✅ Fase 0: Base pronta

- ✅ Clean Architecture (API, Application, Domain, Infrastructure)
- ✅ CQRS com MediatR + FluentValidation (pipeline behavior)
- ✅ EF Core 8 Code First + PostgreSQL + migrations
- ✅ ASP.NET Identity, cadastro com papéis (Admin, Comerciante, Cliente)
- ✅ Login com JWT e autorização por papel
- ✅ Primeiro Admin criado por configuração (user-secrets)
- ✅ Autorização por recurso (`ICurrentUser` + `GarantirDono`)
- ✅ Categorias, Estabelecimentos e Produtos (com paginação)
- ✅ Tratamento global de erros (ProblemDetails)
- ✅ 54 testes unitários (xUnit + Moq + FluentAssertions)
- ✅ Docker Compose com PostgreSQL
- ✅ README

---

## ✅ Fase 1: Fechar a base

| # | Item | Status | Detalhe |
|---|------|--------|---------|
| 1.1 | Commit da Parte C e dos testes de Swagger | ✅ | Produtos com autorização por dono |
| 1.2 | `GET /api/estabelecimentos/meus` | ✅ | Só Comerciante, filtra por `IdAdmin` |
| 1.3 | Validação de CNPJ com dígito verificador | ✅ | `CnpjValidador` no Domain, usado pela entidade e pelo validator |
| 1.4 | Mensagens do Identity em português | ✅ | `IdentityErrorDescriberPtBr` |
| 1.5 | Refresh token | ✅ | Access token de 15 min, refresh de 7 dias com rotação, detecção de reuso, logout e hash SHA-256 no banco |
| 1.6 | Opcionais do produto | ✅ | `OpcionalProduto` grátis ou pago, nome único por produto, CRUD só para o dono |
| 1.7 | Endereço do usuário | ✅ | `GET /api/usuarios/me` e `PUT /api/usuarios/me/endereco` |
| 1.8 | Seções do cardápio por estabelecimento (opcional) | ⏸️ adiado | Decisão: categorias continuam globais. Retomar só se o front-end pedir |

**Resultado:** 136 testes unitários passando e todos os endpoints validados no Swagger.

---

## 🔲 Fase 2: Carrinho e Pedido ⭐ (próxima)

Skills: DDD, transação, máquina de estados, Redis.

| # | Item | Detalhe |
|---|------|---------|
| 2.1 | Carrinho no Redis | Uma chave por cliente, TTL, um estabelecimento por carrinho. Redis entra no Docker Compose |
| 2.2 | Endpoints do carrinho | Adicionar (com opcionais escolhidos), remover, alterar quantidade, limpar, obter |
| 2.3 | Agregado `Pedido` | Raiz do agregado, com itens e value objects (`Dinheiro`, `Endereco`). O endereço de entrega vem do perfil do cliente |
| 2.4 | Preço congelado | O item guarda nome, preço e os opcionais escolhidos (nome e valor) do momento da compra |
| 2.5 | Máquina de estados | Criado, Pago, EmPreparo, SaiuParaEntrega, Entregue, Cancelado, com transições válidas |
| 2.6 | Checkout transacional | Valida disponibilidade, recalcula o total no servidor, grava pedido e limpa o carrinho |
| 2.7 | Regras de acesso | Cliente só vê os próprios pedidos; Comerciante só os do próprio estabelecimento |
| 2.8 | Pagamento simulado | Interface `IPagamentoGateway` com implementação fake |
| 2.9 | Domain events | `PedidoCriado`, `PedidoPago`, `PedidoCancelado` |
| 2.10 | Concorrência | Token de concorrência (`xmin` no PostgreSQL) para evitar pedido alterado por dois usuários, e refresh simultâneo com o mesmo token |

**Pronto quando:** fluxo cliente, carrinho, checkout, comerciante avançando o status, tudo coberto por testes unitários das transições.

---

## 🔲 Fase 3: SQL avançado e Dapper ⭐

Skills: SQL avançado, EF + Dapper juntos (escrita com EF, leitura com Dapper).

| # | Item | Detalhe |
|---|------|---------|
| 3.1 | Dapper no lado de leitura | `IDbConnectionFactory` + queries do CQRS com Dapper |
| 3.2 | Estabelecimentos num raio de X km | Haversine em SQL (ou PostGIS), com índice adequado |
| 3.3 | Relatório de vendas por período | Agregações, `GROUP BY`, window functions |
| 3.4 | Produtos mais vendidos | `ROW_NUMBER` / `RANK` por estabelecimento |
| 3.5 | Views | Ex.: `vw_vendas_diarias` mapeada como keyless entity ou lida via Dapper |
| 3.6 | Function ou stored procedure em PostgreSQL | Ex.: fechamento do dia, criada via migration |
| 3.7 | Índices e performance | `EXPLAIN ANALYZE` antes e depois, registrado em `docs/performance.md` |
| 3.8 | Seed de volume | Script para gerar milhares de pedidos e medir de verdade |

**Pronto quando:** cada consulta tem teste e o documento de performance mostra o ganho dos índices.

---

## 🔲 Fase 4: Eventos e mensageria ⭐

Skills: RabbitMQ, MassTransit, resiliência.

| # | Item | Detalhe |
|---|------|---------|
| 4.1 | RabbitMQ no Docker Compose | Painel de gerenciamento incluído |
| 4.2 | MassTransit | Publicar os domain events como mensagens |
| 4.3 | Outbox pattern | Evento gravado na mesma transação do pedido, publicado depois |
| 4.4 | Consumers | Notificação ao comerciante (novo pedido) e ao cliente (status) |
| 4.5 | E-mail com MailKit | Opcional, atrás de uma interface `INotificador` |
| 4.6 | Retry e dead-letter | Política de repetição e fila de erros |
| 4.7 | Idempotência | Consumer que tolera mensagem duplicada |
| 4.8 | Polly | Retry e circuit breaker no gateway de pagamento e na geocodificação |

---

## 🔲 Fase 5: Tempo real e jobs

| # | Item | Detalhe |
|---|------|---------|
| 5.1 | SignalR | Hub de pedidos: cliente acompanha o status ao vivo |
| 5.2 | Autenticação no hub | JWT via query string; grupos por pedido |
| 5.3 | Hangfire | Painel protegido, armazenamento no PostgreSQL |
| 5.4 | Job: cancelar pedido não pago | Após 15 minutos |
| 5.5 | Job: relatório diário | Resumo de vendas por estabelecimento |
| 5.6 | Job: limpar refresh tokens | Apagar tokens expirados ou revogados há mais de 30 dias |
| 5.7 | Cache de cardápio no Redis | Invalidação ao alterar produto ou opcional |

---

## 🔲 Fase 6: Qualidade e CI/CD ⭐

| # | Item | Detalhe |
|---|------|---------|
| 6.1 | Testes de integração | `WebApplicationFactory` + Testcontainers (PostgreSQL, Redis, RabbitMQ) |
| 6.2 | Cenários de ponta a ponta | Registro, login, refresh, criar estabelecimento, produto, carrinho, pedido |
| 6.3 | Testes de autorização | 401, 403 e 404 para cada endpoint protegido |
| 6.4 | Cobertura | Coverlet + relatório; meta de 80% em Application e Domain |
| 6.5 | Dockerfile da API | Multi-stage, usuário não root |
| 6.6 | API no Docker Compose | Segredos por variáveis (`Jwt__Key`, `Admin__Email`, `Admin__Senha`) |
| 6.7 | GitHub Actions | Build, testes unitários, testes de integração, cobertura, imagem Docker |
| 6.8 | Proteção da branch `main` | Pull Request obrigatório com CI verde |
| 6.9 | Fluxo de PR e Conventional Commits | Documentado no README |
| 6.10 | Versionamento da API | `/api/v1` + Swagger por versão |

---

## 🔲 Fase 7: Observabilidade e segurança

| # | Item | Detalhe |
|---|------|---------|
| 7.1 | Serilog | Logs estruturados, com `CorrelationId` por requisição |
| 7.2 | OpenTelemetry | Traces e métricas da API, EF Core e HTTP |
| 7.3 | Grafana (+ Prometheus ou Tempo) | Dashboards no Docker Compose |
| 7.4 | Health checks | `/health` com PostgreSQL, Redis e RabbitMQ |
| 7.5 | Rate limiting | Limite no login, no registro e no refresh, contra força bruta |
| 7.6 | Bloqueio de conta | Lockout do Identity após tentativas falhas |
| 7.7 | Cabeçalhos de segurança e CORS | Política explícita por ambiente |
| 7.8 | Revisão OWASP Top 10 | Checklist aplicado ao projeto |
| 7.9 | LGPD | Consentimento no cadastro, exportação dos dados e exclusão ou anonimização da conta |
| 7.10 | Auditoria | Quem alterou o quê (campos `CriadoEm` e `AtualizadoEm` já existem) |
| 7.11 | OAuth2 / OpenID Connect (opcional) | Login externo com Google ou Keycloak, convivendo com o login atual |

---

## 🔲 Fase 8: Cloud (Azure) ⭐

| # | Item | Detalhe |
|---|------|---------|
| 8.1 | Deploy no Azure App Service ou Container Apps | Imagem do Docker publicada em um registry |
| 8.2 | Azure Database for PostgreSQL | Migrations aplicadas pelo pipeline |
| 8.3 | Key Vault | `Jwt:Key`, senha do Admin e connection string fora do repositório |
| 8.4 | Blob Storage | Foto do produto (upload com validação de tipo e tamanho) |
| 8.5 | Application Insights | Ligado ao OpenTelemetry |
| 8.6 | Service Bus (alternativa ao RabbitMQ) | Opcional, via MassTransit |
| 8.7 | Pipeline de deploy | GitHub Actions ou Azure DevOps |
| 8.8 | Azure Functions | Opcional: processar imagem enviada |
| 8.9 | Certificação | AZ-900, depois AZ-204 |

---

## 🔲 Fase 9: Opcional, depois do monolito sólido

| # | Item | Detalhe |
|---|------|---------|
| 9.1 | Monolito modular | Separar módulos (Catálogo, Pedidos, Notificações) com fronteiras claras |
| 9.2 | Microsserviços enxutos | Extrair 2 ou 3 serviços, cada um com seu banco |
| 9.3 | API Gateway | YARP |
| 9.4 | gRPC | Comunicação interna entre dois serviços |
| 9.5 | Kafka | Opcional, para comparar com RabbitMQ |
| 9.6 | Front-end | Angular (o mais comum com .NET), React ou Blazor |
| 9.7 | MongoDB | Opcional: histórico de eventos ou avaliações |

Recomendação: só extraia microsserviços se conseguir explicar o motivo (escala, time ou ciclo de deploy). Um monolito modular bem feito vale mais em entrevista do que três serviços mal separados.

---

## 📊 Mapa das vagas .NET para as fases

| Requisito da vaga | Fase |
|-------------------|------|
| C# moderno, .NET 8, ASP.NET Core, Swagger | ✅ 0 |
| EF Core (migrations, LINQ, Code First) | ✅ 0 |
| PostgreSQL | ✅ 0 |
| SOLID, Clean Architecture, CQRS, MediatR | ✅ 0 |
| Testes unitários (xUnit, Moq) | ✅ 0 e 1 (136 testes) |
| JWT, ASP.NET Identity, autorização por papel e recurso | ✅ 0 |
| Refresh token | ✅ 1 |
| OAuth2 / OpenID Connect | 7 (opcional) |
| DDD (agregados, value objects, domain events) | 2 (agregado e value object já começaram na Fase 1) |
| Redis | 2 e 5 |
| SQL avançado (views, procedures, performance) | 3 |
| Dapper junto com EF | 3 |
| RabbitMQ, MassTransit | 4 |
| Polly | 4 |
| SignalR, Hangfire | 5 |
| Testes de integração (Testcontainers) | 6 |
| Docker, CI/CD (GitHub Actions) | 6 |
| Serilog, OpenTelemetry, Grafana | 7 |
| OWASP e LGPD | 7 |
| Azure (App Service, Key Vault, Blob Storage) | 8 |
| Microsserviços, gRPC | 9 |
| Angular, React ou Blazor | 9 |
| Scrum, Kanban, inglês técnico | Contínuo |

## 🔁 Contínuo, em todas as fases

- Um commit por etapa, com mensagem no padrão `feat:`, `fix:`, `test:`, `docs:`.
- Testes novos a cada feature, sem deixar a cobertura cair.
- Atualizar o README e este roadmap ao fechar cada fase.
- Organizar o trabalho em um quadro Kanban (GitHub Projects), com uma issue por item.
- Escrever os commits e o README em inglês nas fases finais, para treinar o inglês técnico.
