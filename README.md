# 🍽️ CantinaOnline

API de delivery de comida no estilo iFood: comerciantes cadastram estabelecimentos e produtos, clientes consultam o cardápio. Projeto de estudo em arquitetura backend com .NET moderno.

## 🧱 Stack

### Backend

| Tecnologia | Função |
|------------|--------|
| .NET 8 + ASP.NET Core | Plataforma e camada HTTP (controllers) |
| Entity Framework Core 8 | ORM + Migrations (Code First) |
| PostgreSQL (Npgsql) | Banco de dados relacional |
| MediatR | CQRS (Commands e Queries) |
| FluentValidation | Validação de entrada (pipeline behavior) |
| ASP.NET Identity | Cadastro, hash de senha e papéis |
| JWT Bearer + Refresh Token | Autenticação, renovação de sessão e autorização por papel |
| Swagger (OpenAPI) | Documentação interativa, com botão Authorize |
| xUnit + Moq + FluentAssertions | Testes unitários |

### Infraestrutura

| Tecnologia | Função |
|------------|--------|
| Docker + Docker Compose | PostgreSQL em container |

## 📂 Estrutura do Projeto

```
cantinaonline/
│
├── src/
│   ├── CantinaOnline.API/             # Controllers, Program.cs, middleware de exceções, CurrentUser
│   ├── CantinaOnline.Application/     # Commands, Queries, Handlers, Validators, DTOs, interfaces
│   ├── CantinaOnline.Domain/          # Entidades, value objects, validadores de domínio e interfaces de repositório
│   └── CantinaOnline.Infrastructure/  # EF Core, Identity, JWT, repositórios, Migrations
│
├── tests/
│   └── CantinaOnline.UnitTests/       # Testes unitários (xUnit + Moq + FluentAssertions)
│
├── docker-compose.yml                 # PostgreSQL
├── README.md
└── ROADMAP.md                         # Fases e itens que ainda faltam
```

### Responsabilidades por camada

| Camada | Responsabilidade |
|--------|------------------|
| API | Receber requisições HTTP, autenticar, devolver respostas e erros (ProblemDetails) |
| Application | Orquestrar casos de uso via MediatR, validar entrada e checar permissão por recurso |
| Domain | Entidades e regras de negócio puras (inclui a validação de CNPJ), sem dependência de framework |
| Infrastructure | Banco de dados, ASP.NET Identity, geração de JWT e refresh token, repositórios |

O Domain e o Application não conhecem o ASP.NET Identity nem o EF Core: falam apenas com interfaces (`IIdentityService`, `IJwtTokenGenerator`, `IRefreshTokenGenerator`, `ICurrentUser`, repositórios), implementadas na Infrastructure e na API.

## ⚙️ Pré-requisitos

- .NET SDK 8
- Docker Desktop (ou Docker Engine + Compose)
- Git
- Ferramenta do EF Core: `dotnet tool install --global dotnet-ef`

```bash
dotnet --version     # 8.0.x
docker --version
dotnet ef --version
```

## ▶️ Como Rodar o Projeto

Todos os comandos abaixo partem da **raiz** do repositório.

### 1. Clonar

```bash
git clone <url-do-repositorio>
cd cantinaonline
```

### 2. Subir o banco

```bash
docker compose up -d postgres
docker compose ps
```

### 3. Configurar os segredos

A chave do JWT e as credenciais do Admin **não** ficam no repositório. Guarde-as com `user-secrets`:

```bash
dotnet user-secrets init --project src/CantinaOnline.API
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project src/CantinaOnline.API
dotnet user-secrets set "Admin:Email" "admin@cantinaonline.com" --project src/CantinaOnline.API
dotnet user-secrets set "Admin:Senha" "SuaSenhaForte123" --project src/CantinaOnline.API
```

Para conferir:

```bash
dotnet user-secrets list --project src/CantinaOnline.API
```

