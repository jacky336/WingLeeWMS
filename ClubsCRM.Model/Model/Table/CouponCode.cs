using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("Clubs_Revamp_Code")]
    public class Clubs_Revamp_Code
    {
        [Key]
        public int id { get; set; }
        public string sua_id { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public int status { get; set; }
        public DateTime? record_datetime { get; set; }
        public int email_isSend { get; set; }
        public int sms_isSend { get; set; }

    }

    [Table("Clubs_revamp_usedCode")]
    public class Clubs_Revamp_usedCode
    {
        [Key]
        public int id { get; set; }
        public string code { get; set; }
    }



    [Table("AIWorkshop_Code")]
    public class AIWorkshop_Code
    {
        [Key]
        public int id { get; set; }
        public int? p_id { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public int status { get; set; }
    }


    public class CodeReminderModel
    {
        public string Code { get; set; }
        public string sua_id { get; set; }
        public string email { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string phoneNumber { get; set; }
        public string default_language { get; set; }
    }
}
