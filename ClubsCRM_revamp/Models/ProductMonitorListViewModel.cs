using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ClubsCRM.Model.Model.Table;

namespace WebApplication.Models
{
    
    public class ProductMonitorListViewModel
    {
        public List<ProductMonitorList> list_product { get; set; }
        public List<ProductMonitorWebType> list_web_type { get; set; }

        public List<BatchJobStatus> list_batch_job_status { get; set; }
    }


 
}