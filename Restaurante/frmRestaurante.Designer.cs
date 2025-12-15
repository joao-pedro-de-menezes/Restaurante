namespace Restaurante
{
    partial class frmRestaurante
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblPrato = new System.Windows.Forms.Label();
            this.txtNomePrato = new System.Windows.Forms.TextBox();
            this.lblIngredientes = new System.Windows.Forms.Label();
            this.lstIngredientes = new System.Windows.Forms.ListBox();
            this.btnEspecial = new System.Windows.Forms.Button();
            this.btnNovoPrato = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.lblPratoMontado = new System.Windows.Forms.Label();
            this.lstPrato = new System.Windows.Forms.ListBox();
            this.grbLocal = new System.Windows.Forms.GroupBox();
            this.rbtViagem = new System.Windows.Forms.RadioButton();
            this.rbtComerAqui = new System.Windows.Forms.RadioButton();
            this.grbEmbalagem = new System.Windows.Forms.GroupBox();
            this.chkIsopor = new System.Windows.Forms.CheckBox();
            this.chkAluminio = new System.Windows.Forms.CheckBox();
            this.chkPlastica = new System.Windows.Forms.CheckBox();
            this.grbBebidas = new System.Windows.Forms.GroupBox();
            this.chkAgua = new System.Windows.Forms.CheckBox();
            this.chkVinho = new System.Windows.Forms.CheckBox();
            this.chkRefrigerante = new System.Windows.Forms.CheckBox();
            this.chkSuco = new System.Windows.Forms.CheckBox();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.lblTotalIngredientes = new System.Windows.Forms.Label();
            this.txtTotalIngredientes = new System.Windows.Forms.TextBox();
            this.grbLocal.SuspendLayout();
            this.grbEmbalagem.SuspendLayout();
            this.grbBebidas.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPrato
            // 
            this.lblPrato.AutoSize = true;
            this.lblPrato.Location = new System.Drawing.Point(21, 20);
            this.lblPrato.Name = "lblPrato";
            this.lblPrato.Size = new System.Drawing.Size(35, 13);
            this.lblPrato.TabIndex = 0;
            this.lblPrato.Text = "Prato:";
            this.lblPrato.Click += new System.EventHandler(this.lblPrato_Click);
            // 
            // txtNomePrato
            // 
            this.txtNomePrato.Location = new System.Drawing.Point(24, 36);
            this.txtNomePrato.Name = "txtNomePrato";
            this.txtNomePrato.Size = new System.Drawing.Size(301, 20);
            this.txtNomePrato.TabIndex = 1;
            // 
            // lblIngredientes
            // 
            this.lblIngredientes.AutoSize = true;
            this.lblIngredientes.Location = new System.Drawing.Point(21, 64);
            this.lblIngredientes.Name = "lblIngredientes";
            this.lblIngredientes.Size = new System.Drawing.Size(68, 13);
            this.lblIngredientes.TabIndex = 0;
            this.lblIngredientes.Text = "Ingredientes:";
            this.lblIngredientes.Click += new System.EventHandler(this.lblPrato_Click);
            // 
            // lstIngredientes
            // 
            this.lstIngredientes.FormattingEnabled = true;
            this.lstIngredientes.Location = new System.Drawing.Point(24, 80);
            this.lstIngredientes.Name = "lstIngredientes";
            this.lstIngredientes.Size = new System.Drawing.Size(148, 160);
            this.lstIngredientes.TabIndex = 0;
            // 
            // btnEspecial
            // 
            this.btnEspecial.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEspecial.Image = global::Restaurante.Properties.Resources.food;
            this.btnEspecial.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEspecial.Location = new System.Drawing.Point(178, 246);
            this.btnEspecial.Name = "btnEspecial";
            this.btnEspecial.Size = new System.Drawing.Size(97, 50);
            this.btnEspecial.TabIndex = 5;
            this.btnEspecial.Text = "Especial";
            this.btnEspecial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEspecial.UseVisualStyleBackColor = false;
            this.btnEspecial.Click += new System.EventHandler(this.btnEspecial_Click);
            // 
            // btnNovoPrato
            // 
            this.btnNovoPrato.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnNovoPrato.Image = global::Restaurante.Properties.Resources.plate_dish_food;
            this.btnNovoPrato.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNovoPrato.Location = new System.Drawing.Point(178, 190);
            this.btnNovoPrato.Name = "btnNovoPrato";
            this.btnNovoPrato.Size = new System.Drawing.Size(97, 50);
            this.btnNovoPrato.TabIndex = 4;
            this.btnNovoPrato.Text = "Novo Prato";
            this.btnNovoPrato.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNovoPrato.UseVisualStyleBackColor = false;
            this.btnNovoPrato.Click += new System.EventHandler(this.btnNovoPrato_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnExcluir.Image = global::Restaurante.Properties.Resources.recycle;
            this.btnExcluir.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExcluir.Location = new System.Drawing.Point(178, 137);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(97, 50);
            this.btnExcluir.TabIndex = 3;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAdicionar.Image = global::Restaurante.Properties.Resources._new;
            this.btnAdicionar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdicionar.Location = new System.Drawing.Point(178, 81);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(97, 50);
            this.btnAdicionar.TabIndex = 2;
            this.btnAdicionar.Text = "Adicionar";
            this.btnAdicionar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdicionar.UseVisualStyleBackColor = false;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // lblPratoMontado
            // 
            this.lblPratoMontado.AutoSize = true;
            this.lblPratoMontado.Location = new System.Drawing.Point(281, 64);
            this.lblPratoMontado.Name = "lblPratoMontado";
            this.lblPratoMontado.Size = new System.Drawing.Size(80, 13);
            this.lblPratoMontado.TabIndex = 0;
            this.lblPratoMontado.Text = "Prato Montado:";
            this.lblPratoMontado.Click += new System.EventHandler(this.lblPrato_Click);
            // 
            // lstPrato
            // 
            this.lstPrato.FormattingEnabled = true;
            this.lstPrato.Location = new System.Drawing.Point(284, 80);
            this.lstPrato.Name = "lstPrato";
            this.lstPrato.Size = new System.Drawing.Size(148, 160);
            this.lstPrato.TabIndex = 0;
            this.lstPrato.SelectedIndexChanged += new System.EventHandler(this.lstPrato_SelectedIndexChanged);
            // 
            // grbLocal
            // 
            this.grbLocal.Controls.Add(this.rbtViagem);
            this.grbLocal.Controls.Add(this.rbtComerAqui);
            this.grbLocal.Location = new System.Drawing.Point(24, 302);
            this.grbLocal.Name = "grbLocal";
            this.grbLocal.Size = new System.Drawing.Size(86, 77);
            this.grbLocal.TabIndex = 4;
            this.grbLocal.TabStop = false;
            this.grbLocal.Text = "Local";
            // 
            // rbtViagem
            // 
            this.rbtViagem.AutoSize = true;
            this.rbtViagem.Location = new System.Drawing.Point(6, 42);
            this.rbtViagem.Name = "rbtViagem";
            this.rbtViagem.Size = new System.Drawing.Size(60, 17);
            this.rbtViagem.TabIndex = 7;
            this.rbtViagem.TabStop = true;
            this.rbtViagem.Text = "Viagem";
            this.rbtViagem.UseVisualStyleBackColor = true;
            this.rbtViagem.CheckedChanged += new System.EventHandler(this.rbtViagem_CheckedChanged);
            // 
            // rbtComerAqui
            // 
            this.rbtComerAqui.AutoSize = true;
            this.rbtComerAqui.Location = new System.Drawing.Point(6, 19);
            this.rbtComerAqui.Name = "rbtComerAqui";
            this.rbtComerAqui.Size = new System.Drawing.Size(79, 17);
            this.rbtComerAqui.TabIndex = 6;
            this.rbtComerAqui.TabStop = true;
            this.rbtComerAqui.Text = "Comer Aqui";
            this.rbtComerAqui.UseVisualStyleBackColor = true;
            this.rbtComerAqui.CheckedChanged += new System.EventHandler(this.rbtComerAqui_CheckedChanged);
            // 
            // grbEmbalagem
            // 
            this.grbEmbalagem.Controls.Add(this.chkIsopor);
            this.grbEmbalagem.Controls.Add(this.chkAluminio);
            this.grbEmbalagem.Controls.Add(this.chkPlastica);
            this.grbEmbalagem.Location = new System.Drawing.Point(178, 302);
            this.grbEmbalagem.Name = "grbEmbalagem";
            this.grbEmbalagem.Size = new System.Drawing.Size(97, 91);
            this.grbEmbalagem.TabIndex = 5;
            this.grbEmbalagem.TabStop = false;
            this.grbEmbalagem.Text = "Embalagem";
            // 
            // chkIsopor
            // 
            this.chkIsopor.AutoSize = true;
            this.chkIsopor.Location = new System.Drawing.Point(6, 64);
            this.chkIsopor.Name = "chkIsopor";
            this.chkIsopor.Size = new System.Drawing.Size(55, 17);
            this.chkIsopor.TabIndex = 10;
            this.chkIsopor.Text = "Isopor";
            this.chkIsopor.UseVisualStyleBackColor = true;
            // 
            // chkAluminio
            // 
            this.chkAluminio.AutoSize = true;
            this.chkAluminio.Location = new System.Drawing.Point(6, 42);
            this.chkAluminio.Name = "chkAluminio";
            this.chkAluminio.Size = new System.Drawing.Size(67, 17);
            this.chkAluminio.TabIndex = 9;
            this.chkAluminio.Text = "Alumínio";
            this.chkAluminio.UseVisualStyleBackColor = true;
            // 
            // chkPlastica
            // 
            this.chkPlastica.AutoSize = true;
            this.chkPlastica.Location = new System.Drawing.Point(6, 19);
            this.chkPlastica.Name = "chkPlastica";
            this.chkPlastica.Size = new System.Drawing.Size(63, 17);
            this.chkPlastica.TabIndex = 8;
            this.chkPlastica.Text = "Plástica";
            this.chkPlastica.UseVisualStyleBackColor = true;
            // 
            // grbBebidas
            // 
            this.grbBebidas.Controls.Add(this.chkAgua);
            this.grbBebidas.Controls.Add(this.chkVinho);
            this.grbBebidas.Controls.Add(this.chkRefrigerante);
            this.grbBebidas.Controls.Add(this.chkSuco);
            this.grbBebidas.Location = new System.Drawing.Point(338, 302);
            this.grbBebidas.Name = "grbBebidas";
            this.grbBebidas.Size = new System.Drawing.Size(94, 110);
            this.grbBebidas.TabIndex = 6;
            this.grbBebidas.TabStop = false;
            this.grbBebidas.Text = "Bebidas";
            // 
            // chkAgua
            // 
            this.chkAgua.AutoSize = true;
            this.chkAgua.Location = new System.Drawing.Point(6, 87);
            this.chkAgua.Name = "chkAgua";
            this.chkAgua.Size = new System.Drawing.Size(51, 17);
            this.chkAgua.TabIndex = 14;
            this.chkAgua.Text = "Água";
            this.chkAgua.UseVisualStyleBackColor = true;
            this.chkAgua.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // chkVinho
            // 
            this.chkVinho.AutoSize = true;
            this.chkVinho.Location = new System.Drawing.Point(6, 64);
            this.chkVinho.Name = "chkVinho";
            this.chkVinho.Size = new System.Drawing.Size(53, 17);
            this.chkVinho.TabIndex = 13;
            this.chkVinho.Text = "Vinho";
            this.chkVinho.UseVisualStyleBackColor = true;
            this.chkVinho.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // chkRefrigerante
            // 
            this.chkRefrigerante.AutoSize = true;
            this.chkRefrigerante.Location = new System.Drawing.Point(6, 41);
            this.chkRefrigerante.Name = "chkRefrigerante";
            this.chkRefrigerante.Size = new System.Drawing.Size(84, 17);
            this.chkRefrigerante.TabIndex = 12;
            this.chkRefrigerante.Text = "Refrigerante";
            this.chkRefrigerante.UseVisualStyleBackColor = true;
            // 
            // chkSuco
            // 
            this.chkSuco.AutoSize = true;
            this.chkSuco.Location = new System.Drawing.Point(6, 18);
            this.chkSuco.Name = "chkSuco";
            this.chkSuco.Size = new System.Drawing.Size(51, 17);
            this.chkSuco.TabIndex = 11;
            this.chkSuco.Text = "Suco";
            this.chkSuco.UseVisualStyleBackColor = true;
            // 
            // btnFinalizar
            // 
            this.btnFinalizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFinalizar.Location = new System.Drawing.Point(134, 427);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size = new System.Drawing.Size(191, 52);
            this.btnFinalizar.TabIndex = 7;
            this.btnFinalizar.Text = "Finalizar";
            this.btnFinalizar.UseVisualStyleBackColor = true;
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);
            // 
            // lblTotalIngredientes
            // 
            this.lblTotalIngredientes.AutoSize = true;
            this.lblTotalIngredientes.Location = new System.Drawing.Point(284, 247);
            this.lblTotalIngredientes.Name = "lblTotalIngredientes";
            this.lblTotalIngredientes.Size = new System.Drawing.Size(109, 13);
            this.lblTotalIngredientes.TabIndex = 8;
            this.lblTotalIngredientes.Text = "Total de ingredientes:";
            // 
            // txtTotalIngredientes
            // 
            this.txtTotalIngredientes.Location = new System.Drawing.Point(396, 244);
            this.txtTotalIngredientes.Name = "txtTotalIngredientes";
            this.txtTotalIngredientes.ReadOnly = true;
            this.txtTotalIngredientes.Size = new System.Drawing.Size(43, 20);
            this.txtTotalIngredientes.TabIndex = 9;
            this.txtTotalIngredientes.TextChanged += new System.EventHandler(this.txtTotalIngredientes_TextChanged);
            // 
            // frmRestaurante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(460, 491);
            this.Controls.Add(this.txtTotalIngredientes);
            this.Controls.Add(this.lblTotalIngredientes);
            this.Controls.Add(this.btnFinalizar);
            this.Controls.Add(this.grbBebidas);
            this.Controls.Add(this.grbEmbalagem);
            this.Controls.Add(this.grbLocal);
            this.Controls.Add(this.btnEspecial);
            this.Controls.Add(this.btnNovoPrato);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.lstPrato);
            this.Controls.Add(this.lstIngredientes);
            this.Controls.Add(this.txtNomePrato);
            this.Controls.Add(this.lblPratoMontado);
            this.Controls.Add(this.lblIngredientes);
            this.Controls.Add(this.lblPrato);
            this.MinimizeBox = false;
            this.Name = "frmRestaurante";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seja Bem-Vindo ao Restaurante do Chefe Chuca ";
            this.Load += new System.EventHandler(this.frmRestaurante_Load);
            this.grbLocal.ResumeLayout(false);
            this.grbLocal.PerformLayout();
            this.grbEmbalagem.ResumeLayout(false);
            this.grbEmbalagem.PerformLayout();
            this.grbBebidas.ResumeLayout(false);
            this.grbBebidas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPrato;
        private System.Windows.Forms.TextBox txtNomePrato;
        private System.Windows.Forms.Label lblIngredientes;
        private System.Windows.Forms.ListBox lstIngredientes;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnNovoPrato;
        private System.Windows.Forms.Button btnEspecial;
        private System.Windows.Forms.Label lblPratoMontado;
        private System.Windows.Forms.ListBox lstPrato;
        private System.Windows.Forms.GroupBox grbLocal;
        private System.Windows.Forms.RadioButton rbtViagem;
        private System.Windows.Forms.RadioButton rbtComerAqui;
        private System.Windows.Forms.GroupBox grbEmbalagem;
        private System.Windows.Forms.CheckBox chkIsopor;
        private System.Windows.Forms.CheckBox chkAluminio;
        private System.Windows.Forms.CheckBox chkPlastica;
        private System.Windows.Forms.GroupBox grbBebidas;
        private System.Windows.Forms.CheckBox chkVinho;
        private System.Windows.Forms.CheckBox chkRefrigerante;
        private System.Windows.Forms.CheckBox chkSuco;
        private System.Windows.Forms.CheckBox chkAgua;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.Label lblTotalIngredientes;
        private System.Windows.Forms.TextBox txtTotalIngredientes;
    }
}

