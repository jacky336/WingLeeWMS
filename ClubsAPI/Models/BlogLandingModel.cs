using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class BlogLandingModel
    {
        public string thumbnail_hk { get; set; }
        public string html_hk { get; set; }
        public string html_hk_en { get; set; }
        public string product { get; set; }
        public string theme { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string hashtag { get; set; }
        public int display_order { get; set; }
        public int view_no { get; set; }
        public int id { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public string trainer_name_hk { get; set; }
        public string trainer_name_hk_en { get; set; }
        public string trainer_img { get; set; }
        public bool allow_like { get; set; }
        public int total_like { get; set; }
        public string thumbnail_hk_en { get; set; }
        public string kv_hk { get; set; }
        public string kv_hk_en { get; set; }
    }
}