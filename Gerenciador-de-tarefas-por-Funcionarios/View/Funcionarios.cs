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
	public partial class Funcionarios : Form
	{
		public Funcionarios()
		{
			InitializeComponent();
		}

		private void btnCadastrar_Click(object sender, EventArgs e)
		{
			string nome = txtNomeFuncionario.Text.Trim();
			string cargo = comboCargo.Text.Trim();
			string telefone = txtTelefone.Text.Trim();
			string status = comboStatus.Text.Trim();

			if (nome == "" || cargo == "" || telefone == "" || status == "")
			{
				MessageBox.Show("Preencha todos os campos!");
				return;
			}

			dgvFuncionarios.Rows.Add(nome, cargo, telefone, status);

			txtNomeFuncionario.Clear();
			comboCargo.SelectedIndex = -1;
			txtTelefone.Clear();
			comboStatus.SelectedIndex = -1;
		}

		private void dgvFuncionarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				txtNomeFuncionario.Text = dgvFuncionarios.Rows[e.RowIndex].Cells[0].Value.ToString();
				comboCargo.Text = dgvFuncionarios.Rows[e.RowIndex].Cells[1].Value.ToString();
				txtTelefone.Text = dgvFuncionarios.Rows[e.RowIndex].Cells[2].Value.ToString();
				comboStatus.Text = dgvFuncionarios.Rows[e.RowIndex].Cells[3].Value.ToString();
			}
		}

		private void txtNomeFuncionario_TextChanged(object sender, EventArgs e)
		{
			// Antes chamava CadastrarFuncionario(); (método que não existe)
			// Agora está limpo para evitar erro
		}

		private void btnExcluir_Click(object sender, EventArgs e)
		{
			if (dgvFuncionarios.SelectedRows.Count > 0)
			{
				dgvFuncionarios.Rows.RemoveAt(dgvFuncionarios.SelectedRows[0].Index);
			}
			else
			{
				MessageBox.Show("Selecione um funcionário para excluir.");
			}
		}
	}
}
