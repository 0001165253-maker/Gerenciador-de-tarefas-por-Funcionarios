using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gerenciador_de_tarefas_por_Funcionarios.View;

namespace Gerenciador_de_tarefas_por_Funcionarios
{
	internal static class Program
	{
		/// <summary>
		/// Ponto de entrada principal para o aplicativo.
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new FormBase()); //inicia o menu
		}
	}
}
