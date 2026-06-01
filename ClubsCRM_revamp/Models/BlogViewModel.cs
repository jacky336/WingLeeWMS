using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Models
{
    public class BlogViewModel
    {
        public int id { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public short status { get; set; }
        public int view_no { get; set; }
    }


    public class BlogPreview
    {
        public string html { get; set; }
    }

    public class BlogListViewModel
    {
        public string title { get; set; }
        public string status { get; set; }
        public List<BlogViewModel> lstBlog { get; set; }
        public List<SelectListItem> lstStatus { get; set; }
    }

    public class BlogLandingModel
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string title_hk { get; set; }
        [Required]
        public string title_hk_en { get; set; }
        [Required]
        public HttpPostedFileBase thumbnail_hk { get; set; }
        public string thumbnail_hk_src { get; set; }
        public HttpPostedFileBase thumbnail_hk_en { get; set; }
        public string thumbnail_hk_en_src { get; set; }
        public HttpPostedFileBase kv_hk { get; set; }
        public string kv_hk_src { get; set; }
        public HttpPostedFileBase kv_hk_en { get; set; }
        public string kv_hk_en_src { get; set; }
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
        public List<string> selected_blog_theme { get; set; }
        public List<SelectListItem> blog_theme_items { get; set; }
        public List<string> selected_blog_product { get; set; }
        public List<SelectListItem> blog_product_items { get; set; }
        public int view_no { get; set; }
        public string html_hk { get; set; }
        public string html_hk_en { get; set; }
        public HttpPostedFileBase blog_img { get; set; }
        public string blog_img_src { get; set; }
        public string selected_trainer_id { get; set; }
        public List<SelectListItem> blog_trainers { get; set; }
        public string keywords_tc { get; set; }
        public string keywords_en { get; set; }
    }

}