using PasswordCheker.Core;
using PasswordCheker.Models;

namespace PasswordSecurityAnalyzer.GUI
{
    public partial class MainForm : Form
    {
        private PasswordChecker _checker;
        private PasswordGenerator _generator;
        
        // Цвета для индикации силы пароля
        private readonly Color[] _strengthColors = {
            Color.Red,        // VeryWeak
            Color.OrangeRed,  // Weak
            Color.Orange,     // Medium
            Color.YellowGreen,// Strong
            Color.Green       // VeryStrong
        };

        public MainForm()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Инициализация компонентов
            _checker = new PasswordChecker(Path.Combine("Data", "1million_common_passwords.txt"));
            _generator = new PasswordGenerator();
            
            // Настройка внешнего вида
            SetupAppearance();
        }

        private void SetupAppearance()
        {
            this.Text = "Анализатор безопасности паролей";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void TxtPasswordToCheck_TextChanged(object sender, EventArgs e)
        {
            // Автоматическая проверка при вводе
            if (txtPasswordToCheck.Text.Length > 0)
            {
                CheckPassword();
            }
            else
            {
                ResetCheckInterface();
            }
        }

        private void BtnCheckPassword_Click(object sender, EventArgs e)
        {
            CheckPassword();
        }

        private void CheckPassword()
        {
            var password = txtPasswordToCheck.Text;
            var result = _checker.CheckStrength(password);
            
            // Обновляем интерфейс
            progressBarStrength.Value = result.Score;
            progressBarStrength.ForeColor = _strengthColors[(int)result.Strength];
            
            lblScore.Text = $"Оценка: {result.Score}/100";
            lblStrength.Text = $"Сила: {GetStrengthText(result.Strength)}";
            lblStrength.ForeColor = _strengthColors[(int)result.Strength];
            
            lblFeedback.Text = result.Feedback;
        }

        private void ResetCheckInterface()
        {
            progressBarStrength.Value = 0;
            lblScore.Text = "Оценка: 0/100";
            lblStrength.Text = "Сила: Не проверено";
            lblStrength.ForeColor = Color.Black;
            lblFeedback.Text = "Введите пароль для анализа...";
        }

        private void BtnGenerateRandom_Click(object sender, EventArgs e)
        {
            try
            {
                var password = _generator.GenerateRandomPassword(
                    (int)numPasswordLength.Value,
                    chkUseLower.Checked,
                    chkUseUpper.Checked, 
                    chkUseDigits.Checked,
                    chkUseSpecial.Checked
                );
                
                txtGeneratedPassword.Text = password;
                CheckGeneratedPassword(password);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации: {ex.Message}", "Ошибка", 
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGeneratePassphrase_Click(object sender, EventArgs e)
        {
            try
            {
                var passphrase = _generator.GeneratePassphrase(4, "-");
                txtGeneratedPassword.Text = passphrase;
                CheckGeneratedPassword(passphrase);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCopyPassword_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeneratedPassword.Text))
            {
                Clipboard.SetText(txtGeneratedPassword.Text);
                MessageBox.Show("Пароль скопирован в буфер обмена!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CheckGeneratedPassword(string password)
        {
            var result = _checker.CheckStrength(password);
            
            // Показываем результат проверки сгенерированного пароля
            MessageBox.Show(
                $"Сгенерирован пароль:\n{password}\n\n" +
                $"Оценка: {result.Score}/100\n" +
                $"Сила: {GetStrengthText(result.Strength)}\n" +
                $"Рекомендации: {result.Feedback}",
                "Результат проверки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private string GetStrengthText(PasswordStrength strength)
        {
            return strength switch
            {
                PasswordStrength.VeryWeak => "Очень слабый",
                PasswordStrength.Weak => "Слабый", 
                PasswordStrength.Medium => "Средний",
                PasswordStrength.Strong => "Сильный",
                PasswordStrength.VeryStrong => "Очень сильный",
                _ => "Неизвестно"
            };
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ResetCheckInterface();
        }
    }
}