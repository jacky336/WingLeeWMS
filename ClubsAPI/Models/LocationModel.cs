using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class LocationModel
    {
        public int location_id { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string address_hk { get; set; }
        public string address_hk_en { get; set; }
        public string google_url_hk { get; set; }
        public string google_url_hk_en { get; set; }

    }
}