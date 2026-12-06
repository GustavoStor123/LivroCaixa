# 💰 Sistema Livro Caixa

Sistema web para controle financeiro mensal (entradas, saídas e saldo em tempo real), desenvolvido em **ASP.NET Web Forms (C#)** com banco de dados **SQL Server (LocalDB)**.

## 🚀 Funcionalidades
- **Autenticação de Usuários:** Login validado diretamente no banco de dados.
- **Gestão Mensal Automática:** Identifica ou cria o livro caixa referente ao mês e ano atuais.
- **Lançamentos Financeiros:** Registro de receitas (Crédito) e despesas (Débito) vinculados ao usuário responsável.
- **Cálculo de Saldo em Tempo Real:** Atualização imediata do saldo e listagem cronológica das movimentações.

## 🛠️ Tecnologias Utilizadas
- **Back-end:** C# / .NET Framework (ASP.NET Web Forms)
- **Front-end:** HTML5, CSS3 e Web Controls (`<asp:...>`)
- **Banco de Dados:** SQL Server (`LocalDB` / ADO.NET)

## 🗂️ Estrutura do Projeto
- `Conexao.cs`: Gerenciamento da conexão com o SQL Server (`IDisposable`).
- `Tables/`: Classes de domínio e persistência (`Usuario.cs`, `LivroCaixa.cs`, `Lancamento.cs`).
- `Index.aspx` / `Index.aspx.cs`: Interface do usuário e lógica de controle da aplicação.
- `App_Data/LivroCaixa.mdf`: Banco de dados local do sistema.
