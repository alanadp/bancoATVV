namespace banco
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
            txbValor = new TextBox();
            txbMotivo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblSaldo = new Label();
            btnCredito = new Button();
            btnDebito = new Button();
            btnExtrato = new Button();
            txbData = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // txbValor
            // 
            txbValor.Location = new Point(320, 139);
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(137, 23);
            txbValor.TabIndex = 0;
            // 
            // txbMotivo
            // 
            txbMotivo.Location = new Point(320, 88);
            txbMotivo.Name = "txbMotivo";
            txbMotivo.Size = new Size(401, 23);
            txbMotivo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(320, 67);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 2;
            label1.Text = "Motivo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(326, 120);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Valor: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(320, 176);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 4;
            label3.Text = "Saldo:";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(326, 191);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(13, 15);
            lblSaldo.TabIndex = 5;
            lblSaldo.Text = "0";
            // 
            // btnCredito
            // 
            btnCredito.Location = new Point(320, 237);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(102, 35);
            btnCredito.TabIndex = 6;
            btnCredito.Text = "Credito";
            btnCredito.UseVisualStyleBackColor = true;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnDebito
            // 
            btnDebito.Location = new Point(473, 237);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(102, 35);
            btnDebito.TabIndex = 7;
            btnDebito.Text = "Debito";
            btnDebito.UseVisualStyleBackColor = true;
            btnDebito.Click += btnDebito_Click;
            // 
            // btnExtrato
            // 
            btnExtrato.Location = new Point(619, 237);
            btnExtrato.Name = "btnExtrato";
            btnExtrato.Size = new Size(102, 35);
            btnExtrato.TabIndex = 8;
            btnExtrato.Text = "Extrato";
            btnExtrato.UseVisualStyleBackColor = true;
            btnExtrato.Click += btnExtrato_Click;
            // 
            // txbData
            // 
            txbData.Location = new Point(485, 139);
            txbData.Name = "txbData";
            txbData.Size = new Size(236, 23);
            txbData.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(485, 120);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 10;
            label4.Text = "Data:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1296, 650);
            Controls.Add(label4);
            Controls.Add(txbData);
            Controls.Add(btnExtrato);
            Controls.Add(btnDebito);
            Controls.Add(btnCredito);
            Controls.Add(lblSaldo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txbMotivo);
            Controls.Add(txbValor);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txbValor;
        private TextBox txbMotivo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblSaldo;
        private Button btnCredito;
        private Button btnDebito;
        private Button btnExtrato;
        private TextBox txbData;
        private Label label4;
    }
}
