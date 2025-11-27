namespace PasswordSecurityAnalyzer.GUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        
        // Основные элементы
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabCheckPassword;
        private System.Windows.Forms.TabPage tabGeneratePassword;
        
        // Вкладка проверки пароля
        private System.Windows.Forms.TextBox txtPasswordToCheck;
        private System.Windows.Forms.Button btnCheckPassword;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.ProgressBar progressBarStrength;
        private System.Windows.Forms.Label lblEnterPassword;
        
        // Вкладка генерации пароля
        private System.Windows.Forms.TextBox txtGeneratedPassword;
        private System.Windows.Forms.Button btnGenerateRandom;
        private System.Windows.Forms.Button btnGeneratePassphrase;
        private System.Windows.Forms.Button btnCopyPassword;
        private System.Windows.Forms.NumericUpDown numPasswordLength;
        private System.Windows.Forms.CheckBox chkUseLower;
        private System.Windows.Forms.CheckBox chkUseUpper;
        private System.Windows.Forms.CheckBox chkUseDigits;
        private System.Windows.Forms.CheckBox chkUseSpecial;
        private System.Windows.Forms.Label lblSettings;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.Label lblGenerated;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabCheckPassword = new System.Windows.Forms.TabPage();
            this.lblEnterPassword = new System.Windows.Forms.Label();
            this.txtPasswordToCheck = new System.Windows.Forms.TextBox();
            this.btnCheckPassword = new System.Windows.Forms.Button();
            this.progressBarStrength = new System.Windows.Forms.ProgressBar();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblStrength = new System.Windows.Forms.Label();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.tabGeneratePassword = new System.Windows.Forms.TabPage();
            this.lblGenerated = new System.Windows.Forms.Label();
            this.btnCopyPassword = new System.Windows.Forms.Button();
            this.txtGeneratedPassword = new System.Windows.Forms.TextBox();
            this.btnGeneratePassphrase = new System.Windows.Forms.Button();
            this.btnGenerateRandom = new System.Windows.Forms.Button();
            this.chkUseSpecial = new System.Windows.Forms.CheckBox();
            this.chkUseDigits = new System.Windows.Forms.CheckBox();
            this.chkUseUpper = new System.Windows.Forms.CheckBox();
            this.chkUseLower = new System.Windows.Forms.CheckBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.numPasswordLength = new System.Windows.Forms.NumericUpDown();
            this.lblSettings = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabCheckPassword.SuspendLayout();
            this.tabGeneratePassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPasswordLength)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabCheckPassword);
            this.tabControl.Controls.Add(this.tabGeneratePassword);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(584, 461);
            this.tabControl.TabIndex = 0;
            // 
            // tabCheckPassword
            // 
            this.tabCheckPassword.Controls.Add(this.lblFeedback);
            this.tabCheckPassword.Controls.Add(this.lblStrength);
            this.tabCheckPassword.Controls.Add(this.lblScore);
            this.tabCheckPassword.Controls.Add(this.progressBarStrength);
            this.tabCheckPassword.Controls.Add(this.btnCheckPassword);
            this.tabCheckPassword.Controls.Add(this.txtPasswordToCheck);
            this.tabCheckPassword.Controls.Add(this.lblEnterPassword);
            this.tabCheckPassword.Location = new System.Drawing.Point(4, 22);
            this.tabCheckPassword.Name = "tabCheckPassword";
            this.tabCheckPassword.Padding = new System.Windows.Forms.Padding(3);
            this.tabCheckPassword.Size = new System.Drawing.Size(576, 435);
            this.tabCheckPassword.TabIndex = 0;
            this.tabCheckPassword.Text = "Проверка пароля";
            this.tabCheckPassword.UseVisualStyleBackColor = true;
            // 
            // lblEnterPassword
            // 
            this.lblEnterPassword.AutoSize = true;
            this.lblEnterPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblEnterPassword.Location = new System.Drawing.Point(20, 20);
            this.lblEnterPassword.Name = "lblEnterPassword";
            this.lblEnterPassword.Size = new System.Drawing.Size(185, 17);
            this.lblEnterPassword.TabIndex = 0;
            this.lblEnterPassword.Text = "Введите пароль для проверки:";
            // 
            // txtPasswordToCheck
            // 
            this.txtPasswordToCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPasswordToCheck.Location = new System.Drawing.Point(23, 50);
            this.txtPasswordToCheck.Name = "txtPasswordToCheck";
            this.txtPasswordToCheck.Size = new System.Drawing.Size(400, 23);
            this.txtPasswordToCheck.TabIndex = 1;
            this.txtPasswordToCheck.UseSystemPasswordChar = true;
            this.txtPasswordToCheck.TextChanged += new System.EventHandler(this.TxtPasswordToCheck_TextChanged);
            // 
            // btnCheckPassword
            // 
            this.btnCheckPassword.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCheckPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCheckPassword.ForeColor = System.Drawing.Color.White;
            this.btnCheckPassword.Location = new System.Drawing.Point(429, 48);
            this.btnCheckPassword.Name = "btnCheckPassword";
            this.btnCheckPassword.Size = new System.Drawing.Size(120, 27);
            this.btnCheckPassword.TabIndex = 2;
            this.btnCheckPassword.Text = "Проверить пароль";
            this.btnCheckPassword.UseVisualStyleBackColor = false;
            this.btnCheckPassword.Click += new System.EventHandler(this.BtnCheckPassword_Click);
            // 
            // progressBarStrength
            // 
            this.progressBarStrength.Location = new System.Drawing.Point(23, 90);
            this.progressBarStrength.Name = "progressBarStrength";
            this.progressBarStrength.Size = new System.Drawing.Size(400, 20);
            this.progressBarStrength.TabIndex = 3;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblScore.Location = new System.Drawing.Point(429, 93);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(82, 15);
            this.lblScore.TabIndex = 4;
            this.lblScore.Text = "Оценка: 0/100";
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStrength.Location = new System.Drawing.Point(20, 120);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(133, 17);
            this.lblStrength.TabIndex = 5;
            this.lblStrength.Text = "Сила: Не проверено";
            // 
            // lblFeedback
            // 
            this.lblFeedback.AutoSize = false;
            this.lblFeedback.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFeedback.Location = new System.Drawing.Point(23, 150);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(530, 200);
            this.lblFeedback.TabIndex = 6;
            this.lblFeedback.Text = "Введите пароль для анализа...";
            // 
            // tabGeneratePassword
            // 
            this.tabGeneratePassword.Controls.Add(this.lblGenerated);
            this.tabGeneratePassword.Controls.Add(this.btnCopyPassword);
            this.tabGeneratePassword.Controls.Add(this.txtGeneratedPassword);
            this.tabGeneratePassword.Controls.Add(this.btnGeneratePassphrase);
            this.tabGeneratePassword.Controls.Add(this.btnGenerateRandom);
            this.tabGeneratePassword.Controls.Add(this.chkUseSpecial);
            this.tabGeneratePassword.Controls.Add(this.chkUseDigits);
            this.tabGeneratePassword.Controls.Add(this.chkUseUpper);
            this.tabGeneratePassword.Controls.Add(this.chkUseLower);
            this.tabGeneratePassword.Controls.Add(this.lblLength);
            this.tabGeneratePassword.Controls.Add(this.numPasswordLength);
            this.tabGeneratePassword.Controls.Add(this.lblSettings);
            this.tabGeneratePassword.Location = new System.Drawing.Point(4, 22);
            this.tabGeneratePassword.Name = "tabGeneratePassword";
            this.tabGeneratePassword.Padding = new System.Windows.Forms.Padding(3);
            this.tabGeneratePassword.Size = new System.Drawing.Size(576, 435);
            this.tabGeneratePassword.TabIndex = 1;
            this.tabGeneratePassword.Text = "Генерация пароля";
            this.tabGeneratePassword.UseVisualStyleBackColor = true;
            // 
            // lblGenerated
            // 
            this.lblGenerated.AutoSize = true;
            this.lblGenerated.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblGenerated.Location = new System.Drawing.Point(20, 240);
            this.lblGenerated.Name = "lblGenerated";
            this.lblGenerated.Size = new System.Drawing.Size(167, 17);
            this.lblGenerated.TabIndex = 11;
            this.lblGenerated.Text = "Сгенерированный пароль:";
            // 
            // btnCopyPassword
            // 
            this.btnCopyPassword.BackColor = System.Drawing.Color.SlateBlue;
            this.btnCopyPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCopyPassword.ForeColor = System.Drawing.Color.White;
            this.btnCopyPassword.Location = new System.Drawing.Point(430, 265);
            this.btnCopyPassword.Name = "btnCopyPassword";
            this.btnCopyPassword.Size = new System.Drawing.Size(100, 27);
            this.btnCopyPassword.TabIndex = 10;
            this.btnCopyPassword.Text = "Копировать";
            this.btnCopyPassword.UseVisualStyleBackColor = false;
            this.btnCopyPassword.Click += new System.EventHandler(this.BtnCopyPassword_Click);
            // 
            // txtGeneratedPassword
            // 
            this.txtGeneratedPassword.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtGeneratedPassword.Location = new System.Drawing.Point(23, 267);
            this.txtGeneratedPassword.Name = "txtGeneratedPassword";
            this.txtGeneratedPassword.ReadOnly = true;
            this.txtGeneratedPassword.Size = new System.Drawing.Size(400, 23);
            this.txtGeneratedPassword.TabIndex = 9;
            // 
            // btnGeneratePassphrase
            // 
            this.btnGeneratePassphrase.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnGeneratePassphrase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneratePassphrase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnGeneratePassphrase.ForeColor = System.Drawing.Color.White;
            this.btnGeneratePassphrase.Location = new System.Drawing.Point(180, 190);
            this.btnGeneratePassphrase.Name = "btnGeneratePassphrase";
            this.btnGeneratePassphrase.Size = new System.Drawing.Size(150, 35);
            this.btnGeneratePassphrase.TabIndex = 8;
            this.btnGeneratePassphrase.Text = "Парольная фраза";
            this.btnGeneratePassphrase.UseVisualStyleBackColor = false;
            this.btnGeneratePassphrase.Click += new System.EventHandler(this.BtnGeneratePassphrase_Click);
            // 
            // btnGenerateRandom
            // 
            this.btnGenerateRandom.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGenerateRandom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateRandom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnGenerateRandom.ForeColor = System.Drawing.Color.White;
            this.btnGenerateRandom.Location = new System.Drawing.Point(20, 190);
            this.btnGenerateRandom.Name = "btnGenerateRandom";
            this.btnGenerateRandom.Size = new System.Drawing.Size(150, 35);
            this.btnGenerateRandom.TabIndex = 7;
            this.btnGenerateRandom.Text = "Сгенерировать пароль";
            this.btnGenerateRandom.UseVisualStyleBackColor = false;
            this.btnGenerateRandom.Click += new System.EventHandler(this.BtnGenerateRandom_Click);
            // 
            // chkUseSpecial
            // 
            this.chkUseSpecial.AutoSize = true;
            this.chkUseSpecial.Checked = true;
            this.chkUseSpecial.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseSpecial.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkUseSpecial.Location = new System.Drawing.Point(20, 155);
            this.chkUseSpecial.Name = "chkUseSpecial";
            this.chkUseSpecial.Size = new System.Drawing.Size(109, 19);
            this.chkUseSpecial.TabIndex = 6;
            this.chkUseSpecial.Text = "Спецсимволы";
            this.chkUseSpecial.UseVisualStyleBackColor = true;
            // 
            // chkUseDigits
            // 
            this.chkUseDigits.AutoSize = true;
            this.chkUseDigits.Checked = true;
            this.chkUseDigits.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseDigits.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkUseDigits.Location = new System.Drawing.Point(20, 130);
            this.chkUseDigits.Name = "chkUseDigits";
            this.chkUseDigits.Size = new System.Drawing.Size(67, 19);
            this.chkUseDigits.TabIndex = 5;
            this.chkUseDigits.Text = "Цифры";
            this.chkUseDigits.UseVisualStyleBackColor = true;
            // 
            // chkUseUpper
            // 
            this.chkUseUpper.AutoSize = true;
            this.chkUseUpper.Checked = true;
            this.chkUseUpper.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseUpper.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkUseUpper.Location = new System.Drawing.Point(20, 105);
            this.chkUseUpper.Name = "chkUseUpper";
            this.chkUseUpper.Size = new System.Drawing.Size(119, 19);
            this.chkUseUpper.TabIndex = 4;
            this.chkUseUpper.Text = "Заглавные буквы";
            this.chkUseUpper.UseVisualStyleBackColor = true;
            // 
            // chkUseLower
            // 
            this.chkUseLower.AutoSize = true;
            this.chkUseLower.Checked = true;
            this.chkUseLower.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseLower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkUseLower.Location = new System.Drawing.Point(20, 80);
            this.chkUseLower.Name = "chkUseLower";
            this.chkUseLower.Size = new System.Drawing.Size(119, 19);
            this.chkUseLower.TabIndex = 3;
            this.chkUseLower.Text = "Строчные буквы";
            this.chkUseLower.UseVisualStyleBackColor = true;
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLength.Location = new System.Drawing.Point(20, 50);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(52, 15);
            this.lblLength.TabIndex = 2;
            this.lblLength.Text = "Длина:";
            // 
            // numPasswordLength
            // 
            this.numPasswordLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numPasswordLength.Location = new System.Drawing.Point(80, 48);
            this.numPasswordLength.Maximum = new decimal(new int[] {
            32,
            0,
            0,
            0});
            this.numPasswordLength.Minimum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numPasswordLength.Name = "numPasswordLength";
            this.numPasswordLength.Size = new System.Drawing.Size(60, 21);
            this.numPasswordLength.TabIndex = 1;
            this.numPasswordLength.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // lblSettings
            // 
            this.lblSettings.AutoSize = true;
            this.lblSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSettings.Location = new System.Drawing.Point(20, 20);
            this.lblSettings.Name = "lblSettings";
            this.lblSettings.Size = new System.Drawing.Size(167, 17);
            this.lblSettings.TabIndex = 0;
            this.lblSettings.Text = "Настройки генерации:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(600, 500);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Анализатор безопасности паролей";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabCheckPassword.ResumeLayout(false);
            this.tabCheckPassword.PerformLayout();
            this.tabGeneratePassword.ResumeLayout(false);
            this.tabGeneratePassword.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPasswordLength)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}