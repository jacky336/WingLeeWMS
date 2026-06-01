using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class EmailTaskViewModel
    {
        [Required]
        public string subject_tc { get; set; }
        [Required]
        public string subject_en { get; set; }
        [Required]
        public HttpPostedFileBase html_tc { get; set; }
        [Required]
        public HttpPostedFileBase html_en { get; set; }
        [Required]
        public HttpPostedFileBase email_list { get; set; }
        public List<Email_TaskRecord> email_task_list { get; set; }
    }

}