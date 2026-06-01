using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{

    [Table("OTPValidation")]
    [Serializable]
    public class OTPValidation
    {
        [Key]
        public int id { get; set; }
        public string email { get; set; }
        public string tel { get; set; }
        public string otp { get; set; }
        public string verifyType { get; set; }
        public DateTime record_datetime { get; set; }
        public string status { get; set; }
    }
}
