using System;
using System.Data;
using System.Drawing;
using LivroCaixa.Tables;

namespace LivroCaixa
{
    public partial class Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioLogado"] != null)
                {
                    CarregarSistema();
                }
            }
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            Usuario u = new Usuario();
            u.login = txtLogin.Text.Trim();
            u.senha = txtSenha.Text.Trim();

            using (Conexao con = new Conexao(u))
            {
                con.open();
                if (u.autenticar(con))
                {
                    Session["UsuarioLogado"] = u;
                    lblErroLogin.Text = "";
                    CarregarSistema();
                }
                else
                {
                    lblErroLogin.Text = "Login ou senha inválidos!";
                }
            }
        }

        private void CarregarSistema()
        {
            Usuario u = (Usuario)Session["UsuarioLogado"];
            pnlLogin.Visible = false;
            pnlSistema.Visible = true;

            lbUsuarioLogado.Text = "Bem-vindo, " + u.nome + " (" + u.perfil + ")";

            using (Conexao con = new Conexao(u))
            {
                con.open();

                Tables.LivroCaixa livro = new Tables.LivroCaixa();
                livro.abrirOuBuscarMesAtual(con);
                Session["IdLivroAtual"] = livro.IdLivroCaixa;

                lbPeriodo.Text = "Livro Caixa Referência: " + livro.mes.ToString("00") + "/" + livro.ano;

                DataTable dt = Lancamento.listarPorLivro(con, livro.IdLivroCaixa);
                gvLancamentos.DataSource = dt;
                gvLancamentos.DataBind();

                // Calcula saldo
                decimal saldo = livro.valorTransportado;
                foreach (DataRow row in dt.Rows)
                {
                    decimal val = Convert.ToDecimal(row["Valor"]);
                    string tipo = row["Tipo"].ToString();
                    if (tipo.StartsWith("Entrada"))
                        saldo += val;
                    else
                        saldo -= val;
                }

                lbSaldo.Text = saldo.ToString("C2");
                lbSaldo.ForeColor = saldo >= 0 ? Color.DarkGreen : Color.Red;
            }
        }

        protected void btnSalvarLancamento_Click(object sender, EventArgs e)
        {
            decimal valorDigitado;
            if (string.IsNullOrWhiteSpace(txtDescricao.Text) || !decimal.TryParse(txtValor.Text, out valorDigitado) || valorDigitado <= 0)
            {
                lblMsg.ForeColor = Color.Red;
                lblMsg.Text = "Preencha uma descrição e um valor válido!";
                return;
            }

            Usuario u = (Usuario)Session["UsuarioLogado"];
            int idLivro = Convert.ToInt32(Session["IdLivroAtual"]);

            Lancamento lanc = new Lancamento();
            lanc.descricao = txtDescricao.Text.Trim();
            lanc.valor = valorDigitado;
            lanc.tipoLancamento = Convert.ToChar(ddlTipo.SelectedValue);
            lanc.data = DateTime.Now;
            lanc.idLivroCaixa = idLivro;
            lanc.idUsuarioResponsavel = u.IdUsuario;

            using (Conexao con = new Conexao(u))
            {
                con.open();
                lanc.inserir(con);
            }

            txtDescricao.Text = "";
            txtValor.Text = "";
            lblMsg.ForeColor = Color.Green;
            lblMsg.Text = "Lançamento salvo com sucesso!";

            CarregarSistema();
        }

        protected void btnSair_Click(object sender, EventArgs e)
        {
            Session.Clear();
            pnlSistema.Visible = false;
            pnlLogin.Visible = true;
            txtLogin.Text = "";
            txtSenha.Text = "";
        }
    }
}
