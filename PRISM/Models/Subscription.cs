using System;
using System.Collections.Generic;
using System.Text;

namespace PRISM.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string DateStart { get; set; } = "";
        public string DateEnd { get; set; } = "";
        public string Price { get; set; } = "";
        public string Category { get; set; } = "";
        public int Used { get; set; }
        public Visibility CounterVis { get; set; } = Visibility.Hidden;
        public Visibility EditVis { get; set; } = Visibility.Hidden;
        public Visibility DeleteVis { get; set; } = Visibility.Hidden;
    }
}
