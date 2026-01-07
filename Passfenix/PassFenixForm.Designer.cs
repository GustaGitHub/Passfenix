namespace Passfenix
{
    partial class PassFenixForm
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
            sizePassword = new NumericUpDown();
            label1 = new Label();
            btnGeneratePassword = new Button();
            GeneratedPasswordTxt = new TextBox();
            label2 = new Label();
            descriptionPassword = new TextBox();
            label3 = new Label();
            listGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)sizePassword).BeginInit();
            ((System.ComponentModel.ISupportInitialize)listGrid).BeginInit();
            SuspendLayout();
            // 
            // sizePassword
            // 
            sizePassword.Location = new Point(490, 49);
            sizePassword.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
            sizePassword.Minimum = new decimal(new int[] { 8, 0, 0, 0 });
            sizePassword.Name = "sizePassword";
            sizePassword.Size = new Size(367, 23);
            sizePassword.TabIndex = 1;
            sizePassword.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(490, 21);
            label1.Name = "label1";
            label1.Size = new Size(247, 20);
            label1.TabIndex = 2;
            label1.Text = "Insira o tamanho da senha desejada";
            // 
            // btnGeneratePassword
            // 
            btnGeneratePassword.Font = new Font("Segoe UI", 11F);
            btnGeneratePassword.Location = new Point(490, 171);
            btnGeneratePassword.Name = "btnGeneratePassword";
            btnGeneratePassword.Size = new Size(367, 44);
            btnGeneratePassword.TabIndex = 3;
            btnGeneratePassword.Text = "Gerar Senha";
            btnGeneratePassword.UseVisualStyleBackColor = true;
            btnGeneratePassword.Click += btnGeneratePassword_Click;
            // 
            // GeneratedPasswordTxt
            // 
            GeneratedPasswordTxt.Cursor = Cursors.Hand;
            GeneratedPasswordTxt.Location = new Point(490, 267);
            GeneratedPasswordTxt.Name = "GeneratedPasswordTxt";
            GeneratedPasswordTxt.ReadOnly = true;
            GeneratedPasswordTxt.Size = new Size(367, 23);
            GeneratedPasswordTxt.TabIndex = 4;
            GeneratedPasswordTxt.TextAlign = HorizontalAlignment.Center;
            GeneratedPasswordTxt.DoubleClick += GeneratedPasswordTxt_DoubleClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(490, 236);
            label2.Name = "label2";
            label2.Size = new Size(157, 28);
            label2.TabIndex = 5;
            label2.Text = "SENHA GERADA";
            // 
            // descriptionPassword
            // 
            descriptionPassword.Location = new Point(490, 112);
            descriptionPassword.Name = "descriptionPassword";
            descriptionPassword.Size = new Size(367, 23);
            descriptionPassword.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(490, 89);
            label3.Name = "label3";
            label3.Size = new Size(242, 20);
            label3.TabIndex = 7;
            label3.Text = "Descrição (Ex:. Senha do Facebook)";
            // 
            // listGrid
            // 
            listGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            listGrid.Location = new Point(10, 28);
            listGrid.Name = "listGrid";
            listGrid.Size = new Size(463, 266);
            listGrid.TabIndex = 8;
            // 
            // PassFenixForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(895, 315);
            Controls.Add(listGrid);
            Controls.Add(label3);
            Controls.Add(descriptionPassword);
            Controls.Add(label2);
            Controls.Add(GeneratedPasswordTxt);
            Controls.Add(btnGeneratePassword);
            Controls.Add(label1);
            Controls.Add(sizePassword);
            Name = "PassFenixForm";
            Text = "Passfenix - Gerador de Senhas";
            Load += PassFenixForm_Load;
            ((System.ComponentModel.ISupportInitialize)sizePassword).EndInit();
            ((System.ComponentModel.ISupportInitialize)listGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private NumericUpDown sizePassword;
        private Label label1;
        private Button btnGeneratePassword;
        private TextBox GeneratedPasswordTxt;
        private Label label2;
        private TextBox descriptionPassword;
        private Label label3;
        private DataGridView listGrid;
    }
}
