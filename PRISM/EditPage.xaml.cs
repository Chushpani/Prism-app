using PRISM.Models;
using Microsoft.Maui.Controls.Xaml;
using System.Security.AccessControl;

namespace PRISM
{
    public partial class EditPage : ContentPage
    {
        public Subscription subscription = new Subscription();
        public List<Services> services = new List<Services>();
        int user_id = 0;
        string email = "";
        public EditPage(Subscription currentSubscription, int id, string e)
        {
            InitializeComponent();

            user_id = id;
            email = e;

            DateStart.Text = currentSubscription.DateStart;
            DateEnd.Text = currentSubscription.DateEnd;
            Price.Text = currentSubscription.Price;
            Category.Text = currentSubscription.Category;

            subscription = currentSubscription;

            using (ApplicationContext db = new ApplicationContext())
            {
                services = db.services.ToList();
            }
            foreach (Services service in services)
            {
                PickName.Items.Add(service.name);
            }
                PickName.SelectedIndex = PickName.Items.IndexOf(currentSubscription.Name);
            
        }

        private void SaveClick(object sender, EventArgs e)
        {
            
            using (ApplicationContext db = new ApplicationContext())
            {
                Subscriptions baseSubscriptions = new Subscriptions();

                baseSubscriptions = db.subscriptions.Where(x => x.id == subscription.Id).First();

                baseSubscriptions.service_id = db.services.Where(x => x.name == PickName.SelectedItem.ToString()).First().id;

                baseSubscriptions.start_date = DateTime.Parse(DateStart.Text).ToUniversalTime();
                baseSubscriptions.end_date = DateTime.Parse(DateEnd.Text).ToUniversalTime();
                baseSubscriptions.price = double.Parse(Price.Text);
                baseSubscriptions.category = Category.Text;

                db.SaveChanges();
            }

            GetBack();
        }

        private async void GetBack()
        {
            await Navigation.PopAsync();

            if (Application.Current?.MainPage is Shell shell)
            {
                // Работа с Shell
                var navigation = shell.CurrentItem?.CurrentItem?.Navigation;

                // Получение текущей страницы
                var currentPage = shell.CurrentPage;
                if (currentPage is MainPage mainPage)
                {
                    mainPage.GetActive();
                    mainPage.RefreshColView();
                }
            }
        }
    }

}
