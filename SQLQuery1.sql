

USE master;
GO
IF DB_ID('GymHub') IS NOT NULL
BEGIN
    ALTER DATABASE GymHub SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GymHub;
END
GO
CREATE DATABASE GymHub;
GO
USE GymHub;
GO

/* ---------------------------------------------------------------------
   1. TABELAS
   --------------------------------------------------------------------- */
CREATE TABLE Usuarios (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Email       NVARCHAR(150) NOT NULL,
    SenhaHash   NVARCHAR(255) NOT NULL,
    Perfil      NVARCHAR(20)  NOT NULL,
    Ativo       BIT           NOT NULL CONSTRAINT DF_Usuarios_Ativo DEFAULT 1,
    CONSTRAINT UQ_Usuarios_Email  UNIQUE (Email),
    CONSTRAINT CK_Usuarios_Perfil CHECK (Perfil IN ('Admin','Recepcao','Aluno'))
);

CREATE TABLE Alunos (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId      INT           NULL,
    Nome           NVARCHAR(150) NOT NULL,
    Cpf            CHAR(11)      NOT NULL,
    Email          NVARCHAR(150) NOT NULL,
    Telefone       NVARCHAR(20)  NULL,
    DataNascimento DATE          NOT NULL,
    Ativo          BIT           NOT NULL CONSTRAINT DF_Alunos_Ativo DEFAULT 1,
    CriadoEm       DATETIME2     NOT NULL CONSTRAINT DF_Alunos_CriadoEm DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Alunos_Cpf   UNIQUE (Cpf),
    CONSTRAINT UQ_Alunos_Email UNIQUE (Email),
    CONSTRAINT FK_Alunos_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);

CREATE TABLE Planos (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Nome         NVARCHAR(80)  NOT NULL,
    Valor        DECIMAL(10,2) NOT NULL,
    DuracaoMeses INT           NOT NULL,
    CONSTRAINT UQ_Planos_Nome  UNIQUE (Nome),
    CONSTRAINT CK_Planos_Valor CHECK (Valor >= 0),
    CONSTRAINT CK_Planos_Dur   CHECK (DuracaoMeses > 0)
);

CREATE TABLE Matriculas (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    AlunoId    INT          NOT NULL,
    PlanoId    INT          NOT NULL,
    DataInicio DATE         NOT NULL,
    DataFim    DATE         NULL,
    Status     NVARCHAR(20) NOT NULL CONSTRAINT DF_Matriculas_Status DEFAULT 'Ativa',
    CONSTRAINT FK_Matriculas_Alunos FOREIGN KEY (AlunoId) REFERENCES Alunos(Id),
    CONSTRAINT FK_Matriculas_Planos FOREIGN KEY (PlanoId) REFERENCES Planos(Id),
    CONSTRAINT CK_Matriculas_Status CHECK (Status IN ('Ativa','Cancelada','Encerrada'))
);

CREATE TABLE Pagamentos (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    MatriculaId INT           NOT NULL,
    Valor       DECIMAL(10,2) NOT NULL,
    Vencimento  DATE          NOT NULL,
    PagoEm      DATE          NULL,
    Status      NVARCHAR(20)  NOT NULL CONSTRAINT DF_Pagamentos_Status DEFAULT 'Pendente',
    CONSTRAINT FK_Pagamentos_Matriculas FOREIGN KEY (MatriculaId) REFERENCES Matriculas(Id),
    CONSTRAINT CK_Pagamentos_Status CHECK (Status IN ('Pendente','Pago','Cancelado')),
    CONSTRAINT CK_Pagamentos_Valor  CHECK (Valor >= 0)
);

CREATE TABLE Frequencias (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    AlunoId  INT       NOT NULL,
    DataHora DATETIME2 NOT NULL CONSTRAINT DF_Frequencias_DataHora DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Frequencias_Alunos FOREIGN KEY (AlunoId) REFERENCES Alunos(Id)
);

CREATE TABLE LogsAuditoria (
    Id        BIGINT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT           NULL,
    Acao      NVARCHAR(200) NOT NULL,
    DataHora  DATETIME2     NOT NULL CONSTRAINT DF_Logs_DataHora DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Logs_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);
GO

/* ---------------------------------------------------------------------
   2. INDICES (otimizacao das consultas mais frequentes)
   --------------------------------------------------------------------- */
CREATE INDEX IX_Pagamentos_Status_Venc ON Pagamentos (Status, Vencimento) INCLUDE (MatriculaId, Valor);
CREATE INDEX IX_Pagamentos_Matricula   ON Pagamentos (MatriculaId);
CREATE INDEX IX_Frequencias_Aluno_Data ON Frequencias (AlunoId, DataHora);
CREATE INDEX IX_Matriculas_Aluno       ON Matriculas (AlunoId, Status);
CREATE INDEX IX_Alunos_Nome            ON Alunos (Nome);
GO

/* ---------------------------------------------------------------------
   3. VIEWS (apoiam relatorios e a analise de dados)
   --------------------------------------------------------------------- */
