using PRISM.Models;
using Microsoft.EntityFrameworkCore;

namespace PRISM
{
    public partial class MainPage : ContentPage
    {
        List<Subscription> subscriptions = new List<Subscription>();
        int user_id = 0;
        string email = "";

        public MainPage(int id, string e)
        {
            InitializeComponent();

            user_id = id;
            email = e;
            Email.Text = email;

            GetActive();
            RefreshColView();
        }
        private async void ToHelloPage(object? sender, EventArgs e)
        {
            user_id = 0;

            await Navigation.PopAsync();
        }

        private async void ToEditPage(object? sender, EventArgs e)
        {

            Button button = (Button)sender;
            Subscription currentSubscription = (Subscription)button.Parent.BindingContext;

            await Navigation.PushAsync(new EditPage(currentSubscription, user_id, email));
        }
        private void AddClick(object sender, EventArgs e)
        {
            Subscription currentSubscription = new Subscription();
            
            currentSubscription.Name = "Добавьте название подписки";
            currentSubscription.DateStart = DateTime.Today.ToString("dd.MM.yyyy");
            currentSubscription.DateEnd = DateTime.Today.ToString("dd.MM.yyyy");
            currentSubscription.Price = "Добавьте цену";
            currentSubscription.Used = 0;

            
            using (ApplicationContext db = new ApplicationContext())
            {
                Subscriptions baseSubscriptions = new Subscriptions();

                baseSubscriptions = db.subscriptions.Order().Last();
                currentSubscription.Id = baseSubscriptions.id + 1;
                subscriptions.Add(currentSubscription);

                baseSubscriptions.id += 1;
                baseSubscriptions.service_id = 1;
                baseSubscriptions.start_date = DateTime.UtcNow;
                baseSubscriptions.end_date = DateTime.UtcNow;
                baseSubscriptions.price = 0;
                baseSubscriptions.clicks = currentSubscription.Used;
                baseSubscriptions.category = currentSubscription.Category;

                db.subscriptions.Add(baseSubscriptions);
                db.SaveChanges();
            }
            RefreshColView();
        }
        private void HisActClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if(button.Text == "История")
            {
                button.Text = "Активные";
                AddBtn.IsVisible = false;
                StatLabel.IsVisible = false;
                StatLabel1.IsVisible = false;
                GetHistory();
                RefreshColView();
            }
            else
            {
                button.Text = "История";
                AddBtn.IsVisible = true;
                StatLabel.IsVisible = true;
                StatLabel1.IsVisible = true;
                GetActive();
                RefreshColView();
            }
        }
        private async void ToStatPage(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new StatPage(user_id, email));
        }
        private void AddCounterClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Subscription currentSubscription = (Subscription)button.Parent.BindingContext;
            subscriptions.FirstOrDefault(x => x.Id == currentSubscription.Id).Used = currentSubscription.Used + 1;

            using (ApplicationContext db = new ApplicationContext())
            {
                Subscriptions subscription = new Subscriptions();
                subscription = db.subscriptions.Where(x => x.id == currentSubscription.Id).First();
                subscription.clicks += 1;
                db.SaveChanges();
            }

            RefreshColView();
        }
        private void RemoveClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Subscription currentSubscription = (Subscription)button.Parent.BindingContext;
            subscriptions.Remove(currentSubscription);

            using (ApplicationContext db = new ApplicationContext())
            {
                Subscriptions subscription = new Subscriptions();
                db.subscriptions.Where(x => x.id == currentSubscription.Id).ExecuteDelete();
                db.SaveChanges();
            }

            RefreshColView();
        }

        public void RefreshColView()
        {
            collecionView.ItemsSource = null;
            collecionView.ItemsSource = subscriptions;
        }

        public void GetActive()
        {
            double summ = 0;
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Subscriptions> sub = new List<Subscriptions>();
                sub = db.subscriptions.Where(x => x.end_date >= DateTime.UtcNow && x.user_id == user_id).ToList();

                subscriptions = new List<Subscription>
                {
                    new Subscription { Name = "Подписка", DateStart = "Дата покупки", DateEnd = "Действует до", Price = "Цена",
                        CounterVis = Visibility.Visible, EditVis = Visibility.Visible, DeleteVis = Visibility.Visible},
                };

                foreach (Subscriptions subscription in sub)
                {
                    Subscription localSub = new Subscription();
                    localSub.Id = subscription.id;
                    localSub.Name = db.services.Where(x => x.id == subscription.service_id).First().name;
                    localSub.DateStart = subscription.start_date.ToString("dd.MM.yyyy");
                    localSub.DateEnd = subscription.end_date.ToString("dd.MM.yyyy");
                    localSub.Price = subscription.price.ToString();
                    localSub.Used = subscription.clicks;
                    localSub.Category = subscription.category;
                    subscriptions.Add(localSub);

                    summ += double.Round(subscription.price / (subscription.end_date - subscription.start_date).TotalDays * 30, 2);
                }
            }
            StatLabel.Text = "Затраты за 30 дней: " + summ.ToString();
            StatLabel1.Text = "За год: " + (summ * 12).ToString();
        }

        void GetHistory()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Subscriptions> sub = new List<Subscriptions>();
                sub = db.subscriptions.Where(x => x.end_date < DateTime.UtcNow && x.user_id == user_id).ToList();

                subscriptions = new List<Subscription>
                {
                    new Subscription { Name = "Подписка", DateStart = "Дата покупки", DateEnd = "Действует до", Price = "Цена",
                        CounterVis = Visibility.Visible, EditVis = Visibility.Visible, DeleteVis = Visibility.Visible},
                };

                foreach (Subscriptions subscription in sub)
                {
                    Subscription localSub = new Subscription();
                    localSub.Id = subscription.id;
                    localSub.Name = db.services.Where(x => x.id == subscription.service_id).First().name;
                    localSub.DateStart = subscription.start_date.ToString("dd.MM.yyyy");
                    localSub.DateEnd = subscription.end_date.ToString("dd.MM.yyyy");
                    localSub.Price = subscription.price.ToString();
                    localSub.Used = subscription.clicks;
                    localSub.Category = subscription.category;
                    subscriptions.Add(localSub);
                }
            }
        }
    }

}
