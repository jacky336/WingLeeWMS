using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("DeliveryAddress")]
    public class DeliveryAddress
    {
        [Key]
        public int id { get; set; }
        public string Company { get; set; }
        public string InvContact { get; set; }
        public string InvAddress { get; set; }
        public string InvRegion { get; set; }
        public string InvTelCode { get; set; }
        public string InvTel { get; set; }
        public string InvFaxCode { get; set; }
        public string InvFax { get; set; }
        public string DelContact { get; set; }
        public string DelAddress { get; set; }
        public string DelRoute { get; set; }
        public string DelTelCode { get; set; }
        public string DelTel { get; set; }
        public string DelFaxCode { get; set; }
        public string DelFax { get; set; }
        public string Remarks { get; set; }
        public string ApprovalLvl { get; set; }
        public string Approver1 { get; set; }
        public string Approver2 { get; set; }
        public string Approver3 { get; set; }
        public string Approver4 { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public int isDeleted { get; set; }

    }
}
