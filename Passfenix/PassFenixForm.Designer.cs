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
            passwordsList = new ListBox();
            sizePassword = new NumericUpDown();
            label1 = new Label();
            btnGeneratePassword = new Button();
            GeneratedPasswordTxt = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)sizePassword).BeginInit();
            SuspendLayout();
            // 
            // passwordsList
            // 
            passwordsList.BackColor = SystemColors.ScrollBar;
            passwordsList.BorderStyle = BorderStyle.FixedSingle;
            passwordsList.FormattingEnabled = true;
            passwordsList.ItemHeight = 15;
            passwordsList.Location = new Point(12, 12);
            passwordsList.Name = "passwordsList";
            passwordsList.Size = new Size(325, 302);
            passwordsList.TabIndex = 0;
            passwordsList.SelectedIndexChanged += passwordsList_SelectedIndexChanged_1;
            // 
            // sizePassword
            // 
            sizePassword.Location = new Point(369, 50);
            sizePassword.Name = "sizePassword";
            sizePassword.Size = new Size(367, 23);
            sizePassword.TabIndex = 1;
            sizePassword.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(369, 22);
            label1.Name = "label1";
            label1.Size = new Size(247, 20);
            label1.TabIndex = 2;
            label1.Text = "Insira o tamanho da senha desejada";
            // 
            // btnGeneratePassword
            // 
            btnGeneratePassword.Font = new Font("Segoe UI", 11F);
            btnGeneratePassword.Location = new Point(369, 90);
            btnGeneratePassword.Name = "btnGeneratePassword";
            btnGeneratePassword.Size = new Size(367, 44);
            btnGeneratePassword.TabIndex = 3;
            btnGeneratePassword.Text = "Gerar Senha";
            btnGeneratePassword.UseVisualStyleBackColor = true;
            btnGeneratePassword.Click += btnGeneratePassword_Click;
            // 
            // GeneratedPasswordTxt
            // 
            GeneratedPasswordTxt.Location = new Point(369, 199);
            GeneratedPasswordTxt.Name = "GeneratedPasswordTxt";
            GeneratedPasswordTxt.ReadOnly = true;
            GeneratedPasswordTxt.Size = new Size(367, 23);
            GeneratedPasswordTxt.TabIndex = 4;
            GeneratedPasswordTxt.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(436, 168);
            label2.Name = "label2";
            label2.Size = new Size(230, 28);
            label2.TabIndex = 5;
            label2.Text = "SENHA GERADA NA RLK";
            // 
            // PassFenixForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 347);
            Controls.Add(label2);
            Controls.Add(GeneratedPasswordTxt);
            Controls.Add(btnGeneratePassword);
            Controls.Add(label1);
            Controls.Add(sizePassword);
            Controls.Add(passwordsList);
            Name = "PassFenixForm";
            Text = "Passfenix - Gerador de Senhas";
            ((System.ComponentModel.ISupportInitialize)sizePassword).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox passwordsList;
        private NumericUpDown sizePassword;
        private Label label1;
        private Button btnGeneratePassword;
        private TextBox GeneratedPasswordTxt;
        private Label label2;
    }
}
