namespace Simulador_de_caixa
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnCredito = new Button();
            btnDebito = new Button();
            txbValor = new TextBox();
            txbDescricao = new Label();
            txbData = new TextBox();
            label4 = new Label();
            btnExport = new Button();
            label2 = new Label();
            lblSaldo = new Label();
            txbNome = new TextBox();
            lblNome = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(396, 30);
            label1.Name = "label1";
            label1.Size = new Size(177, 25);
            label1.TabIndex = 0;
            label1.Text = "CAIXA ELETRÔNICO";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCredito);
            groupBox1.Controls.Add(btnDebito);
            groupBox1.Controls.Add(txbValor);
            groupBox1.Controls.Add(txbDescricao);
            groupBox1.Controls.Add(txbData);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnExport);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lblSaldo);
            groupBox1.Controls.Add(txbNome);
            groupBox1.Controls.Add(lblNome);
            groupBox1.Location = new Point(288, 74);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(395, 317);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // btnCredito
            // 
            btnCredito.Location = new Point(273, 118);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(92, 48);
            btnCredito.TabIndex = 13;
            btnCredito.Text = "Crédito";
            btnCredito.UseVisualStyleBackColor = true;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnDebito
            // 
            btnDebito.Location = new Point(273, 46);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(92, 50);
            btnDebito.TabIndex = 12;
            btnDebito.Text = "Débito";
            btnDebito.UseVisualStyleBackColor = true;
            btnDebito.Click += btnDebito_Click;
            // 
            // txbValor
            // 
            txbValor.Location = new Point(30, 152);
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(127, 23);
            txbValor.TabIndex = 10;
            // 
            // txbDescricao
            // 
            txbDescricao.AutoSize = true;
            txbDescricao.Location = new Point(30, 134);
            txbDescricao.Name = "txbDescricao";
            txbDescricao.Size = new Size(33, 15);
            txbDescricao.TabIndex = 9;
            txbDescricao.Text = "Valor";
            // 
            // txbData
            // 
            txbData.Location = new Point(30, 108);
            txbData.Name = "txbData";
            txbData.Size = new Size(127, 23);
            txbData.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 90);
            label4.Name = "label4";
            label4.Size = new Size(97, 15);
            label4.TabIndex = 7;
            label4.Text = "Data lançamento";
            // 
            // btnExport
            // 
            btnExport.Location = new Point(282, 242);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(83, 24);
            btnExport.TabIndex = 6;
            btnExport.Text = "Exportar";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(35, 242);
            label2.Name = "label2";
            label2.Size = new Size(92, 21);
            label2.TabIndex = 5;
            label2.Text = "Saldo Atual:";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 12F);
            lblSaldo.Location = new Point(124, 242);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(58, 21);
            lblSaldo.TabIndex = 4;
            lblSaldo.Text = "000,00";
            // 
            // txbNome
            // 
            txbNome.Location = new Point(30, 64);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(127, 23);
            txbNome.TabIndex = 1;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(30, 46);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(123, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome do lançamento";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1011, 540);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label lblSaldo;
        private TextBox txbDebito;
        private Label lblDebito;
        private TextBox txbNome;
        private Label lblNome;
        private Button btnExport;
        private Label label2;
        private TextBox txbValor;
        private Label txbDescricao;
        private TextBox txbData;
        private Label label4;
        private Button btnDebito;
        private Button btnCredito;
    }
}
