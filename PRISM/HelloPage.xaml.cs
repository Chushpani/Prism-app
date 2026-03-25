using PRISM.Models;
using System.Security.AccessControl;

namespace PRISM
{
    public partial class HelloPage : ContentPage
    {

        public HelloPage()
        {
            InitializeComponent();
        }
        private async void ToAuthPage(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new AuthPage());
        }
        private async void ToRegisterPage(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }

}
