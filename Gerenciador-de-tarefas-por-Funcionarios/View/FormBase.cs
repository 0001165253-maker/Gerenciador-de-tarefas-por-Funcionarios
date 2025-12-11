using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gerenciador_de_tarefas_por_Funcionarios.View
{
    public partial class FormBase : Form
    {
        public FormBase()
        {
            InitializeComponent();
        }

        private void FormBase_Load(object sender, EventArgs e)
        {

        }

		private void AbrirFormNoPainel(Form form)
		{
			panelConteudo.Controls.Clear();       // Limpa o painel
			form.TopLevel = false;                // Form não é top-level
			form.FormBorderStyle = FormBorderStyle.None; // Remove borda
			form.Dock = DockStyle.Fill;           // Preenche o painel
			panelConteudo.Controls.Add(form);
			form.Show();                          // Mostra o form
		}

        private void btnTarefas_Click(object sender, EventArgs e)
        {
			Form1 tarefas = new Form1();
			AbrirFormNoPainel(tarefas);
		}

        private void btnFuncionarios_Click(object sender, EventArgs e)
        {
			Funcionarios funcionarios = new Funcionarios();
			AbrirFormNoPainel(funcionarios);
		}

        private void btnSair_Click(object sender, EventArgs e)
        {
			Application.Exit();
		}
    }
}
