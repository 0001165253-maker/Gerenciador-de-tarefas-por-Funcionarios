using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gerenciador_de_tarefas_por_Funcionarios.Model
{
    internal class FuncionarioModel
    {
		public string nome { get; set; }
		public string email { get; set; }
		public int matricula { get; set; }

		public FuncionarioModel(string nome, string email, int matricula)
		{
			this.nome = nome;
			this.email = email;
			this.matricula = matricula;
		}
	}
}
