using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("Product")]
    public class Product
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Title (TC) is required")]
        public string ProductCode { get; set; }

        [Required(ErrorMessage = "Title (TC) is required")]
        public string ProductNameTC { get; set; }

        [Required(ErrorMessage = "Title (EN) is required")]
        public string ProductNameEN { get; set; }
        public string DescTC { get; set; }
        public string DescEN { get; set; }
        public string Barcode { get; set; }
        public string Country { get; set; }
        public int BatchControl { get; set; }
        public string Unit { get; set; }
        public string Category { get; set; }
        public decimal? Cost { get; set; }
        public decimal? Price { get; set; }
        public string PackageDescTC { get; set; }
        public string PackageDescEN { get; set; }
        public int? InboxQty { get; set; }
        public int? OutboxQty { get; set; }
        public int? CartonQty { get; set; }
        public int? PalletQty { get; set; }
        public int? SmallestQty { get; set; }
        public decimal? UnitLength { get; set; }
        public decimal? UnitWidth { get; set; }
        public decimal? UnitHeight { get; set; }
        public decimal? OuterLength { get; set; }
        public decimal? OuterWidth { get; set; }
        public decimal? OuterHeight { get; set; }
        public decimal? NetWeight { get; set; }
        public decimal? GrossWeight { get; set; }
        public string COO { get; set; }
        public int isMFG { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string RemarksTC { get; set; }
        public string RemarksEN { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public int isDeleted { get; set; }

    }
}