| Chave | Descrição |
|-------|-----------|
| `ConnectionStrings:Default` | String de conexão com o PostgreSQL |
| `Jwt:Key` | Chave de assinatura do token (mínimo de 32 caracteres) |
| `Jwt:Issuer` / `Jwt:Audience` | Já definidos em `appsettings.json` |
| `Jwt:ExpiraEmMinutos` | Validade do access token (padrão: 15 min) |
| `Jwt:RefreshExpiraEmDias` | Validade do refresh token (padrão: 7 dias) |
| `Admin:Email` / `Admin:Senha` | Credenciais do primeiro Admin, criado na inicialização |

### 4. Aplicar as migrations

Faça isso **antes** de subir a API: o seeder lê a tabela de papéis na inicialização.

```bash
dotnet ef database update \
  --project src/CantinaOnline.Infrastructure \
  --startup-project src/CantinaOnline.API
```

### 5. Subir a API

```bash
dotnet restore
dotnet build
dotnet run --project src/CantinaOnline.API
```

| Recurso | URL |
|---------|-----|
| API | http://localhost:5075 |
| Swagger | http://localhost:5075/swagger |

Na primeira subida, o seeder cria os papéis (`Admin`, `Comerciante`, `Cliente`) e o usuário Admin, com o e-mail e a senha definidos em `Admin:Email` e `Admin:Senha`.

### Parar tudo

```bash
# API: Ctrl+C no terminal

docker compose stop postgres     # mantém os dados
docker compose down              # remove o container (o volume continua)
```

## 👥 Usuários de Teste

Ambiente de **desenvolvimento**. Não use essas credenciais em produção.

| Papel | Nome | E-mail | Senha | Como é criado |
|-------|------|--------|-------|---------------|
| Comerciante | José | `jose@teste.com` | `Senha1234` | `POST /api/auth/registrar` |
| Comerciante | Pedro | `pedro@teste.com` | `Senha1234` | `POST /api/auth/registrar` |
| Cliente | Maria | `maria@teste.com` | `Senha1234` | `POST /api/auth/registrar` |

O **Admin** não é criado pela API: ele nasce no startup, com as credenciais dos `user-secrets` (passo 3). Ele existe só no Identity, sem perfil de negócio, então `GET /api/usuarios/me` devolve 404 para ele.

Corpo para registrar um usuário (o cadastro público só aceita `Cliente` e `Comerciante`):

```json
{
  "nome": "José",
  "email": "jose@teste.com",
  "senha": "Senha1234",
  "tipo": "Comerciante"
}
```

Regra de senha: mínimo de 8 caracteres, com maiúscula, minúscula e dígito. As mensagens de erro vêm em português.

### Usando o token no Swagger

1. `POST /api/auth/login` com e-mail e senha.
2. Copie o `accessToken`.
3. Clique em **Authorize** (cadeado), cole **só o token** (sem a palavra `Bearer`) e confirme.
4. Para trocar de usuário: **Authorize**, **Logout**, cole o novo token.

O access token expira em **15 minutos**. Quando isso acontecer (401), use o `refreshToken` em `POST /api/auth/refresh` para obter um novo par, ou faça login de novo.

### CNPJ para testes

O CNPJ é validado com dígito verificador. Estes são válidos:

| CNPJ | Com máscara |
|------|-------------|
| `12345678000195` | `12.345.678/0001-95` |
| `11222333000181` | `11.222.333/0001-81` |
| `11444777000161` | `11.444.777/0001-61` |

## 🔐 Autenticação e Autorização

