using System;
using System.Drawing;
using System.Windows.Forms;

namespace Intranet
{
    partial class Signup
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private TextBox txtUserId;
        private TextBox txtname;
        private TextBox txtPassword;
        private Button btnRegister;
        private Panel pnlContainer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Signup));
            pnlContainer = new Panel();
            lblTitle = new Label();
            txtUserId = new TextBox();
            txtname = new TextBox();
            txtPassword = new TextBox();
            btnRegister = new Button();
            pnlContainer.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContainer
            // 
            pnlContainer.Controls.Add(lblTitle);
            pnlContainer.Controls.Add(txtUserId);
            pnlContainer.Controls.Add(txtname);
            pnlContainer.Controls.Add(txtPassword);
            pnlContainer.Controls.Add(btnRegister);
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(330, 270);
            pnlContainer.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("맑은 고딕", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(65, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(198, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SUGAR SHERIFF";
            // 
            // txtUserId
            // 
            txtUserId.BackColor = Color.FromArgb(45, 45, 45);
            txtUserId.BorderStyle = BorderStyle.FixedSingle;
            txtUserId.ForeColor = Color.White;
            txtUserId.Location = new Point(50, 72);
            txtUserId.Name = "txtUserId";
            txtUserId.PlaceholderText = "고유번호";
            txtUserId.Size = new Size(230, 23);
            txtUserId.TabIndex = 1;
            // 
            // txtNickname
            // 
            txtname.BackColor = Color.FromArgb(45, 45, 45);
            txtname.BorderStyle = BorderStyle.FixedSingle;
            txtname.ForeColor = Color.White;
            txtname.Location = new Point(50, 110);
            txtname.Name = "txtNickname";
            txtname.PlaceholderText = "닉네임";
            txtname.Size = new Size(230, 23);
            txtname.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(45, 45, 45);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(50, 148);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "비밀번호";
            txtPassword.Size = new Size(230, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(70, 70, 70);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(50, 190);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(230, 30);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "회원가입";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += BtnRegister_Click;
            // 
            // Signup 화면
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 45);
            ClientSize = new Size(800, 450);
            Controls.Add(pnlContainer);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "Signup";
            Text = "회원가입";
            Load += Signup_Load;
            pnlContainer.ResumeLayout(false);
            pnlContainer.PerformLayout();
            ResumeLayout(false);
        }
    }
}
