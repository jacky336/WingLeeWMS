using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ClubsCRM.Model.Model.Table
{
    [Table("NPS_SMS_Log")]
            public class NPSSMSLog
            {
                [Key]
                public int id { get; set; }

                public string objectId { get; set; }
                public string custName { get; set; }
                public string mobileNo { get; set; }
                public string email { get; set; }
                public string survUrl { get; set; }
                public string sendResult { get; set; }
                public short updateStatus { get; set; }
                public DateTime record_datetime { get; set; }
                public short is_send { get; set; }
            }
}
