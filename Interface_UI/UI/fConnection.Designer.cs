namespace Interface_UI
{
    partial class fConnection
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label34 = new System.Windows.Forms.Label();
            this.tbPassDB = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.tbServerDB = new System.Windows.Forms.TextBox();
            this.btnSalvarConexao = new System.Windows.Forms.Button();
            this.tbUserDB = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label34);
            this.panel1.Controls.Add(this.tbPassDB);
            this.panel1.Controls.Add(this.label37);
            this.panel1.Controls.Add(this.tbServerDB);
            this.panel1.Controls.Add(this.btnSalvarConexao);
            this.panel1.Controls.Add(this.tbUserDB);
            this.panel1.Controls.Add(this.label35);
            this.panel1.Location = new System.Drawing.Point(91, 118);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(346, 228);
            this.panel1.TabIndex = 56;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(15, 9);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(67, 20);
            this.label34.TabIndex = 84;
            this.label34.Text = "Servidor";
            // 
            // tbPassDB
            // 
            this.tbPassDB.BackColor = System.Drawing.Color.Ivory;
            this.tbPassDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPassDB.Location = new System.Drawing.Point(18, 139);
            this.tbPassDB.Name = "tbPassDB";
            this.tbPassDB.PasswordChar = '*';
            this.tbPassDB.Size = new System.Drawing.Size(303, 26);
            this.tbPassDB.TabIndex = 83;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.Location = new System.Drawing.Point(15, 116);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(56, 20);
            this.label37.TabIndex = 82;
            this.label37.Text = "Senha";
            // 
            // tbServerDB
            // 
            this.tbServerDB.BackColor = System.Drawing.Color.Ivory;
            this.tbServerDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbServerDB.Location = new System.Drawing.Point(17, 34);
            this.tbServerDB.Name = "tbServerDB";
            this.tbServerDB.Size = new System.Drawing.Size(305, 26);
            this.tbServerDB.TabIndex = 81;
            // 
            // btnSalvarConexao
            // 
            this.btnSalvarConexao.BackColor = System.Drawing.Color.White;
            this.btnSalvarConexao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalvarConexao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvarConexao.Location = new System.Drawing.Point(131, 177);
            this.btnSalvarConexao.Name = "btnSalvarConexao";
            this.btnSalvarConexao.Size = new System.Drawing.Size(73, 39);
            this.btnSalvarConexao.TabIndex = 80;
            this.btnSalvarConexao.Text = "Conectar";
            this.btnSalvarConexao.UseVisualStyleBackColor = false;
            this.btnSalvarConexao.Click += new System.EventHandler(this.btnSalvarConexao_Click);
            // 
            // tbUserDB
            // 
            this.tbUserDB.BackColor = System.Drawing.Color.Ivory;
            this.tbUserDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbUserDB.Location = new System.Drawing.Point(17, 85);
            this.tbUserDB.Name = "tbUserDB";
            this.tbUserDB.Size = new System.Drawing.Size(303, 26);
            this.tbUserDB.TabIndex = 79;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(14, 62);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(64, 20);
            this.label35.TabIndex = 78;
            this.label35.Text = "Usuário";
            // 
            // fConnection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 425);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fConnection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.fConnection_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label34;
        public System.Windows.Forms.TextBox tbPassDB;
        private System.Windows.Forms.Label label37;
        public System.Windows.Forms.TextBox tbServerDB;
        private System.Windows.Forms.Button btnSalvarConexao;
        public System.Windows.Forms.TextBox tbUserDB;
        private System.Windows.Forms.Label label35;
    }
}