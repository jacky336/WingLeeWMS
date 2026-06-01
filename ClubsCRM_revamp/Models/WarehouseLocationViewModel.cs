using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class ListWarehouseLocationViewModel
    {
        public string location_code { get; set; }
        public List<WarehouseLocation> lst_location { get; set; }
    }
}