CREATE OR ALTER VIEW vw_Inadimplentes AS
SELECT a.Id AS AlunoId, a.Nome, a.Email, a.Telefone,
       p.Id AS PagamentoId, p.Vencimento, p.Valor,
       DATEDIFF(DAY, p.Vencimento, CAST(GETDATE() AS DATE)) AS DiasEmAtraso
FROM Pagamentos p
JOIN Matriculas m ON m.Id = p.MatriculaId
JOIN Alunos a     ON a.Id = m.AlunoId
WHERE p.Status = 'Pendente'
  AND p.Vencimento < CAST(GETDATE() AS DATE);
GO

CREATE OR ALTER VIEW vw_ReceitaMensal AS
SELECT YEAR(PagoEm) AS Ano, MONTH(PagoEm) AS Mes,
       COUNT(*) AS QtdPagamentos, SUM(Valor) AS ReceitaRecebida
FROM Pagamentos
WHERE Status = 'Pago'
GROUP BY YEAR(PagoEm), MONTH(PagoEm);
GO

CREATE OR ALTER VIEW vw_FrequenciaPorDiaSemana AS
SELECT DATEPART(WEEKDAY, DataHora) AS DiaSemana,
       DATENAME(WEEKDAY, DataHora) AS NomeDia,
       COUNT(*) AS TotalCheckins
FROM Frequencias
GROUP BY DATEPART(WEEKDAY, DataHora), DATENAME(WEEKDAY, DataHora);
GO

CREATE OR ALTER VIEW vw_AlunosPorPlano AS
SELECT pl.Nome AS Plano, COUNT(*) AS AlunosAtivos
FROM Matriculas m
JOIN Planos pl ON pl.Id = m.PlanoId
WHERE m.Status = 'Ativa'
GROUP BY pl.Nome;
GO

/* ---------------------------------------------------------------------
   4. PROCEDURE: check-in respeitando a regra RN01
      (aluno so registra frequencia com aluno ativo e matricula ativa)
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_RegistrarCheckin
    @AlunoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Alunos WHERE Id = @AlunoId AND Ativo = 1)
        THROW 50001, 'Aluno inexistente ou inativo.', 1;

    IF NOT EXISTS (SELECT 1 FROM Matriculas WHERE AlunoId = @AlunoId AND Status = 'Ativa')
        THROW 50002, 'Aluno sem matricula ativa. Check-in nao permitido (RN01).', 1;

    INSERT INTO Frequencias (AlunoId) VALUES (@AlunoId);
    SELECT SCOPE_IDENTITY() AS FrequenciaId;
END
GO

/* ---------------------------------------------------------------------
   5. DADOS FICTICIOS PARA TESTE
   Obs.: o SenhaHash abaixo e apenas um marcador. Na etapa da API, os
   usuarios reais serao criados com hash de verdade (nunca senha em texto).
   --------------------------------------------------------------------- */
INSERT INTO Usuarios (Email, SenhaHash, Perfil) VALUES
('admin@fitlife.teste',    'HASH_TEMPORARIO', 'Admin'),
('recepcao@fitlife.teste', 'HASH_TEMPORARIO', 'Recepcao');

INSERT INTO Planos (Nome, Valor, DuracaoMeses) VALUES
('Mensal',     120.00, 1),
('Trimestral', 99.90,  3),
('Anual',      79.90, 12);

INSERT INTO Alunos (Nome, Cpf, Email, Telefone, DataNascimento, Ativo) VALUES
('Ana Souza',        '11111111101', 'ana.souza@exemplo.teste',      '11900000001', '1995-03-12', 1),
('Bruno Lima',       '11111111102', 'bruno.lima@exemplo.teste',     '11900000002', '1990-07-25', 1),
('Carla Mendes',     '11111111103', 'carla.mendes@exemplo.teste',   '11900000003', '1988-11-02', 1),
('Diego Alves',      '11111111104', 'diego.alves@exemplo.teste',    '11900000004', '2000-01-19', 1),
('Eduarda Nunes',    '11111111105', 'eduarda.nunes@exemplo.teste',  '11900000005', '1999-05-30', 1),
('Felipe Rocha',     '11111111106', 'felipe.rocha@exemplo.teste',   '11900000006', '1985-09-14', 1),
('Gabriela Costa',   '11111111107', 'gabriela.costa@exemplo.teste', '11900000007', '1993-12-08', 1),
('Henrique Dias',    '11111111108', 'henrique.dias@exemplo.teste',  '11900000008', '1997-04-21', 1),
('Isabela Martins',  '11111111109', 'isabela.martins@exemplo.teste','11900000009', '2002-08-17', 1),
('Joao Pereira',     '11111111110', 'joao.pereira@exemplo.teste',   '11900000010', '1982-02-27', 1),
('Karen Ribeiro',    '11111111111', 'karen.ribeiro@exemplo.teste',  '11900000011', '1991-06-06', 1),
('Lucas Barros',     '11111111112', 'lucas.barros@exemplo.teste',   '11900000012', '1996-10-10', 0);

