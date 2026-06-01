using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("HomeLanding")]
    public class HomeLanding
    {
        [Key]
        public int id { get; set; }
        public string desktop_img_hk { get; set; }
        public string desktop_img_hk_en { get; set; }
        public string mobile_hk { get; set; }
        public string mobile_hk_en { get; set; }
        public string url_hk { get; set; }
        public string url_hk_en { get; set; }
        public int join_btn { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public int display_order { get; set; }
        public short status { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public short is_deleted { get; set; }

    }

    public class req_ArticleViewAndLike
    {
        public int id { get; set; }
        public string article_type { get; set; }

        public string sua_id { get; set; }
    }

}
