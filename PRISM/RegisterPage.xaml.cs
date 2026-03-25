using PRISM.Models;
using System.Net.Mail;

namespace PRISM
{
    public partial class RegisterPage : ContentPage
    {
        public string APP_PATH = "https://api.Prism-sub.ru/api/register";
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void AcceptClick(object sender, EventArgs e)
        {
            if (IsValidEmailUsingMailAddress(Email.Text))
            {
                string s = "";
                DataToApi registerModel = new DataToApi
                {
                    email = Email.Text,
                    password = Password.Text,
                    imap_password = Password2FA.Text
                };
                using (var client = new HttpClient())
                {
                    var response = client.PostAsJsonAsync(APP_PATH, registerModel).Result;
                    s = response.StatusCode.ToString();
                }
                if(s != "BadRequest" && s != "Conflict")
                    ToMainPage(sender, e);
            }
        }
        private async void ToMainPage(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void Password_TextChanged(object sender, TextChangedEventArgs e)
        {
            MarkPassword();
        }

        private void CheckPassword_TextChanged(object sender, TextChangedEventArgs e)
        {
            MarkPassword();
        }

        void MarkPassword()
        {
            if (Password.Text == CheckPassword.Text)
            {
                Password.Background = new SolidColorBrush(Colors.Transparent);
                CheckPassword.Background = new SolidColorBrush(Colors.Transparent);
            }
            else
            {
                Password.Background = new SolidColorBrush(Colors.Red);
                CheckPassword.Background = new SolidColorBrush(Colors.Red);
            }
        }

        private void Email_TextChanged(object sender, TextChangedEventArgs e)
        {
            MarkEmail();
        }

        void MarkEmail()
        {
            if (IsValidEmailUsingMailAddress(Email.Text))
            {
                Email.Background = new SolidColorBrush(Colors.Transparent);
            }
            else
                Email.Background = new SolidColorBrush(Colors.Red);
        }

        public static bool IsValidEmailUsingMailAddress(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Attempt to create a MailAddress object.
                // This will throw an exception for most invalid formats.
                var addr = new MailAddress(email);

                // Optional: An extra check to ensure the original input wasn't altered (e.g., trimmed).
                return addr.Address == email;
            }
            catch (FormatException)
            {
                // If a FormatException is caught, the email is invalid.
                return false;
            }
        }
    }

}
