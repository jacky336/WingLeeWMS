using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("Batch_Job_status")]
    public class BatchJobStatus
    {
        [Key]
        public int id { get; set; }
        public string batch_job_code { get; set; }
        public string fail_count { get; set; }
        public string job_status { get; set; }
        public DateTime? last_job_date { get; set; }
    }

}
