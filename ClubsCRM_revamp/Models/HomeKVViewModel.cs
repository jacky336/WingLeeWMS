using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Models
{
    public class HomeKVListViewModel
    {
        public string desc { get; set; }
        public string status { get; set; }
        public List<SelectListItem> lstStatus { get; set; }
        public List<HomeKVViewModel> lstHomeKV { get; set; }
    }

    public class HomeKVViewModel
    {
        public int id { get; set; }

        public HttpPostedFileBase desktop_img_hk { get; set; }
        public HttpPostedFileBase desktop_img_hk_en { get; set; }
        public HttpPostedFileBase mobile_hk { get; set; }
        public HttpPostedFileBase mobile_hk_en { get; set; }
        public string desktop_img_hk_src { get; set; }
        public string desktop_img_hk_en_src { get; set; }
        public string mobile_hk_src { get; set; }
        public string mobile_hk_en_src { get; set; }
        public string url_hk { get; set; }
        public string url_hk_en { get; set; }
        public string desc_hk_en { get; set; }
        public string desc_hk { get; set; }
        public short status { get; set; }
        public int pre_id { get; set; }
        public int next_id { get; set; }

    }
}