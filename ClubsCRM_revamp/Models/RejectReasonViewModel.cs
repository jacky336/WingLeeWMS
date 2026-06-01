using System;
using System.Collections.Generic;
using ClubsCRM.Model.Model.Table;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class RejectReasonViewModel
    {
        public string name { get; set; }
        public List<RejectReason> lst_reason { get; set; }
    }
}