| Conceito | Como funciona |
|----------|---------------|
| Cadastro | `Usuario` (domínio) e `ApplicationUser` (Identity) são criados na mesma transação, com o **mesmo Id** |
| Login | Valida e-mail e senha e devolve um access token (JWT, 15 min) com os claims `sub`, `email`, `jti` e um `role` por papel, mais um refresh token (7 dias) |
| Refresh token | Aleatório (64 bytes). **Só o hash SHA-256 vai para o banco**, então um vazamento do banco não expõe sessões |
| Rotação | Cada renovação gera um par novo e revoga o refresh anterior |
| Detecção de reuso | Se um refresh já revogado for apresentado de novo, todas as sessões do usuário são revogadas e a resposta é 401 |
| Logout | Revoga o refresh informado. É idempotente (token desconhecido ou já revogado não gera erro) |
| Mensagem de erro | Mesma resposta para "e-mail não existe" e "senha errada", para não revelar quais e-mails estão cadastrados |
| Autorização por papel | `[Authorize(Roles = ...)]` nos endpoints |
| Autorização por recurso | O `sub` do token precisa ser o `IdAdmin` do estabelecimento. O dono sempre vem do token, nunca do corpo da requisição |
| Perfil | O usuário só enxerga e altera o próprio perfil (o id vem do token) |

| Situação | Status |
|----------|--------|
| Sem token, token expirado, credenciais ou refresh token inválidos | 401 |
| Papel errado, ou recurso de outro comerciante | 403 |
| Estabelecimento, produto, opcional, categoria ou perfil inexistente | 404 |
| Dado duplicado (e-mail, CNPJ, nome de categoria, nome de opcional) | 409 |
| Validação de entrada (inclui CNPJ inválido) ou regra de domínio | 400 |

Limite conhecido: depois do logout, o access token continua válido até expirar (no máximo 15 minutos), como em qualquer JWT sem lista de bloqueio.

## 📦 Endpoints da API

### Autenticação

| Método | Endpoint | Acesso | Descrição |
|--------|----------|--------|-----------|
| POST | `/api/auth/registrar` | Público | Cadastrar Cliente ou Comerciante |
| POST | `/api/auth/login` | Público | Login, devolve `accessToken` e `refreshToken` |
| POST | `/api/auth/refresh` | Público | Troca um refresh token por um par novo (rotação) |
| POST | `/api/auth/logout` | Público | Revoga o refresh token informado |

### Perfil do usuário

| Método | Endpoint | Acesso | Descrição |
|--------|----------|--------|-----------|
| GET | `/api/usuarios/me` | Autenticado | Perfil do usuário logado, com o endereço (ou `null`) |
| PUT | `/api/usuarios/me/endereco` | Autenticado | Define ou troca o endereço do usuário logado |

### Categorias (globais, compartilhadas por todas as lojas)

| Método | Endpoint | Acesso | Descrição |
|--------|----------|--------|-----------|
| GET | `/api/categorias` | Público | Listar categorias |
| POST | `/api/categorias` | Admin | Criar categoria |

### Estabelecimentos

| Método | Endpoint | Acesso | Descrição |
|--------|----------|--------|-----------|
| POST | `/api/estabelecimentos` | Comerciante | Criar estabelecimento (o usuário logado vira o dono, CNPJ validado). Um comerciante pode ter vários |
| GET | `/api/estabelecimentos/meus` | Comerciante | Listar os estabelecimentos do comerciante logado |
| GET | `/api/estabelecimentos?pagina=1&tamanhoPagina=20` | Público | Listar todos, paginado (tamanho máximo: 50) |
| GET | `/api/estabelecimentos/{id}` | Público | Obter por id |

### Produtos

| Método | Endpoint | Acesso | Descrição |
|--------|----------|--------|-----------|
| POST | `/api/estabelecimentos/{id}/produtos` | Dono | Adicionar produto |
| GET | `/api/estabelecimentos/{id}/produtos?categoriaId=&pagina=1&tamanhoPagina=20` | Público | Listar produtos, com filtro por categoria e paginação |
| PUT | `/api/produtos/{id}` | Dono | Atualizar produto |
| PATCH | `/api/produtos/{id}/disponibilidade` | Dono | Ativar ou desativar produto |

### Opcionais do produto (ex.: complementos do açaí)

Um opcional é grátis (valor 0) ou pago (valor maior que 0). O nome é único dentro do produto, sem diferenciar maiúsculas de minúsculas.

