using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("EstoreData")]
    public class ProductMonitorList
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string ProductCode { get; set; }
        public string ProductType { get; set; }
        public string ProductCategory { get; set; }
        public string StockStatus { get; set; }
        public string StockStatusDisplay { get; set; }
        public string SalesStatus { get; set; }
        public decimal? Price { get; set; }
        public decimal? PromotionPrice { get; set; }
        public string ReserveNowButton { get; set; }
        public string PreOrderFlag { get; set; }
        public string StockLevel { get; set; }
        public string ShippingETA { get; set; }
        public string ShippingETA_en { get; set; }
        public int Is_updating { get; set; }
        public DateTime? LastUpdateDatetime { get; set; }
        public int WebType { get; set; }
        public int IsKeyProduct { get; set; }
        public int isDeleted { get; set; }
        public int? DeletedBy { get; set; }
    }


    [Table("EstoreData_WebType")]
    public class ProductMonitorWebType
    {
        [Key]
        public int id { get; set; }
        public string WebType { get; set; }
        public string Api_tc { get; set; }
        public string Api_en { get; set; }
    }
}
