# Gerenciador de Agendas - API Backend

## Descrição da Aplicação
API RESTful desenvolvida em ASP.NET Core para gerenciamento de projetos, controle de prazos, controle de acesso baseado em funções, auditoria de alterações e envio de notificações automatizadas via e-mail.

## Tecnologias Utilizadas
- .NET 10 / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL / Supabase
- ASP.NET Core Identity (Autenticação via Cookies)
- SendGrid API (Serviço de envio de e-mails)
- Swagger / OpenAPI 

## Pré-requisitos
- .NET 10 SDK instalado na máquina.
- Chave de API válida do SendGrid para envio de e-mails.
- Uma instância PostgreSQL no Supabase para o ambiente publicado.

## Configuração do Ambiente

1. Navegue até a pasta raiz do projeto backend.
2. Crie ou modifique o arquivo `.env` na raiz do projeto contendo a sua chave da API do SendGrid:
```env
SENDGRID_API_KEY=sua_chave_sendgrid_aqui
ADMIN_USER_PASSWORD=senha
ConnectionStrings__DefaultConnection=Host=aws-1-us-east-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.rmybgvnwmenniznbtbes;Password=[YOUR_PASS];SSL Mode=Require;Trust Server Certificate=true
```
3. Se quiser rodar localmente sem usar o Supabase, ajuste `ConnectionStrings__DefaultConnection` para um PostgreSQL local no arquivo `appsettings.json` ou como variável de ambiente.

## Como Iniciar a Aplicação

1. Restaure as dependências do projeto:
```bash
dotnet restore
```

2. Execute o projeto:
```bash
dotnet run
```

Observação: Na inicialização da aplicação, as migrações do banco PostgreSQL são aplicadas automaticamente, e o povoamento inicial (seed) de papéis e usuário administrador é realizado.

### Publicação no Render

O `Dockerfile` da API está pronto para o Render. Configure no serviço as variáveis `SENDGRID_API_KEY`, `ADMIN_USER_PASSWORD` e `ConnectionStrings__DefaultConnection` com a string do Supabase.

Se o seu ambiente não alcançar o endpoint direto do Supabase, use a string do **Shared Pooler (Supavisor)** em modo session, que o painel do Supabase mostra em `Connect`.

### Acesso Inicial (Seed Data)
Ao iniciar pela primeira vez, o sistema cria automaticamente o usuário administrador com os seguintes dados:
- **E-mail:** `felipe.siqueira@timeware.com.br`
- **Senha:** `Admin@123`
- **Perfil:** `Admin`

### Documentação Interativa (Swagger)
Em ambiente de desenvolvimento, a documentação OpenAPI/Swagger fica disponível na raiz do servidor:
- HTTP: `http://localhost:5273`

## Controle de Acesso (Roles)
- **Admin:** Acesso total à aplicação, incluindo convite e exclusão de usuários.
- **Editor:** Permissão para cadastrar, editar, listar e excluir projetos, além de visualizar os registros de auditoria.
- **Visualizador:** Permissão apenas para consulta da lista e detalhes dos projetos.

---

## Documentação dos Endpoints

### Verificação de Saúde (Health Check)

#### GET /health
- **Descrição:** Verifica o status de operação da API.
- **Autenticação:** Não requerida.
- **Resposta de Sucesso:** `200 OK` ("OK")

---

### Autenticação (`/api/Auth`)

#### POST /api/Auth/login
- **Descrição:** Autentica um usuário existente no sistema.
- **Autenticação:** Não requerida.
- **Corpo da Requisição (`application/json`):**
```json
{
  "email": "usuario@empresa.com",
  "password": "senhaDoUsuario"
}
```
- **Respostas:**
  - `200 OK`: Login realizado com sucesso. Retorna identificador do usuário, e-mail e papéis associados.
  - `400 Bad Request`: Requisição malformada.
  - `401 Unauthorized`: Credenciais inválidas.

#### POST /api/Auth/logout
- **Descrição:** Finaliza a sessão do usuário.
- **Autenticação:** Não requerida.
- **Resposta de Sucesso:** `200 OK`

#### POST /api/Auth/change-password
- **Descrição:** Permite que o usuário autenticado altere sua própria senha.
- **Autenticação:** Requerida (`Admin`, `Editor`, `Visualizador`).
- **Corpo da Requisição (`application/json`):**
```json
{
  "currentPassword": "senhaAtual123",
  "newPassword": "novaSenha123"
}
```
- **Respostas:**
  - `200 OK`: Senha alterada com sucesso.
  - `400 Bad Request`: Senha atual incorreta ou nova senha fora dos padrões do sistema.
  - `401 Unauthorized`: Usuário não autenticado.

