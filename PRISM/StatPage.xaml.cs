using PRISM.Models;

namespace PRISM
{
    public partial class StatPage : ContentPage
    {
        List<Subscription> subscriptions = new List<Subscription>();
        List<Graph> graph = new List<Graph>();
        int user_id = 0;
        string email = "";

        public StatPage(int id, string e)
        {
            InitializeComponent();

            user_id = id;
            email = e;

            DatePickerStart.Date = DateTime.Now;
            DatePickerEnd.Date = DateTime.Now;
            GetHistory();
        }

        private void DatePickerStart_DateSelected(object sender, DateChangedEventArgs e)
        {
            GetHistory();
        }

        private void DatePickerEnd_DateSelected(object sender, DateChangedEventArgs e)
        {
            GetHistory();
        }

        void GetHistory()
        {
            graph.Clear();

            using (ApplicationContext db = new ApplicationContext())
            {
                List<Subscriptions> sub = new List<Subscriptions>();
                sub = db.subscriptions.Where(x => x.start_date >= 
                    ((DateTime)DatePickerStart.Date).ToUniversalTime() 
                    && x.start_date <= ((DateTime)DatePickerEnd.Date).ToUniversalTime() && x.user_id == user_id).ToList();

                foreach (Subscriptions subscription in sub)
                {
                    Subscription localSub = new Subscription();
                    localSub.Name = db.services.Where(x => x.id == subscription.service_id).First().name;
                    localSub.Price = subscription.price.ToString();
                    localSub.Category = subscription.category;
                    subscriptions.Add(localSub);
                }
            }

            subscriptions.OrderBy(x => x.Category);

            while (subscriptions.Count > 0)
            {
                List<Subscription> auxSubscriptions = new List<Subscription>();
                string auxCategory = subscriptions[0].Category;
                foreach (Subscription sub in subscriptions.Where(x => x.Category == auxCategory))
                {
                    if(auxSubscriptions.Where(x => x.Name == sub.Name).Count() == 0)
                        auxSubscriptions.Add(sub);
                    else
                    {
                        auxSubscriptions.First(x => x.Name == sub.Name).Price = 
                            (double.Parse(sub.Price.Replace("р", "")) + double.Parse(auxSubscriptions.First(x => x.Name == sub.Name).Price.Replace("р", ""))).ToString();
                    }
                }
                subscriptions.RemoveAll(x => x.Category == auxCategory);
                FillGraphCollection(auxSubscriptions);

                RefreshGraphCollectionView();
            }
        }

        void FillGraphCollection(List<Subscription> subscriptions)
        {

            List<ChartDataItem> chartDataItem = new List<ChartDataItem>();
            foreach (Subscription sub in subscriptions)
            {
                ChartDataItem localChartDataItem = new ChartDataItem { Name = sub.Name, Score = int.Parse(sub.Price.Replace("р", "")) };
                chartDataItem.Add(localChartDataItem);
            }
            MyDrawable drawable = new MyDrawable { Data = chartDataItem };
            Graph localGraph = new Graph();
            localGraph.Category = subscriptions[0].Category;
            localGraph.Drawable = drawable;
            graph.Add(localGraph);

        }

        void RefreshGraphCollectionView()
        {
            graphCollecionView.ItemsSource = null;
            graphCollecionView.ItemsSource = graph;
        }
    }

}
