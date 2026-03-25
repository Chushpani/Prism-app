using PRISM.Models;

namespace PRISM
{
    public partial class AuthPage : ContentPage
    {
        int user_id = 0;
        public string APP_PATH = "https://api.Prism-sub.ru/api/login";

        public AuthPage()
        {
            InitializeComponent();
        }

        private void AuthClick(object sender, EventArgs e)
        {
            if (Email.Text != "" && Email.Text != null)
            {
                string securedPassword = Password.Text;
                string s = "";
                DataToApi registerModel = new DataToApi
                {
                    email = Email.Text,
                    password = Password.Text,
                };
                using (var client = new HttpClient())
                {
                    var response = client.PostAsJsonAsync(APP_PATH, registerModel).Result;
                    s = response.StatusCode.ToString();
                }
                if (s == "OK")
                {
                    using (ApplicationContext db = new ApplicationContext())
                    {
                        user_id = db.users.Where(x => x.email == Email.Text).First().id;
                    }
                    ToMainPage(sender, e);
                }
                else
                    Alert();
            }          
        }
        async void Alert()
        {
            await DisplayAlertAsync("Ошибка", "Неправильный логин/пароль", "OK");
        }
        private async void ToMainPage(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new MainPage(user_id, Email.Text));
        }
    }

}
