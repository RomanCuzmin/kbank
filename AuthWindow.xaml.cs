using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace BankApp
{
    public partial class AuthWindow : Window
    {
        private bool isPasswordVisible = false;
        private TextBox visiblePasswordBox;

        public AuthWindow()
        {
            InitializeComponent();
        }

        // Переключение видимости пароля
        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
            {
                // Сохраняем пароль и заменяем PasswordBox на TextBox
                string currentPassword = LoginPassword.Password;

                visiblePasswordBox = new TextBox
                {
                    Text = currentPassword,
                    Style = (Style)FindResource("InputTextBox"),
                    Margin = LoginPassword.Margin,
                    Name = "VisiblePasswordBox"
                };

                var parent = (Grid)LoginPassword.Parent;
                var index = parent.Children.IndexOf(LoginPassword);
                parent.Children.Remove(LoginPassword);
                parent.Children.Insert(index, visiblePasswordBox);

                visiblePasswordBox.Focus();
                visiblePasswordBox.CaretIndex = visiblePasswordBox.Text.Length;
            }
            else
            {
                // Возвращаем PasswordBox
                string currentPassword = visiblePasswordBox?.Text ?? "";

                var newPasswordBox = new PasswordBox
                {
                    Password = currentPassword,
                    Style = (Style)FindResource("InputPasswordBox"),
                    Margin = visiblePasswordBox?.Margin ?? new Thickness(0, 0, 0, 8),
                    Name = "LoginPassword"
                };

                var parent = (Grid)visiblePasswordBox.Parent;
                var index = parent.Children.IndexOf(visiblePasswordBox);
                parent.Children.Remove(visiblePasswordBox);
                parent.Children.Insert(index, newPasswordBox);

                LoginPassword = newPasswordBox;
                LoginPassword.Focus();
            }
        }

        // Получение пароля (независимо от режима отображения)
        private string GetPassword()
        {
            if (isPasswordVisible && visiblePasswordBox != null)
            {
                return visiblePasswordBox.Text;
            }
            return LoginPassword?.Password ?? "";
        }

        // Обработчик изменения вкладки
        private void AuthTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AuthTabs.SelectedItem is TabItem selectedTab)
            {
                // Плавное появление содержимого
                var content = selectedTab.Content as UIElement;
                if (content != null)
                {
                    content.Opacity = 0;
                    var animation = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
                    content.BeginAnimation(UIElement.OpacityProperty, animation);
                }
            }
        }

        // Индикатор надёжности пароля
        private void RegisterPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            string password = RegisterPassword.Password;
            UpdatePasswordStrength(password);
        }

        private void UpdatePasswordStrength(string password)
        {
            int score = 0;

            if (password.Length >= 8) score++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]")) score++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[0-9]")) score++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[!@#$%^&*(),.?:{}|<>]")) score++;

            // Сброс всех полосок
            var defaultColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0"));
            PassBar1.Fill = defaultColor;
            PassBar2.Fill = defaultColor;
            PassBar3.Fill = defaultColor;
            PassBar4.Fill = defaultColor;

            string strengthText;
            Color strengthColor;

            if (string.IsNullOrEmpty(password))
            {
                strengthText = "Введите пароль";
                strengthColor = (Color)ColorConverter.ConvertFromString("#94A3B8");
            }
            else
            {
                switch (score)
                {
                    case 0:
                    case 1:
                        strengthText = "Слабый пароль";
                        strengthColor = (Color)ColorConverter.ConvertFromString("#EF4444");
                        PassBar1.Fill = new SolidColorBrush(strengthColor);
                        break;
                    case 2:
                        strengthText = "Средний пароль";
                        strengthColor = (Color)ColorConverter.ConvertFromString("#F59E0B");
                        PassBar1.Fill = new SolidColorBrush(strengthColor);
                        PassBar2.Fill = new SolidColorBrush(strengthColor);
                        break;
                    case 3:
                        strengthText = "Хороший пароль";
                        strengthColor = (Color)ColorConverter.ConvertFromString("#3B82F6");
                        PassBar1.Fill = new SolidColorBrush(strengthColor);
                        PassBar2.Fill = new SolidColorBrush(strengthColor);
                        PassBar3.Fill = new SolidColorBrush(strengthColor);
                        break;
                    case 4:
                        strengthText = "Отличный пароль!";
                        strengthColor = (Color)ColorConverter.ConvertFromString("#10B981");
                        PassBar1.Fill = new SolidColorBrush(strengthColor);
                        PassBar2.Fill = new SolidColorBrush(strengthColor);
                        PassBar3.Fill = new SolidColorBrush(strengthColor);
                        PassBar4.Fill = new SolidColorBrush(strengthColor);
                        break;
                    default:
                        strengthText = "Введите пароль";
                        strengthColor = (Color)ColorConverter.ConvertFromString("#94A3B8");
                        break;
                }
            }

            PasswordStrengthText.Text = strengthText;
            PasswordStrengthText.Foreground = new SolidColorBrush(strengthColor);
        }

        // Вход в аккаунт
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginEmail.Text.Trim();
            string password = GetPassword();

            // Валидация
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowErrorMessage("Заполните все поля");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowErrorMessage("Введите корректный email");
                return;
            }

            // Здесь логика аутентификации
            // В реальном приложении - запрос к серверу
            try
            {
                // Имитация успешного входа
                ShowSuccessMessage("Вход выполнен успешно!");

                // Открываем главное окно
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ошибка входа: {ex.Message}");
            }
        }

        // Регистрация
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = RegisterName.Text.Trim();
            string email = RegisterEmail.Text.Trim();
            string phone = RegisterPhone.Text.Trim();
            string password = RegisterPassword.Password;

            // Валидация
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ShowErrorMessage("Заполните обязательные поля");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowErrorMessage("Введите корректный email");
                return;
            }

            if (password.Length < 8)
            {
                ShowErrorMessage("Пароль должен содержать минимум 8 символов");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]"))
            {
                ShowErrorMessage("Пароль должен содержать хотя бы одну заглавную букву");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(password, @"[0-9]"))
            {
                ShowErrorMessage("Пароль должен содержать хотя бы одну цифру");
                return;
            }

            // Здесь логика регистрации
            try
            {
                // Имитация успешной регистрации
                ShowSuccessMessage("Регистрация успешна! Теперь вы можете войти.");

                // Очищаем поля
                RegisterName.Clear();
                RegisterEmail.Clear();
                RegisterPhone.Clear();
                RegisterPassword.Clear();

                // Переключаем на вкладку входа
                AuthTabs.SelectedIndex = 0;

                // Заполняем email для удобства
                LoginEmail.Text = email;
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Ошибка регистрации: {ex.Message}");
            }
        }

        // Восстановление пароля
        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowErrorMessage("Введите email для восстановления пароля");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowErrorMessage("Введите корректный email");
                return;
            }

            // Здесь логика восстановления пароля
            MessageBox.Show(
                $"Инструкция по восстановлению пароля отправлена на {email}",
                "Восстановление пароля",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Вспомогательные методы
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Управление окном
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Перемещение окна
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }

        // Обработка клавиши Enter
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (AuthTabs.SelectedIndex == 0)
                {
                    LoginButton_Click(sender, e);
                }
                else
                {
                    RegisterButton_Click(sender, e);
                }
            }
        }
    }
}
