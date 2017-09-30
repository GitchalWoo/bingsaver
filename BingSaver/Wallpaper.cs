using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingSaver
{
    public class Wallpaper
    {
        public int id { get; set; }
        public string url { get; set; }
        public string query { get; set; }
        public string date { get; set; }
        public string category { get; set; }
        public string copyright { get; set; }
        public int width { get; set; }
        public int height { get; set; }
        public string thumbnail { get; set; }
        public object orgpage { get; set; }
        public object author { get; set; }
        public object authorlink { get; set; }
        public object licenselink { get; set; }
        public object title { get; set; }
        public object license { get; set; }
        public object thnwidth { get; set; }
        public object thnheight { get; set; }
        public string checksum { get; set; }
    }
}
