using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class VideoLandingModel
    {
        public string thumbnail_hk { get; set; }
        public string url_hk { get; set; }
        public string url_hk_en { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string hashtag { get; set; }
        public int display_order { get; set; }
        public string product { get; set; }
        public string theme { get; set; }
        public int view_no { get; set; }
        public int id { get; set; }
        public string html_hk { get; set; }
        public string html_hk_en { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public string thumbnail_hk_en { get; set; }
    }
}