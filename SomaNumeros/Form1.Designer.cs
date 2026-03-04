namespace SomaNumeros
{
    partial class frmSoma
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
            this.bntSoma = new System.Windows.Forms.Button();
            this.txtNum1 = new System.Windows.Forms.TextBox();
            this.txtNum2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSubtracao = new System.Windows.Forms.Button();
            this.bntMultiplicacao = new System.Windows.Forms.Button();
            this.bntDivisao = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bntSoma
            // 
            this.bntSoma.Font = new System.Drawing.Font("Algerian", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntSoma.Location = new System.Drawing.Point(22, 333);
            this.bntSoma.Margin = new System.Windows.Forms.Padding(4);
            this.bntSoma.Name = "bntSoma";
            this.bntSoma.Size = new System.Drawing.Size(166, 70);
            this.bntSoma.TabIndex = 0;
            this.bntSoma.Text = "Soma";
            this.bntSoma.UseVisualStyleBackColor = true;
            this.bntSoma.Click += new System.EventHandler(this.btn_Click);
            // 
            // txtNum1
            // 
            this.txtNum1.Location = new System.Drawing.Point(284, 178);
            this.txtNum1.Name = "txtNum1";
            this.txtNum1.Size = new System.Drawing.Size(166, 23);
            this.txtNum1.TabIndex = 1;
            this.txtNum1.TextChanged += new System.EventHandler(this.txtNum1_TextChanged);
            // 
            // txtNum2
            // 
            this.txtNum2.Location = new System.Drawing.Point(284, 224);
            this.txtNum2.Name = "txtNum2";
            this.txtNum2.Size = new System.Drawing.Size(166, 23);
            this.txtNum2.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(281, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Insira o Número";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(281, 204);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Insira o Número";
            // 
            // btnSubtracao
            // 
            this.btnSubtracao.Font = new System.Drawing.Font("Algerian", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubtracao.Location = new System.Drawing.Point(579, 333);
            this.btnSubtracao.Margin = new System.Windows.Forms.Padding(4);
            this.btnSubtracao.Name = "btnSubtracao";
            this.btnSubtracao.Size = new System.Drawing.Size(178, 70);
            this.btnSubtracao.TabIndex = 5;
            this.btnSubtracao.Text = "Subtração";
            this.btnSubtracao.UseVisualStyleBackColor = true;
            this.btnSubtracao.Click += new System.EventHandler(this.btnSubtracao_Click);
            // 
            // bntMultiplicacao
            // 
            this.bntMultiplicacao.Font = new System.Drawing.Font("Algerian", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntMultiplicacao.Location = new System.Drawing.Point(393, 333);
            this.bntMultiplicacao.Margin = new System.Windows.Forms.Padding(4);
            this.bntMultiplicacao.Name = "bntMultiplicacao";
            this.bntMultiplicacao.Size = new System.Drawing.Size(166, 70);
            this.bntMultiplicacao.TabIndex = 6;
            this.bntMultiplicacao.Text = "Multiplicação";
            this.bntMultiplicacao.UseVisualStyleBackColor = true;
            this.bntMultiplicacao.Click += new System.EventHandler(this.bntMultiplicacao_Click);
            // 
            // bntDivisao
            // 
            this.bntDivisao.Font = new System.Drawing.Font("Algerian", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntDivisao.Location = new System.Drawing.Point(210, 333);
            this.bntDivisao.Margin = new System.Windows.Forms.Padding(4);
            this.bntDivisao.Name = "bntDivisao";
            this.bntDivisao.Size = new System.Drawing.Size(166, 70);
            this.bntDivisao.TabIndex = 7;
            this.bntDivisao.Text = "divisao";
            this.bntDivisao.UseVisualStyleBackColor = true;
            this.bntDivisao.Click += new System.EventHandler(this.bntDivisao_Click);
            // 
            // frmSoma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(793, 548);
            this.Controls.Add(this.bntDivisao);
            this.Controls.Add(this.bntMultiplicacao);
            this.Controls.Add(this.btnSubtracao);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNum2);
            this.Controls.Add(this.txtNum1);
            this.Controls.Add(this.bntSoma);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSoma";
            this.Text = "Soma de 2 Números";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bntSoma;
        private System.Windows.Forms.TextBox txtNum1;
        private System.Windows.Forms.TextBox txtNum2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSubtracao;
        private System.Windows.Forms.Button bntMultiplicacao;
        private System.Windows.Forms.Button bntDivisao;
    }
}

