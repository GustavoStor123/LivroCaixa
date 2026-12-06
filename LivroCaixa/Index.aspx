<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="LivroCaixa.Index" %>

<!DOCTYPE html>
<html xmlns="http://w3.org">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Sistema Livro Caixa</title>
    <style>
        body { font-family: Arial, sans-serif; background-color: #f4f6f9; margin: 0; padding: 20px; }
        .container { max-width: 800px; margin: 0 auto; background: #fff; padding: 25px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.1); }
        h2, h3 { color: #2c3e50; margin-top: 0; }
        .campo { margin-bottom: 12px; }
        .campo label { display: block; font-weight: bold; margin-bottom: 4px; }
        input[type=text], input[type=password], select { width: 100%; padding: 8px; box-sizing: border-box; border: 1px solid #ccc; border-radius: 4px; }
        .btn { padding: 10px 18px; border: none; border-radius: 4px; cursor: pointer; font-weight: bold; color: #fff; }
        .btn-azul { background-color: #007bff; }
        .btn-verde { background-color: #28a745; }
        .btn-vermelho { background-color: #dc3545; float: right; }
        .topo { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #eee; padding-bottom: 10px; margin-bottom: 20px; }
        .saldo-box { background: #e9ecef; padding: 15px; border-radius: 6px; margin-bottom: 20px; font-size: 18px; }
        .grid { width: 100%; border-collapse: collapse; margin-top: 15px; }
        .grid th, .grid td { border: 1px solid #ddd; padding: 10px; text-align: left; }
        .grid th { background-color: #2c3e50; color: white; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <!-- TELA DE LOGIN -->
            <asp:Panel ID="pnlLogin" runat="server">
                <h2>Acesso ao Livro Caixa</h2>
                <div class="campo">
                    <label>Login:</label>
                    <asp:TextBox ID="txtLogin" runat="server" placeholder="Digite admin"></asp:TextBox>
                </div>
                <div class="campo">
                    <label>Senha:</label>
                    <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" placeholder="Digite 123"></asp:TextBox>
                </div>
                <asp:Button ID="btnEntrar" runat="server" Text="Entrar" CssClass="btn btn-azul" OnClick="btnEntrar_Click" />
                <br /><br />
                <asp:Label ID="lblErroLogin" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
            </asp:Panel>

            <!-- TELA PRINCIPAL DO LIVRO CAIXA -->
            <asp:Panel ID="pnlSistema" runat="server" Visible="false">
                <div class="topo">
                    <div>
                        <asp:Label ID="lbUsuarioLogado" runat="server" Font-Bold="true" Font-Size="16px"></asp:Label><br />
                        <asp:Label ID="lbPeriodo" runat="server" ForeColor="Gray"></asp:Label>
                    </div>
                    <asp:Button ID="btnSair" runat="server" Text="Sair" CssClass="btn btn-vermelho" OnClick="btnSair_Click" />
                </div>

                <div class="saldo-box">
                    <strong>Saldo Atual do Caixa: </strong>
                    <asp:Label ID="lbSaldo" runat="server" Font-Bold="true" Text="R$ 0,00"></asp:Label>
                </div>

                <h3>Novo Lançamento</h3>
                <div class="campo">
                    <label>Descrição:</label>
                    <asp:TextBox ID="txtDescricao" runat="server" placeholder="Ex: Venda de mercadoria / Conta de luz"></asp:TextBox>
                </div>
                <div class="campo">
                    <label>Valor (R$):</label>
                    <asp:TextBox ID="txtValor" runat="server" placeholder="Ex: 150,00"></asp:TextBox>
                </div>
                <div class="campo">
                    <label>Tipo de Lançamento:</label>
                    <asp:DropDownList ID="ddlTipo" runat="server">
                        <asp:ListItem Value="C" Text="Entrada (Crédito)"></asp:ListItem>
                        <asp:ListItem Value="D" Text="Saída (Débito)"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnSalvarLancamento" runat="server" Text="Registrar Lançamento" CssClass="btn btn-verde" OnClick="btnSalvarLancamento_Click" />
                <asp:Label ID="lblMsg" runat="server" ForeColor="Green" Font-Bold="true" style="margin-left:10px;"></asp:Label>

                <hr style="margin: 25px 0;" />

                <h3>Lançamentos do Mês</h3>
                <asp:GridView ID="gvLancamentos" runat="server" CssClass="grid" AutoGenerateColumns="true" EmptyDataText="Nenhum lançamento registrado neste mês."></asp:GridView>
            </asp:Panel>

        </div>
    </form>
</body>
</html>
