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
    public class ListChannelViewModel
    {
        public string title { get; set; }
        public int status { get; set; }
        public List<SelectListItem> lst_status { get; set; }
        public List<ChannelViewModel> lst_channel { get; set; }
    }

    public class ChannelViewModel
    {
            public int id { get; set; }

            [Required(ErrorMessage = "Title (TC) is required")]
            public string title_tc { get; set; }

            [Required(ErrorMessage = "Title (EN) is required")]
            public string title_eng { get; set; }
            public string channel_type { get; set; }
            public string description_tc { get; set; }
            public string description_eng { get; set; }
            public short? status { get; set; }
            public int? sort_order { get; set; }
            public int? lastModifiedBy { get; set; }
            public DateTime? lastModifiedTime { get; set; }
            public string district { get; set; }
            public int next_id { get; set; }
            public int pre_id { get; set; }

    }
}