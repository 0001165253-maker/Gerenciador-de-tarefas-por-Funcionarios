using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gerenciador_de_tarefas_por_Funcionarios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
		{ // CORES
			dataGridView1.BackgroundColor = Color.DimGray;
			dataGridView1.GridColor = Color.Black;

			dataGridView1.DefaultCellStyle.BackColor = Color.Gray;
			dataGridView1.DefaultCellStyle.ForeColor = Color.White;
			dataGridView1.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
			dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

			dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
			dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

			dataGridView1.RowHeadersDefaultCellStyle.BackColor = Color.Black;
			dataGridView1.RowHeadersDefaultCellStyle.ForeColor = Color.White;

			// TORNAR AS CORES ATIVAS
			dataGridView1.EnableHeadersVisualStyles = false;

			// CONFIGURAR COLUNAS
			dataGridView1.Columns.Add("colTarefa", "Tarefa");
			dataGridView1.Columns.Add("colData", "Data");
			dataGridView1.Columns.Add("colStatus", "Status");

			// COMBOBOX STATUS
			comboStatus.Items.Add("Pendente");
			comboStatus.Items.Add("Em andamento");
			comboStatus.Items.Add("Concluída");
		}

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
			if (txtTarefa.Text == "" || comboStatus.SelectedIndex == -1)
			{
				MessageBox.Show("Preencha todos os campos!", "Atenção");
				return;
			}

			string tarefa = txtTarefa.Text;
			string data = dtpData.Value.ToShortDateString();
			string status = comboStatus.SelectedItem.ToString();

			dataGridView1.Rows.Add(tarefa, data, status);

			txtTarefa.Clear();
			comboStatus.SelectedIndex = -1;
		}

        private void txtTarefa_TextChanged(object sender, EventArgs e)
        {
			// Se o usuário apertou ENTER, o TextBox recebe \r ou \n
			if (txtTarefa.Text.Contains("\r") || txtTarefa.Text.Contains("\n"))
			{
				// Remove o ENTER do texto
				txtTarefa.Text = txtTarefa.Text.Replace("\r", "").Replace("\n", "");

				// Cadastra
				btnCadastrar.PerformClick();

				// Limpa o campo
				txtTarefa.Clear();
			}
		}

        private void comboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
			//Vazio 
        }

        private void dtpData_ValueChanged(object sender, EventArgs e)
        {
			this.Text = "Tarefas - " + dtpData.Value.ToShortDateString();
		}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
			if (e.RowIndex >= 0)
			{
				txtTarefa.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
				dtpData.Value = DateTime.Parse(dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
				comboStatus.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
			}
		}
    }
}
