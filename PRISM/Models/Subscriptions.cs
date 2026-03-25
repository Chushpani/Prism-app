using System;
using System.Collections.Generic;
using System.Text;

namespace PRISM.Models
{
    public class Subscriptions
    {
        public int id { get; set; }
        public int service_id { get; set; }
        public double price { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public int user_id { get; set; }
        public int clicks { get; set; }
        public string category { get; set; }
    }
}
