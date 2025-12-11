namespace Gerenciador_de_tarefas_por_Funcionarios.View
{
    partial class Funcionarios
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
			this.lblCadastrodeFuncionarios = new System.Windows.Forms.Label();
			this.lblNome = new System.Windows.Forms.Label();
			this.lblCargo = new System.Windows.Forms.Label();
			this.lblTelefone = new System.Windows.Forms.Label();
			this.lblStatus = new System.Windows.Forms.Label();
			this.txtNomeFuncionario = new System.Windows.Forms.TextBox();
			this.comboCargo = new System.Windows.Forms.ComboBox();
			this.txtTelefone = new System.Windows.Forms.TextBox();
			this.comboStatus = new System.Windows.Forms.ComboBox();
			this.btnCadastrar = new System.Windows.Forms.Button();
			this.btnExcluir = new System.Windows.Forms.Button();
			this.dgvFuncionarios = new System.Windows.Forms.DataGridView();
			this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colTelefone = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colCargo = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dgvFuncionarios)).BeginInit();
			this.SuspendLayout();
			// 
			// lblCadastrodeFuncionarios
			// 
			this.lblCadastrodeFuncionarios.AutoSize = true;
			this.lblCadastrodeFuncionarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCadastrodeFuncionarios.ForeColor = System.Drawing.SystemColors.AppWorkspace;
			this.lblCadastrodeFuncionarios.Location = new System.Drawing.Point(194, 33);
			this.lblCadastrodeFuncionarios.Name = "lblCadastrodeFuncionarios";
			this.lblCadastrodeFuncionarios.Size = new System.Drawing.Size(410, 37);
			this.lblCadastrodeFuncionarios.TabIndex = 0;
			this.lblCadastrodeFuncionarios.Text = "Cadastro de Funcionarios";
			// 
			// lblNome
			// 
			this.lblNome.AutoSize = true;
			this.lblNome.Location = new System.Drawing.Point(26, 104);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(41, 13);
			this.lblNome.TabIndex = 1;
			this.lblNome.Text = "Nome :";
			// 
			// lblCargo
			// 
			this.lblCargo.AutoSize = true;
			this.lblCargo.Location = new System.Drawing.Point(292, 104);
			this.lblCargo.Name = "lblCargo";
			this.lblCargo.Size = new System.Drawing.Size(41, 13);
			this.lblCargo.TabIndex = 2;
			this.lblCargo.Text = "Cargo :";
			// 
			// lblTelefone
			// 
			this.lblTelefone.AutoSize = true;
			this.lblTelefone.Location = new System.Drawing.Point(26, 150);
			this.lblTelefone.Name = "lblTelefone";
			this.lblTelefone.Size = new System.Drawing.Size(58, 13);
			this.lblTelefone.TabIndex = 3;
			this.lblTelefone.Text = "Telefone : ";
			// 
			// lblStatus
			// 
			this.lblStatus.AutoSize = true;
			this.lblStatus.Location = new System.Drawing.Point(292, 150);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(46, 13);
			this.lblStatus.TabIndex = 4;
			this.lblStatus.Text = "Status : ";
			// 
			// txtNomeFuncionario
			// 
			this.txtNomeFuncionario.Location = new System.Drawing.Point(96, 97);
			this.txtNomeFuncionario.Name = "txtNomeFuncionario";
			this.txtNomeFuncionario.Size = new System.Drawing.Size(100, 20);
			this.txtNomeFuncionario.TabIndex = 5;
			// 
			// comboCargo
			// 
			this.comboCargo.FormattingEnabled = true;
			this.comboCargo.Location = new System.Drawing.Point(349, 96);
			this.comboCargo.Name = "comboCargo";
			this.comboCargo.Size = new System.Drawing.Size(121, 21);
			this.comboCargo.TabIndex = 6;
			// 
			// txtTelefone
			// 
			this.txtTelefone.Location = new System.Drawing.Point(96, 143);
			this.txtTelefone.Name = "txtTelefone";
			this.txtTelefone.Size = new System.Drawing.Size(100, 20);
			this.txtTelefone.TabIndex = 7;
			// 
			// comboStatus
			// 
			this.comboStatus.FormattingEnabled = true;
			this.comboStatus.Location = new System.Drawing.Point(349, 143);
			this.comboStatus.Name = "comboStatus";
			this.comboStatus.Size = new System.Drawing.Size(121, 21);
			this.comboStatus.TabIndex = 8;
			// 
			// btnCadastrar
			// 
			this.btnCadastrar.Location = new System.Drawing.Point(569, 123);
			this.btnCadastrar.Name = "btnCadastrar";
			this.btnCadastrar.Size = new System.Drawing.Size(75, 23);
			this.btnCadastrar.TabIndex = 9;
			this.btnCadastrar.Text = "Cadastrar";
			this.btnCadastrar.UseVisualStyleBackColor = true;
			this.btnCadastrar.Click += new System.EventHandler(this.btnCadastrar_Click);
			// 
			// btnExcluir
			// 
			this.btnExcluir.Location = new System.Drawing.Point(677, 123);
			this.btnExcluir.Name = "btnExcluir";
			this.btnExcluir.Size = new System.Drawing.Size(75, 23);
			this.btnExcluir.TabIndex = 10;
			this.btnExcluir.Text = "Excluir";
			this.btnExcluir.UseVisualStyleBackColor = true;
			this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
			// 
			// dgvFuncionarios
			// 
			this.dgvFuncionarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvFuncionarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNome,
            this.colTelefone,
            this.colCargo,
            this.colStatus});
			this.dgvFuncionarios.Location = new System.Drawing.Point(96, 184);
			this.dgvFuncionarios.Name = "dgvFuncionarios";
			this.dgvFuncionarios.Size = new System.Drawing.Size(548, 254);
			this.dgvFuncionarios.TabIndex = 11;
			this.dgvFuncionarios.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFuncionarios_CellContentClick);
			// 
			// colNome
			// 
			this.colNome.HeaderText = "Nome ";
			this.colNome.Name = "colNome";
			// 
			// colTelefone
			// 
			this.colTelefone.HeaderText = "Telefone";
			this.colTelefone.Name = "colTelefone";
			// 
			// colCargo
			// 
			this.colCargo.HeaderText = "Cargo";
			this.colCargo.Name = "colCargo";
			// 
			// colStatus
			// 
			this.colStatus.HeaderText = "Status";
			this.colStatus.Name = "colStatus";
			// 
			// Funcionarios
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.dgvFuncionarios);
			this.Controls.Add(this.btnExcluir);
			this.Controls.Add(this.btnCadastrar);
			this.Controls.Add(this.comboStatus);
			this.Controls.Add(this.txtTelefone);
			this.Controls.Add(this.comboCargo);
			this.Controls.Add(this.txtNomeFuncionario);
			this.Controls.Add(this.lblStatus);
			this.Controls.Add(this.lblTelefone);
			this.Controls.Add(this.lblCargo);
			this.Controls.Add(this.lblNome);
			this.Controls.Add(this.lblCadastrodeFuncionarios);
			this.Name = "Funcionarios";
			this.Text = "Funcionarios";
			((System.ComponentModel.ISupportInitialize)(this.dgvFuncionarios)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCadastrodeFuncionarios;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtNomeFuncionario;
        private System.Windows.Forms.ComboBox comboCargo;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.ComboBox comboStatus;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.DataGridView dgvFuncionarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCargo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}