-- Matriculas: os 11 primeiros alunos ativos distribuidos entre os planos; o aluno 12 esta cancelado
INSERT INTO Matriculas (AlunoId, PlanoId, DataInicio, Status)
SELECT Id,
       CASE Id % 3 WHEN 0 THEN 1 WHEN 1 THEN 2 ELSE 3 END,
       DATEADD(MONTH, -4, CAST(GETDATE() AS DATE)),
       CASE WHEN Id = 12 THEN 'Cancelada' ELSE 'Ativa' END
FROM Alunos;

-- Pagamentos dos ultimos 3 meses (vencimento todo dia 10)
--   2 meses atras: pago | 1 mes atras: pago (exceto alunos com Id multiplo de 3) | mes atual: pendente
INSERT INTO Pagamentos (MatriculaId, Valor, Vencimento, PagoEm, Status)
SELECT m.Id,
       pl.Valor,
       v.Venc,
       CASE WHEN v.N = 2 OR (v.N = 1 AND m.AlunoId % 3 <> 0) THEN DATEADD(DAY, -1, v.Venc) END,
       CASE WHEN v.N = 2 OR (v.N = 1 AND m.AlunoId % 3 <> 0) THEN 'Pago' ELSE 'Pendente' END
FROM Matriculas m
JOIN Planos pl ON pl.Id = m.PlanoId
CROSS JOIN (
    SELECT N, DATEADD(DAY, 9, DATEFROMPARTS(YEAR(DATEADD(MONTH, -N, GETDATE())),
                                            MONTH(DATEADD(MONTH, -N, GETDATE())), 1)) AS Venc
    FROM (VALUES (0),(1),(2)) AS x(N)
) v
WHERE m.Status = 'Ativa';

-- Frequencias aleatorias nos ultimos 60 dias para alunos com matricula ativa
INSERT INTO Frequencias (AlunoId, DataHora)
SELECT a.Id,
       DATEADD(MINUTE, ABS(CHECKSUM(NEWID())) % 900 + 360,
               DATEADD(DAY, -(ABS(CHECKSUM(NEWID())) % 60), CAST(CAST(GETDATE() AS DATE) AS DATETIME2)))
FROM Alunos a
CROSS JOIN (SELECT TOP 25 ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n FROM sys.all_objects) t
WHERE a.Ativo = 1;
GO

/* ---------------------------------------------------------------------
   6. CONSULTAS DE TESTE (rode uma por vez e tire PRINT dos resultados)
   --------------------------------------------------------------------- */
-- 6.1 Contagem de registros por tabela
SELECT 'Usuarios' AS Tabela, COUNT(*) AS Total FROM Usuarios UNION ALL
SELECT 'Alunos',     COUNT(*) FROM Alunos      UNION ALL
SELECT 'Planos',     COUNT(*) FROM Planos      UNION ALL
SELECT 'Matriculas', COUNT(*) FROM Matriculas  UNION ALL
SELECT 'Pagamentos', COUNT(*) FROM Pagamentos  UNION ALL
SELECT 'Frequencias',COUNT(*) FROM Frequencias;

-- 6.2 Alunos com plano e situacao da matricula (JOIN entre 3 tabelas)
SELECT a.Nome, pl.Nome AS Plano, pl.Valor, m.Status
FROM Alunos a
JOIN Matriculas m ON m.AlunoId = a.Id
JOIN Planos pl    ON pl.Id = m.PlanoId
ORDER BY a.Nome;

-- 6.3 Inadimplentes
SELECT * FROM vw_Inadimplentes ORDER BY DiasEmAtraso DESC;

-- 6.4 Receita recebida por mes
SELECT * FROM vw_ReceitaMensal ORDER BY Ano, Mes;

-- 6.5 Frequencia por dia da semana
SELECT * FROM vw_FrequenciaPorDiaSemana ORDER BY DiaSemana;

-- 6.6 Alunos ativos por plano
SELECT * FROM vw_AlunosPorPlano;

-- 6.7 Check-in valido (aluno 1 tem matricula ativa)
EXEC sp_RegistrarCheckin @AlunoId = 1;

-- 6.8 Check-in invalido (aluno 12 esta inativo): deve retornar ERRO 50001
-- EXEC sp_RegistrarCheckin @AlunoId = 12;

-- 6.9 Teste de integridade: CPF duplicado deve falhar (descomente para testar)
-- INSERT INTO Alunos (Nome, Cpf, Email, DataNascimento)
-- VALUES ('Teste Duplicado', '11111111101', 'outro@exemplo.teste', '2000-01-01');

-- 6.10 Teste de indice: ative "Incluir plano de execucao real" (Ctrl+M) no SSMS e rode:
SET STATISTICS IO ON;
SELECT Status, Vencimento, Valor FROM Pagamentos WHERE Status = 'Pendente' AND Vencimento < GETDATE();
SET STATISTICS IO OFF;
GO
