namespace Gerenciador_de_tarefas_por_Funcionarios.View
{
    partial class FormBase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.lblMenu = new System.Windows.Forms.Label();
			this.lblEscolha = new System.Windows.Forms.Label();
			this.btnTarefas = new System.Windows.Forms.Button();
			this.btnFuncionarios = new System.Windows.Forms.Button();
			this.btnSair = new System.Windows.Forms.Button();
			this.panelConteudo = new System.Windows.Forms.Panel();
			this.SuspendLayout();
			// 
			// lblMenu
			// 
			this.lblMenu.AutoSize = true;
			this.lblMenu.BackColor = System.Drawing.Color.Transparent;
			this.lblMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMenu.ForeColor = System.Drawing.Color.Black;
			this.lblMenu.Location = new System.Drawing.Point(311, 36);
			this.lblMenu.Name = "lblMenu";
			this.lblMenu.Size = new System.Drawing.Size(100, 37);
			this.lblMenu.TabIndex = 0;
			this.lblMenu.Text = "Menu";
			// 
			// lblEscolha
			// 
			this.lblEscolha.AutoSize = true;
			this.lblEscolha.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblEscolha.Location = new System.Drawing.Point(46, 113);
			this.lblEscolha.Name = "lblEscolha";
			this.lblEscolha.Size = new System.Drawing.Size(188, 24);
			this.lblEscolha.TabIndex = 1;
			this.lblEscolha.Text = "Escolha uma opção :";
			// 
			// btnTarefas
			// 
			this.btnTarefas.Location = new System.Drawing.Point(73, 170);
			this.btnTarefas.Name = "btnTarefas";
			this.btnTarefas.Size = new System.Drawing.Size(75, 23);
			this.btnTarefas.TabIndex = 2;
			this.btnTarefas.Text = "Tarefas";
			this.btnTarefas.UseVisualStyleBackColor = true;
			this.btnTarefas.Click += new System.EventHandler(this.btnTarefas_Click);
			// 
			// btnFuncionarios
			// 
			this.btnFuncionarios.Location = new System.Drawing.Point(198, 170);
			this.btnFuncionarios.Name = "btnFuncionarios";
			this.btnFuncionarios.Size = new System.Drawing.Size(75, 23);
			this.btnFuncionarios.TabIndex = 3;
			this.btnFuncionarios.Text = "Funcionarios";
			this.btnFuncionarios.UseVisualStyleBackColor = true;
			this.btnFuncionarios.Click += new System.EventHandler(this.btnFuncionarios_Click);
			// 
			// btnSair
			// 
			this.btnSair.Location = new System.Drawing.Point(318, 170);
			this.btnSair.Name = "btnSair";
			this.btnSair.Size = new System.Drawing.Size(75, 23);
			this.btnSair.TabIndex = 4;
			this.btnSair.Text = "Sair";
			this.btnSair.UseVisualStyleBackColor = true;
			this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
			// 
			// panelConteudo
			// 
			this.panelConteudo.Location = new System.Drawing.Point(148, 228);
			this.panelConteudo.Name = "panelConteudo";
			this.panelConteudo.Size = new System.Drawing.Size(481, 148);
			this.panelConteudo.TabIndex = 5;
			// 
			// FormBase
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.DimGray;
			this.ClientSize = new System.Drawing.Size(811, 450);
			this.Controls.Add(this.panelConteudo);
			this.Controls.Add(this.btnSair);
			this.Controls.Add(this.btnFuncionarios);
			this.Controls.Add(this.btnTarefas);
			this.Controls.Add(this.lblEscolha);
			this.Controls.Add(this.lblMenu);
			this.ForeColor = System.Drawing.Color.Black;
			this.Name = "FormBase";
			this.Text = "FormBase";
			this.Load += new System.EventHandler(this.FormBase_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Label lblEscolha;
        private System.Windows.Forms.Button btnTarefas;
        private System.Windows.Forms.Button btnFuncionarios;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Panel panelConteudo;
    }
}