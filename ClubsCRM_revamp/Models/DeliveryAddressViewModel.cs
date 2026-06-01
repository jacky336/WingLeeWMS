using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Models
{
    public class ListDeliveryAddressViewModel
    {
        public string filter_data { get; set; }
        public List<DeliveryAddress> lst_address { get; set; }
    }

    public class DeliveryAddressOption
    {
        public string Value { get; set; }
        public string Text { get; set; }
    }

}