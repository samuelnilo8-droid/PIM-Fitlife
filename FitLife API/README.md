# FitLife Academia (GymHub): Sistema Inteligente para Academias

Projeto Integrado Multidisciplinar IV (PIM IV) do curso de **Análise e Desenvolvimento de Sistemas** da **Universidade Paulista (UNIP), Vila Guilherme**, São Paulo, 2026.

Protótipo de solução tecnológica para a FitLife Academia, em continuidade ao PIM III: cadastro de alunos, planos, matrículas, pagamentos, controle de frequência (check-in) e relatórios gerenciais.

**Orientador:** Salatiel

## Integrantes e frentes de trabalho

| Integrante | RA | Responsabilidade |
|---|---|---|
| Matheus Miranda Salvioni | R850749 | Gerenciamento do grupo e distribuição das atividades |
| Samuel Nilo Correa | R800474 | API em C# com ASP.NET Core |
| Thiago Diamante Pellegrini Rufino | R800636 | Modelagem e implementação do banco de dados SQL Server |
| Juan Alonso Alvarez Aguiar | R8308C2 | Aplicação web (HTML, CSS e JavaScript) |
| Vinicius Rodrigues Ferreira Macena | R853730 | Acesso móvel pela interface web responsiva |

## Sobre o projeto

O GymHub é composto por:

- **API REST** em C# (ASP.NET Core, .NET 10) com Entity Framework Core, organizada em camadas (Controllers, Services, Domain, Dtos e Data);
- **Banco de dados** SQL Server (`GymHub`), com tabelas, índices, views e uma procedure de check-in;
- **Interface web responsiva** (HTML, CSS e JavaScript), servida pela própria API e utilizável também no navegador do celular;
- **Área do aluno** (rotas `/api/me`), com resumo do plano, pagamentos e frequência, e check-in do próprio aluno.

### Funcionalidades

- Login com **JWT** e senhas protegidas com **BCrypt**
- Três perfis de acesso: **Admin**, **Recepção** e **Aluno**
- Cadastro de alunos (exclusão lógica, para preservar o histórico financeiro)
- Planos e matrículas (a matrícula gera a primeira cobrança pendente)
- Pagamentos: registrar, pagar e cancelar
- Check-in de frequência respeitando a regra **RN01**
- Relatórios: dashboard, inadimplentes, receita mensal, alunos por plano e frequência por dia da semana
- Documentação interativa com **Swagger**

## Estrutura do repositório

```
PIM-Fitlife/
├── Database/
│   └── GymHub.sql            # script de criação do banco + dados de teste
├── FitLife API/              # projeto ASP.NET Core
│   ├── Controllers/          # rotas da API
│   ├── Services/             # regras de negócio
│   ├── Domain/               # entidades (Aluno, Plano, Matrícula...)
│   ├── Dtos/                 # objetos de entrada e saída
│   ├── Data/                 # contexto do Entity Framework
│   ├── wwwroot/              # interface web
│   ├── CONTRATO_API.md       # lista completa das rotas
│   └── CONTRATO_AREA_ALUNO.md
└── README.md
```

> Ajuste esta árvore se os arquivos estiverem em pastas diferentes.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server **Express** (instância `localhost\SQLEXPRESS`) e o SQL Server Management Studio (SSMS)
- Visual Studio 2022 ou superior (opcional; também funciona pelo terminal)

## Como executar

### 1. Criar o banco de dados

1. Abra o SSMS e conecte em `localhost\SQLEXPRESS`.
2. Abra o arquivo `Database/GymHub.sql` e execute (F5).

> **Atenção:** o script começa apagando o banco `GymHub` caso ele já exista, e depois recria tudo com dados fictícios de teste.

### 2. Rodar a API

Pelo terminal, dentro da pasta `FitLife API`:

```
dotnet run --launch-profile http
```

Ou abra o projeto no Visual Studio e pressione F5.

Se a sua instância do SQL Server tiver outro nome, ajuste a string de conexão em `FitLife API/appsettings.json` (chave `ConnectionStrings:GymHub`).

### 3. Acessar

| O quê | Endereço |
|---|---|
| Sistema (web) | http://localhost:5220/ |
| Swagger (documentação da API) | http://localhost:5220/swagger/index.html |

