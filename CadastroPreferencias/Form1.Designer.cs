namespace CadastroPreferencias
{
    partial class Frm_TelaInicial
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
            Lbl_Nome = new Label();
            Txt_Nome = new TextBox();
            Lbl_Titulo = new Label();
            Lbl_Preferencias = new Label();
            Chk_Email = new CheckBox();
            Chk_SMS = new CheckBox();
            Chk_WhatsApp = new CheckBox();
            Btn_Adicionar = new Button();
            Lbl_Status = new Label();
            Lst_Usuarios = new ListBox();
            Btn_LimparTudo = new Button();
            SuspendLayout();
            // 
            // Lbl_Nome
            // 
            Lbl_Nome.AutoSize = true;
            Lbl_Nome.Location = new Point(12, 87);
            Lbl_Nome.Name = "Lbl_Nome";
            Lbl_Nome.Size = new Size(43, 15);
            Lbl_Nome.TabIndex = 0;
            Lbl_Nome.Text = "Nome:";
            // 
            // Txt_Nome
            // 
            Txt_Nome.Location = new Point(12, 105);
            Txt_Nome.Name = "Txt_Nome";
            Txt_Nome.Size = new Size(211, 23);
            Txt_Nome.TabIndex = 1;
            // 
            // Lbl_Titulo
            // 
            Lbl_Titulo.AutoSize = true;
            Lbl_Titulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Titulo.ForeColor = SystemColors.HotTrack;
            Lbl_Titulo.Location = new Point(56, 27);
            Lbl_Titulo.Name = "Lbl_Titulo";
            Lbl_Titulo.Size = new Size(123, 32);
            Lbl_Titulo.TabIndex = 2;
            Lbl_Titulo.Text = "Cadastrar";
            // 
            // Lbl_Preferencias
            // 
            Lbl_Preferencias.AutoSize = true;
            Lbl_Preferencias.Location = new Point(12, 141);
            Lbl_Preferencias.Name = "Lbl_Preferencias";
            Lbl_Preferencias.Size = new Size(74, 15);
            Lbl_Preferencias.TabIndex = 6;
            Lbl_Preferencias.Text = "Preferências:";
            // 
            // Chk_Email
            // 
            Chk_Email.AutoSize = true;
            Chk_Email.Location = new Point(12, 171);
            Chk_Email.Name = "Chk_Email";
            Chk_Email.Size = new Size(105, 19);
            Chk_Email.TabIndex = 7;
            Chk_Email.Text = "Receber E-mail";
            Chk_Email.UseVisualStyleBackColor = true;
            // 
            // Chk_SMS
            // 
            Chk_SMS.AutoSize = true;
            Chk_SMS.Location = new Point(12, 196);
            Chk_SMS.Name = "Chk_SMS";
            Chk_SMS.Size = new Size(94, 19);
            Chk_SMS.TabIndex = 8;
            Chk_SMS.Text = "Receber SMS";
            Chk_SMS.UseVisualStyleBackColor = true;
            // 
            // Chk_WhatsApp
            // 
            Chk_WhatsApp.AutoSize = true;
            Chk_WhatsApp.Location = new Point(12, 221);
            Chk_WhatsApp.Name = "Chk_WhatsApp";
            Chk_WhatsApp.Size = new Size(126, 19);
            Chk_WhatsApp.TabIndex = 9;
            Chk_WhatsApp.Text = "Receber WhatsApp";
            Chk_WhatsApp.UseVisualStyleBackColor = true;
            // 
            // Btn_Adicionar
            // 
            Btn_Adicionar.Location = new Point(78, 291);
            Btn_Adicionar.Name = "Btn_Adicionar";
            Btn_Adicionar.Size = new Size(75, 23);
            Btn_Adicionar.TabIndex = 10;
            Btn_Adicionar.Text = "Adicionar";
            Btn_Adicionar.UseVisualStyleBackColor = true;
            Btn_Adicionar.Click += Btn_Adicionar_Click;
            // 
            // Lbl_Status
            // 
            Lbl_Status.AutoSize = true;
            Lbl_Status.Location = new Point(12, 259);
            Lbl_Status.Name = "Lbl_Status";
            Lbl_Status.Size = new Size(0, 15);
            Lbl_Status.TabIndex = 11;
            // 
            // Lst_Usuarios
            // 
            Lst_Usuarios.FormattingEnabled = true;
            Lst_Usuarios.Location = new Point(307, 12);
            Lst_Usuarios.Name = "Lst_Usuarios";
            Lst_Usuarios.Size = new Size(229, 274);
            Lst_Usuarios.TabIndex = 12;
            // 
            // Btn_LimparTudo
            // 
            Btn_LimparTudo.Location = new Point(433, 291);
            Btn_LimparTudo.Name = "Btn_LimparTudo";
            Btn_LimparTudo.Size = new Size(103, 23);
            Btn_LimparTudo.TabIndex = 13;
            Btn_LimparTudo.Text = "Limpar Tudo";
            Btn_LimparTudo.UseVisualStyleBackColor = true;
            Btn_LimparTudo.Click += Btn_LimparTudo_Click;
            // 
            // Frm_TelaInicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 327);
            Controls.Add(Btn_LimparTudo);
            Controls.Add(Lst_Usuarios);
            Controls.Add(Lbl_Status);
            Controls.Add(Btn_Adicionar);
            Controls.Add(Chk_WhatsApp);
            Controls.Add(Chk_SMS);
            Controls.Add(Chk_Email);
            Controls.Add(Lbl_Preferencias);
            Controls.Add(Lbl_Titulo);
            Controls.Add(Txt_Nome);
            Controls.Add(Lbl_Nome);
            MaximizeBox = false;
            Name = "Frm_TelaInicial";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro Inteligente com Preferências";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lbl_Nome;
        private TextBox Txt_Nome;
        private Label Lbl_Titulo;
        private CheckBox checkBox1;
        private Label Lbl_Preferencias;
        private CheckBox Chk_Email;
        private CheckBox Chk_SMS;
        private CheckBox Chk_WhatsApp;
        private Button Btn_Adicionar;
        private Label Lbl_Status;
        private ListBox Lst_Usuarios;
        private Button Btn_LimparTudo;
    }
}
