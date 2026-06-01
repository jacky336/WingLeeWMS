using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class LocationViewModel
    {
        public string type { get; set; }
        public int status { get; set; }
        public List<location> lst_location { get; set; }
    }
}