| Método | Endpoint | Acesso | Descrição |
|--------|----------|--------|-----------|
| GET | `/api/produtos/{id}/opcionais` | Público | Listar os opcionais do produto |
| POST | `/api/produtos/{id}/opcionais` | Dono | Adicionar opcional |
| PUT | `/api/produtos/{id}/opcionais/{opcionalId}` | Dono | Atualizar opcional |
| DELETE | `/api/produtos/{id}/opcionais/{opcionalId}` | Dono | Remover opcional |

## 🗄️ Banco de Dados e Migrations

As migrations ficam em `src/CantinaOnline.Infrastructure/Persistence/Migrations/`.

```bash
# Criar nova migration
dotnet ef migrations add NomeDaMigration \
  --project src/CantinaOnline.Infrastructure \
  --startup-project src/CantinaOnline.API \
  --output-dir Persistence/Migrations

# Aplicar migrations
dotnet ef database update \
  --project src/CantinaOnline.Infrastructure \
  --startup-project src/CantinaOnline.API

# Listar migrations
dotnet ef migrations list \
  --project src/CantinaOnline.Infrastructure \
  --startup-project src/CantinaOnline.API

# Verificar se o modelo mudou desde a última migration
dotnet ef migrations has-pending-model-changes \
  --project src/CantinaOnline.Infrastructure \
  --startup-project src/CantinaOnline.API

# Desfazer a última migration (ainda não aplicada)
dotnet ef migrations remove \
  --project src/CantinaOnline.Infrastructure \
  --startup-project src/CantinaOnline.API
```

Pare a API antes de criar uma migration.

### Conferir dados no banco

```bash
docker compose exec postgres psql -U cantina -d cantinaonline -c 'select "Name" from "AspNetRoles";'
docker compose exec postgres psql -U cantina -d cantinaonline -c 'select "Id","Nome","Email","Tipo" from "Usuarios";'
docker compose exec postgres psql -U cantina -d cantinaonline -c 'select e."RazaoSocial", e."Cnpj", u."Email" from "Estabelecimentos" e join "Usuarios" u on u."Id" = e."IdAdmin";'
docker compose exec postgres psql -U cantina -d cantinaonline -c 'select p."Nome", p."Preco", p."Disponivel", e."RazaoSocial" from "Produtos" p join "Estabelecimentos" e on e."Id" = p."EstabelecimentoId";'
docker compose exec postgres psql -U cantina -d cantinaonline -c 'select p."Nome" as produto, o."Nome" as opcional, o."Gratis", o."Valor" from "OpcionaisProduto" o join "Produtos" p on p."Id" = o."ProdutoId" order by o."Nome";'
docker compose exec postgres psql -U cantina -d cantinaonline -c 'select u."Email", left(r."TokenHash",8) as hash, r."ExpiraEm", r."RevogadoEm" is not null as revogado from "RefreshTokens" r join "AspNetUsers" u on u."Id" = r."UsuarioId" order by r."CriadoEm";'
```

## 🧪 Testes

```bash
# Rodar todos os testes
dotnet test

# Listar os testes descobertos
dotnet test --list-tests

# Rodar apenas uma classe
dotnet test --filter "FullyQualifiedName~JwtTokenGeneratorTests"

# Saída detalhada
dotnet test --logger "console;verbosity=detailed"
```

| Tipo | Quantidade | Status |
|------|------------|--------|
| Unitários | 136 | ✅ Passando |
| Integração | — | ⏳ Pendente |
| CI (GitHub Actions) | — | ⏳ Pendente |

O que os testes cobrem: registro e login; geração e validação do JWT (aceito pelas mesmas regras da API); refresh token (rotação, expiração, detecção de reuso e logout); validação de CNPJ com dígito verificador; mensagens do Identity em português; categorias; estabelecimentos (incluindo "meus"); produtos e opcionais; perfil e endereço; e a autorização por recurso (dono consegue, outro comerciante recebe 403, inexistente recebe 404).