---

### Projetos (`/api/Projetos`)

#### GET /api/Projetos
- **Descrição:** Lista todos os projetos cadastrados no sistema.
- **Autenticação:** Requerida (`Admin`, `Editor`, `Visualizador`).
- **Resposta de Sucesso:** `200 OK` (Lista de projetos).

#### GET /api/Projetos/{id}
- **Descrição:** Obtém as informações detalhadas de um projeto específico pelo seu ID.
- **Autenticação:** Requerida (`Admin`, `Editor`, `Visualizador`).
- **Parâmetros de Rota:** `id` (inteiro, obrigatório).
- **Respostas:**
  - `200 OK`: Dados do projeto.
  - `404 Not Found`: Projeto não encontrado.

#### POST /api/Projetos
- **Descrição:** Cadastra um novo projeto.
- **Autenticação:** Requerida (`Admin`, `Editor`).
- **Corpo da Requisição (`application/json`):**
```json
{
  "cliente": "Nome do Cliente",
  "objeto": "Descrição do Objeto",
  "codigo": "PRJ-2026-01",
  "linkProjeto": "https://exemplo.com/projeto",
  "valor": 25000.00,
  "prazo": "2026-12-31T13:59:59",
  "potencial": "10 Anos",
  "aderente": true,
  "cidade": "São Paulo",
  "uf": "SP",
  "fonte": "Licitação",
  "ganhamos": true,
  "prazoDocumentacao": "2026-10-15T05:00:00",
  "prazoContestacao": "2026-10-20T09:00:00",
  "prazoResposta": "2026-10-25T00:10:00",
  "dataAssinatura": "2026-11-01T00:11:00",
  "observacoes": "Observações pertinentes ao projeto"
}
```
- **Respostas:**
  - `201 Created`: Projeto criado com sucesso.
  - `401 Unauthorized`: Não autenticado.
  - `403 Forbidden`: Perfil sem permissão de escrita.

#### PUT /api/Projetos/{id}
- **Descrição:** Atualiza os dados de um projeto existente.
- **Autenticação:** Requerida (`Admin`, `Editor`).
- **Parâmetros de Rota:** `id` (inteiro, obrigatório).
- **Corpo da Requisição (`application/json`):** Estrutura idêntica à criação de projeto (`POST /api/Projetos`).
- **Respostas:**
  - `200 OK`: Projeto atualizado com sucesso.
  - `404 Not Found`: Projeto não encontrado.

#### DELETE /api/Projetos/{id}
- **Descrição:** Exclui um projeto do sistema.
- **Autenticação:** Requerida (`Admin`, `Editor`).
- **Parâmetros de Rota:** `id` (inteiro, obrigatório).
- **Respostas:**
  - `200 OK`: Projeto excluído com sucesso.
  - `404 Not Found`: Projeto não encontrado.

---

### Gerenciamento de Usuários (`/api/Users`)

#### GET /api/Users
- **Descrição:** Retorna a lista de usuários cadastrados e seus respectivos papéis.
- **Autenticação:** Requerida (`Admin`).
- **Resposta de Sucesso:** `200 OK`

#### POST /api/Users/invite
- **Descrição:** Convida um novo usuário. O sistema gera uma senha temporária e dispara um e-mail contendo as credenciais de acesso.
- **Autenticação:** Requerida (`Admin`).
- **Corpo da Requisição (`application/json`):**
```json
{
  "email": "novo.usuario@empresa.com",
  "role": "Editor"
}
```
- **Valores permitidos para `role`:** `Admin`, `Editor`, `Visualizador`.
- **Respostas:**
  - `201 Created`: Usuário criado e e-mail enviado com sucesso.
  - `400 Bad Request`: E-mail já existente no sistema ou papel inválido.

#### DELETE /api/Users/{id}
- **Descrição:** Remove um usuário do sistema. Não é permitido que o próprio administrador exclua sua conta logada.
- **Autenticação:** Requerida (`Admin`).
- **Parâmetros de Rota:** `id` (GUID, obrigatório).
- **Respostas:**
  - `200 OK`: Usuário removido com sucesso.
  - `400 Bad Request`: Tentativa de autoexclusão ou erro na operação.
  - `404 Not Found`: Usuário não encontrado.

---

### Logs de Auditoria (`/api/Audit`)

#### GET /api/Audit
- **Descrição:** Retorna a lista contendo todo o histórico de auditoria de operações realizadas nos projetos (criação, edição e exclusão).
- **Autenticação:** Requerida (`Admin`, `Editor`).
- **Resposta de Sucesso:** `200 OK`
