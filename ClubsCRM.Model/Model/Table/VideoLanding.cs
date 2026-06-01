using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("VideoLanding")]
    public class VideoLanding
    {
        [Key]
        public int id { get; set; }
        public string thumbnail_hk { get; set; }
        public string url_hk { get; set; }
        public string url_hk_en { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public string theme { get; set; }
        public string product { get; set; }
        public int display_order { get; set; }
        public short status { get; set; }
        public int created_by { get; set; }
        public string hashtag { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public short is_deleted { get; set; }
        public int view_no { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string html_hk { get; set; }
        public string html_hk_en { get; set; }
        public int type { get; set; }
        public string thumbnail_hk_en { get; set; }
    }
}
