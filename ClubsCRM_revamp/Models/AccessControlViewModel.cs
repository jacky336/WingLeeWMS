using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Models
{
    public class ModuleListViewModel
    {
        public int module_id { get; set; }
        public int pre_id { get; set; }
        public int next_id { get; set; }
        public List<systemMenuSection> lstSection { get; set; }
        public List<ModuleViewModel> lstModule { get; set; }
    }

    public class ModuleViewModel
    {
        public int id { get; set; }
        public int section_id { get; set; }
        public string section_name { get; set; }
        [Required]
        public string module_name { get; set; }
        [Required]
        public string controller_prefix { get; set; }
        [Required]
        public string url { get; set; }
        public int[] type { get; set; }
        public List<systemMenuSection> lstSection { get; set; }
        public List<systemAccessType> lstAccessType { get; set; }
    }


    public class SectionListViewModel
    {
        public int pre_id { get; set; }
        public int next_id { get; set; }
        public List<systemMenuSection> lstMenuSection { get; set; }
    }
}