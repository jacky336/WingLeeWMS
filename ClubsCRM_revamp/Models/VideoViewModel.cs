using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Models
{
    public class VideoViewModel
    {
        public int id { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public short status { get; set; }
        public int type { get; set; }
        public int view_no { get; set; }
    }

    public class VideoListViewModel
    {
        public string title { get; set; }
        public string status { get; set; }
        public int type { get; set; }
        public List<VideoViewModel> lstVideo { get; set; }
        public List<SelectListItem> lstPublishType { get; set; }
        public List<SelectListItem> lstStatus { get; set; }
    }

    public class VideoLandingModel
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Title (TC) is required")]
        public string title_hk { get; set; }

        [Required(ErrorMessage = "Title (EN) is required")]
        public string title_hk_en { get; set; }

        [Required(ErrorMessage = "Video URL (TC) is required")]
        public string url_hk { get; set; }

        [Required(ErrorMessage = "Video URL (EN) is required")]
        public string url_hk_en { get; set; }

        [Required(ErrorMessage = "Thumbnail (TC) is required")]
        public HttpPostedFileBase thumbnail_hk { get; set; }
        public string thumbnail_hk_src { get; set; }

        [Required(ErrorMessage = "Thumbnail (EN) is required")]
        public HttpPostedFileBase thumbnail_hk_en { get; set; }
        public string thumbnail_hk_en_src { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public int display_order { get; set; }
        public string status { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int updated_by { get; set; }
        public DateTime udpated_datetime { get; set; }
        public int deleted_by { get; set; }
        public DateTime deleted_datetime { get; set; }
        public int is_deleted { get; set; }
        public string hashtag { get; set; }
        public List<string> selected_video_theme { get; set; }
        public List<SelectListItem> video_theme_items { get; set; }
        public List<string> selected_video_product { get; set; }
        public List<SelectListItem> video_product_items { get; set; }
        public int view_no { get; set; }        
        public string html_hk { get; set; }
        public string html_hk_en { get; set; }
        public string type { get; set; }

    }

}