## 🏗️ Padrões e Princípios

| Padrão | Aplicação |
|--------|-----------|
| Clean Architecture | Domain e Application sem dependência de Identity, EF Core ou HTTP |
| CQRS | Commands e Queries separados via MediatR |
| Pipeline Behavior | `ValidationBehavior` valida todo request antes do handler |
| Repository + Unit of Work | Abstração do acesso a dados |
| DTO Pattern | Entidades nunca saem da API (o `IdAdmin`, por exemplo, não é exposto) |
| Agregado | `Estabelecimento` contém `Produto`, que contém `OpcionalProduto` (criados só pela raiz) |
| Value Object | `Endereco` (usado por estabelecimento e usuário) |
| Tratamento global de erros | `GlobalExceptionHandler` converte exceções em ProblemDetails (400, 401, 403, 404, 409) |
| Autorização por recurso | `EstabelecimentoAcesso.GarantirDono` + `ICurrentUser` |
| Regra de domínio compartilhada | `CnpjValidador` usado pela entidade e pelo validator |
| Tempo testável | `TimeProvider` injetado, com relógio fixo nos testes |
| Segredos fora do banco | Refresh token guardado apenas como hash SHA-256 |
| SOLID | Aplicado em todas as camadas |

## ✅ Status do Projeto

### Já implementado

| Funcionalidade | Status |
|----------------|--------|
| Clean Architecture (4 camadas) | ✅ |
| CQRS com MediatR + FluentValidation | ✅ |
| PostgreSQL + EF Core (Code First, migrations) | ✅ |
| Cadastro com ASP.NET Identity e papéis | ✅ |
| Mensagens de erro do Identity em português | ✅ |
| Login com JWT e autorização por papel | ✅ |
| Refresh token (rotação, detecção de reuso, logout) | ✅ |
| Primeiro Admin criado por configuração | ✅ |
| Categorias (Admin cria, público lista) | ✅ |
| Estabelecimentos com dono (criar, listar paginado, obter, listar os meus) | ✅ |
| Validação de CNPJ com dígito verificador | ✅ |
| Produtos com autorização por dono (adicionar, atualizar, disponibilidade, listar com filtro e paginação) | ✅ |
| Opcionais do produto (grátis ou pagos) com autorização por dono | ✅ |
| Perfil do usuário e endereço | ✅ |
| Tratamento global de erros (ProblemDetails) | ✅ |
| Swagger com autenticação | ✅ |
| Testes unitários (xUnit + Moq + FluentAssertions) | ✅ |
| Docker Compose (PostgreSQL) | ✅ |

### Próximas features

O plano completo, por fases, está no [ROADMAP.md](ROADMAP.md). As próximas:

| Feature | Skill que entra |
|---------|-----------------|
| Carrinho (Redis), com opcionais escolhidos | Cache, regras de negócio |
| Pedido com itens de preço congelado, transação e máquina de estados (pago, em preparo, entregue) | DDD, transação |
| Dapper para relatórios, junto com o EF, e SQL avançado (views, procedures, índices) | EF + Dapper, SQL avançado |
| Eventos de domínio e mensageria (RabbitMQ + MassTransit) | Filas |
| SignalR (status do pedido em tempo real) e Hangfire (jobs) | Tempo real, jobs |
| Imagem do produto (Blob Storage) | Cloud |
| Testes de integração (`WebApplicationFactory` + Testcontainers) | Testes |
| API no Docker Compose (segredos via `Jwt__Key`, `Admin__Email`, `Admin__Senha`) | Docker |
| CI/CD com GitHub Actions | CI/CD |
| Observabilidade (Serilog, OpenTelemetry) | Observabilidade |

## 👨‍💻 Autor

Projeto de estudo e evolução em arquitetura backend com .NET, autenticação JWT, autorização por recurso e boas práticas de Clean Architecture.