### Login de teste

| Perfil | E-mail | Senha |
|---|---|---|
| Admin | `admin@fitlife.teste` | `Fitlife@123` |
| Recepção | `recepcao@fitlife.teste` | `Fitlife@123` |

Na primeira execução em modo Development, a API troca automaticamente o marcador `HASH_TEMPORARIO` do script SQL por um hash BCrypt real da senha acima. Todos os dados do projeto são fictícios.

### Testando as rotas protegidas no Swagger

1. Use `POST /api/auth/login` com o e-mail e a senha de teste.
2. Copie o `token` da resposta.
3. Clique em **Authorize** (cadeado) no topo do Swagger e cole somente o token.

## Requisitos funcionais

| ID | Requisito | Perfil |
|---|---|---|
| RF01 | Autenticar usuário por e-mail e senha e emitir token de acesso | Todos |
| RF02 | Cadastrar, editar, consultar e inativar alunos | Admin/Recepção |
| RF03 | Cadastrar e gerenciar planos | Admin |
| RF04 | Matricular aluno em um plano, gerando a primeira cobrança | Admin/Recepção |
| RF05 | Cancelar matrícula e suas cobranças pendentes | Admin/Recepção |
| RF06 | Gerar cobranças, registrar e cancelar pagamentos | Admin/Recepção |
| RF07 | Listar alunos inadimplentes com dias em atraso | Admin |
| RF08 | Registrar frequência (check-in) | Admin/Recepção |
| RF09 | Exibir painel com indicadores e relatórios gerenciais | Admin/Recepção |

## Regras de negócio

- **RN01:** o check-in só é permitido para aluno ativo com matrícula ativa.
- **RN02:** mensalidade vencida e não paga torna o aluno inadimplente.
- **RN03:** CPF e e-mail são únicos por aluno.
- **RN04:** a exclusão de aluno é lógica (o registro é inativado, não apagado), preservando o histórico financeiro.
- **RN05:** o aluno só pode ter uma matrícula ativa por vez.
- **RN06:** somente cobranças pendentes podem ser pagas ou canceladas.
- **RN07:** um plano com matrículas associadas não pode ser excluído.

## Banco de dados

Tabelas: `Usuarios`, `Alunos`, `Planos`, `Matriculas`, `Pagamentos`, `Frequencias` e `LogsAuditoria`.

Views de apoio aos relatórios: `vw_Inadimplentes`, `vw_ReceitaMensal`, `vw_FrequenciaPorDiaSemana` e `vw_AlunosPorPlano`.

Procedure: `sp_RegistrarCheckin` (aplica a regra RN01 direto no banco).

## Documentação das rotas

A lista completa de rotas, corpos de requisição e códigos de erro está em [`FitLife API/CONTRATO_API.md`](FitLife%20API/CONTRATO_API.md). As rotas da área do aluno estão em [`FitLife API/CONTRATO_AREA_ALUNO.md`](FitLife%20API/CONTRATO_AREA_ALUNO.md).

## Limitações desta versão

- A validação funcional foi feita manualmente pelo Swagger; não há testes automatizados.
- Não há implantação em nuvem nem pipeline de entrega contínua (CI/CD).
- A tabela `LogsAuditoria` existe no banco, mas ainda não é preenchida pela API.
- A geração mensal automática de cobranças não está contemplada.
- Não há aplicativo móvel nativo: o acesso pelo celular é feito pela interface web responsiva.
- Não há laudo formal de acessibilidade (WCAG).

## Evoluções futuras

Testes automatizados, auditoria, publicação em nuvem com entrega automatizada, ampliação da área do aluno, integração com pagamentos online e notificações.

## Observação sobre a chave JWT

A chave de assinatura do JWT usada em desenvolvimento está em `FitLife API/appsettings.Development.json`, que é carregado automaticamente ao rodar em modo Development. Ela serve apenas para este trabalho acadêmico. Em produção, a chave deve ser informada por variável de ambiente (`Jwt__Key`).

## Documentação completa

A documentação acadêmica do projeto (PIM IV) acompanha a entrega do trabalho.
