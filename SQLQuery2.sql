IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuario')
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    login VARCHAR(50) NOT NULL,
    senha VARCHAR(100) NOT NULL,
    perfil VARCHAR(30),
    cpf VARCHAR(14)
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LivroCaixa')
CREATE TABLE LivroCaixa (
    IdLivroCaixa INT IDENTITY(1,1) PRIMARY KEY,
    valorTransportado DECIMAL(10,2) DEFAULT 0,
    mes INT NOT NULL,
    ano INT NOT NULL,
    stLivroFechado BIT DEFAULT 0
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Lancamento')
CREATE TABLE Lancamento (
    IdLancamento INT IDENTITY(1,1) PRIMARY KEY,
    descricao VARCHAR(200) NOT NULL,
    idLivroCaixa INT NOT NULL FOREIGN KEY REFERENCES LivroCaixa(IdLivroCaixa),
    valor DECIMAL(10,2) NOT NULL,
    tipoLancamento CHAR(1) NOT NULL,
    data DATETIME NOT NULL,
    idUsuarioResponsavel INT NOT NULL FOREIGN KEY REFERENCES Usuario(IdUsuario)
);

IF NOT EXISTS (SELECT * FROM Usuario WHERE login = 'admin')
INSERT INTO Usuario (nome, login, senha, perfil, cpf)
VALUES ('Administrador', 'admin', '123', 'Admin', '000.000.000-00');
