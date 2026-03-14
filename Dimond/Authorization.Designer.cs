namespace Dimond.Authorizations
{
    partial class Authorization
    {
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.loginWorker = new System.Windows.Forms.Label();
            this.passwordWorker = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.enter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(51, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(247, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "АВТОРИЗАЦИЯ ";
            // 
            // loginWorker
            // 
            this.loginWorker.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loginWorker.AutoSize = true;
            this.loginWorker.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.loginWorker.Location = new System.Drawing.Point(12, 85);
            this.loginWorker.Name = "loginWorker";
            this.loginWorker.Size = new System.Drawing.Size(88, 29);
            this.loginWorker.TabIndex = 1;
            this.loginWorker.Text = "Логин:";
            // 
            // passwordWorker
            // 
            this.passwordWorker.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.passwordWorker.AutoSize = true;
            this.passwordWorker.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.passwordWorker.Location = new System.Drawing.Point(12, 142);
            this.passwordWorker.Name = "passwordWorker";
            this.passwordWorker.Size = new System.Drawing.Size(102, 29);
            this.passwordWorker.TabIndex = 2;
            this.passwordWorker.Text = "Пароль:";
            // 
            // txtLogin
            // 
            this.txtLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtLogin.Location = new System.Drawing.Point(120, 85);
            this.txtLogin.Multiline = true;
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(201, 29);
            this.txtLogin.TabIndex = 3;
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPassword.Location = new System.Drawing.Point(120, 142);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(201, 29);
            this.txtPassword.TabIndex = 4;
            // 
            // enter
            // 
            this.enter.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.enter.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.enter.Location = new System.Drawing.Point(57, 211);
            this.enter.Name = "enter";
            this.enter.Size = new System.Drawing.Size(213, 50);
            this.enter.TabIndex = 5;
            this.enter.Text = "Войти";
            this.enter.UseVisualStyleBackColor = true;
            // 
            // Authorization
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.enter);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.passwordWorker);
            this.Controls.Add(this.loginWorker);
            this.Controls.Add(this.label1);
            this.Name = "Authorization";
            this.Text = "Authorization";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label loginWorker;
        private System.Windows.Forms.Label passwordWorker;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button enter;
    }
}