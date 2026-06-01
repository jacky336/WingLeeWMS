using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{

    [Table("SystemMenuSection")]
    [Serializable]
    public class systemMenuSection
    {
        public int id { get; set; }
        [Required]
        public string section_name { get; set; }
        [Required]
        public int display_order { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public int is_deleted { get; set; }
    }


    [Table("SystemMenuModule")]
    [Serializable]
    public class systemMenuModule
    {
        public int id { get; set; }
        [Required]
        public int section_id { get; set; }
        [Required]
        public string module_name { get; set; }
        [Required]
        public string controller_prefix { get; set; }
        [Required]
        public string url { get; set; }
        public int display_order { get; set; }
        public int type { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public int is_deleted { get; set; }
    }




    [Table("systemAccessRight")]
    [Serializable]
    public class systemAccessRight
    {
        public int id { get; set; }
        public int role_id { get; set; }
        public int module_id { get; set; }
        public int access_type { get; set; }
   
    }

    [Table("systemAccessType")]
    [Serializable]
    public class systemAccessType
    {
        [Key]
        public int id { get; set; }
        public string type { get; set; }
        public int value { get; set; }

    }

    [Serializable]
    public class systemAccessMenu
    {
        public int access_type { get; set; }
        [Required]
        public string section_name { get; set; }
        [Required]
        public string module_name { get; set; }
        [Required]
        public string controller_prefix { get; set; }
        [Required]
        public string url { get; set; }
    }
}
