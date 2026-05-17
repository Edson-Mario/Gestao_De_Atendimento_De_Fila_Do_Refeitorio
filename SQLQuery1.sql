create database Gestao_AtendimentoDb;


use Gestao_AtendimentoDb;

drop table Usuario;

CREATE TABLE usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Senha VARCHAR(255) NOT NULL,
    TipoUsuario VARCHAR(20) NOT NULL,
    DataCadastro DATETIME DEFAULT GETDATE(),

    CONSTRAINT CK_usuarios_tipo_usuario
        CHECK (TipoUsuario IN ('ADMIN', 'ATENDENTE', 'USUARIO'))
);


CREATE TABLE senha (
    Id INT IDENTITY(1,1) PRIMARY KEY,

    NumeroSenha NVARCHAR(50) NOT NULL,

    TipoSenha NVARCHAR(20) NOT NULL 
        DEFAULT 'NORMAL',

    Status NVARCHAR(20) NOT NULL 
        DEFAULT 'AGUARDANDO',

    HorarioEmissao DATETIME2 NOT NULL 
        DEFAULT GETDATE(),

    HorarioChamada DATETIME2 NULL,

    HorarioFinalizacao DATETIME2 NULL
);


CREATE TABLE atendimento (
    Id INT IDENTITY(1,1) PRIMARY KEY,

    SenhaId INT NOT NULL,
    
    AtendenteId INT NOT NULL,

    Guiche NVARCHAR(100) NOT NULL,

    TempoAtendimento INT NOT NULL,

    DataAtendimento DATETIME2 NOT NULL 
        DEFAULT GETDATE(),

    CONSTRAINT FK_Atendimento_Senha
        FOREIGN KEY (SenhaId)
        REFERENCES senha(Id),

    CONSTRAINT FK_Atendimento_User
        FOREIGN KEY (AtendenteId)
        REFERENCES [usuario](Id)
);




INSERT INTO senha
(
    NumeroSenha,
    TipoSenha,
    Status,
    HorarioEmissao,
    HorarioChamada,
    HorarioFinalizacao
)
VALUES
('N001', 'NORMAL', 'FINALIZADO', GETDATE(), DATEADD(MINUTE, 2, GETDATE()), DATEADD(MINUTE, 10, GETDATE())),
('N002', 'PRIORITARIA', 'EM_ATENDIMENTO', GETDATE(), DATEADD(MINUTE, 5, GETDATE()), NULL),
('N003', 'NORMAL', 'AGUARDANDO', GETDATE(), NULL, NULL),
('N004', 'PRIORITARIA', 'FINALIZADO', GETDATE(), DATEADD(MINUTE, 3, GETDATE()), DATEADD(MINUTE, 15, GETDATE())),
('N005', 'NORMAL', 'AGUARDANDO', GETDATE(), NULL, NULL),
('N006', 'PRIORITARIA', 'FINALIZADO', GETDATE(), DATEADD(MINUTE, 1, GETDATE()), DATEADD(MINUTE, 8, GETDATE())),
('N007', 'NORMAL', 'EM_ATENDIMENTO', GETDATE(), DATEADD(MINUTE, 4, GETDATE()), NULL),
('N008', 'PRIORITARIA', 'AGUARDANDO', GETDATE(), NULL, NULL),
('N009', 'NORMAL', 'FINALIZADO', GETDATE(), DATEADD(MINUTE, 6, GETDATE()), DATEADD(MINUTE, 20, GETDATE())),
('N010', 'PRIORITARIA', 'FINALIZADO', GETDATE(), DATEADD(MINUTE, 2, GETDATE()), DATEADD(MINUTE, 12, GETDATE()));



INSERT INTO Atendimento
(
    SenhaId,
    AtendenteId,
    Guiche,
    TempoAtendimento,
    DataAtendimento
)
VALUES
(1, 1, 'Guiche 01', 10, GETDATE()),
(2, 2, 'Guiche 02', 15, GETDATE()),
(3, 3, 'Guiche 03', 8, GETDATE()),
(4, 4, 'Guiche 01', 12, GETDATE()),
(5, 5, 'Guiche 02', 7, GETDATE()),
(6, 6, 'Guiche 03', 20, GETDATE()),
(7, 7, 'Guiche 01', 11, GETDATE()),
(8, 8, 'Guiche 02', 9, GETDATE()),
(9, 9, 'Guiche 03', 14, GETDATE()),
(10, 10, 'Guiche 01', 6, GETDATE());


select * from senha;
select * from atendimento;
select * from usuario;




select * from usuario;

INSERT INTO usuario (Nome, Email, Senha, TipoUsuario)
VALUES
('João Silva', 'joao@email.com', '123', 'ADMIN'),
('Maria Souza', 'maria@email.com', '123', 'ATENDENTE'),
('Carlos Lima', 'carlos@email.com', '123', 'USUARIO'),
('Ana Pereira', 'ana@email.com', '123', 'ATENDENTE'),
('Pedro Alves', 'pedro@email.com', '123', 'USUARIO'),
('Juliana Costa', 'juliana@email.com', '123', 'ATENDENTE'),
('Rafael Gomes', 'rafael@email.com', '123', 'USUARIO'),
('Fernanda Rocha', 'fernanda@email.com', '123', 'USUARIO'),
('Bruno Martins', 'bruno@email.com', '123', 'ATENDENTE'),
('Patrícia Araujo', 'patricia@email.com', '123', 'USUARIO');