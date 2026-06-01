using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{

    public class TestingSendListViewModel
    {
        
        public string name { get; set; }
        public string contact { get; set; }
        public int type { get; set; }
        public List<Testing_SendList> sendViewModels { get; set; }

    }

    public class TestingSendViewModel
    {
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        public string contact { get; set; }
        public int type { get; set; }

    }


}