using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("EdmContent")]
    public class EdmContent
    {
        [Key]
        public string id { get; set; }
        public string projectName { get; set; }
        public string imageFolder { get; set; }
        public string data { get; set; }
        public short status { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public short is_deleted { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
    }


    [Table("edmcampaign")]
    public class EdmCampaign
    {
        [Key]
        public int id { get; set; }
        public string Title { get; set; }
        public string Device { get; set; }
        public string FolderName { get; set; }
        public string Lang { get; set; }
        public int? Type { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public byte IsDeleted { get; set; }
    }

    [Table("edmfile")]
    public class EdmFile
    {
        [Key]
        public int id { get; set; }
        public int EdmCampaignId { get; set; }
        public string FIleName { get; set; }
        public string Dimensions { get; set; }
        public string Size { get; set; }
        public string Type { get; set; }
        public int UploadedBy { get; set; }
        public DateTime UploadedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public byte IsDeleted { get; set; }
    }
}
