using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
        [Table("Email_TaskRecord")]
        public class Email_TaskRecord
        {
            [Key]
            public Guid id { get; set; }
            public string Title { get; set; }
            public DateTime? RecordDatetime { get; set; }
            public int? TelCount { get; set; }
            public int? IsSend { get; set; }
            public int? SendIsSuccessCount { get; set; }
            public DateTime? SendDatetime { get; set; }
            public string ExcelName { get; set; }
            public string ExcelUrl { get; set; }
            public string HtmlTcName { get; set; }
            public string Htmlurl { get; set; }
            public string HtmlEngName { get; set; }
            public string HtmlEnglurl { get; set; }
            public int? lastModifiedBy { get; set; }
            public string Title_eng { get; set; }
        }


        [Table("Email_Contacts")]
        public class Email_Contacts
        {
            [Key]
            public int Id { get; set; }
            public string TId { get; set; }
            public string Surname { get; set; }
            public string Sex { get; set; }
            public string Language { get; set; }
            public string Email { get; set; }
            public string Code { get; set; }
            public DateTime? RecordDatetime { get; set; }
            public string F1 { get; set; }
            public string F2 { get; set; }
            public string F3 { get; set; }
            public string F4 { get; set; }
            public string F5 { get; set; }
            public string F6 { get; set; }
            public string F7 { get; set; }
            public string F8 { get; set; }
            public string F9 { get; set; }
            public string F10 { get; set; }
            //public byte isSend { get; set; }
        }

}
