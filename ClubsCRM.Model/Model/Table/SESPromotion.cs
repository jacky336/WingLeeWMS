using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("OfferRedemption_account")]
    public class OfferRedemption_account
    {
        [Key]
        public int id { get; set; }
        public string staff_id { get; set; }
        public string password { get; set; }
        public string staff_name { get; set; }
        public int status { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public short is_deleted { get; set; }
    }

    [Table("OfferRedemption_account_location")]
    public class OfferRedemption_account_location
    {
        [Key]
        public int id { get; set; }
        public int location_id { get; set; }
        public int staff_id { get; set; }
    }


    [Table("OfferRedemption_campaign")]
    public class OfferRedemption_campaign
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Please enter Campaign Name")]
        public string campaignName { get; set; }

        [Required(ErrorMessage = "Please enter Start Date")]
        public DateTime startDate { get; set; }

        [Required(ErrorMessage = "Please enter End Date")]
        public DateTime endDate { get; set; }
        public int status { get; set; }
        public bool is_preorder_code { get; set; }
        public bool pii_isManda { get; set; }
        public bool promoCode_isManda { get; set; }
        public bool is_allproducts { get; set; }
        public bool purchaseDate_isManda { get; set; }
        public bool invoiceNumber_isManda { get; set; }
        public bool price_isManda { get; set; }
        public bool phone_isManda { get; set; }
        public bool email_isManda { get; set; }
        public bool preorder_no_isManda { get; set; }
        public int createdBy { get; set; }
        public DateTime createdDateTime { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedDateTime { get; set; }
        public int? deletedBy { get; set; }
        public DateTime? deletedDateTime { get; set; }
        public int is_deleted { get; set; }
    }


    [Table("OfferRedemption_gift")]
    public class OfferRedemption_gift
    {
        [Key]
        public int id { get; set; }
        public int campaign_id { get; set; }

        [Required(ErrorMessage = "Please enter Campaign Name")]
        public string giftName { get; set; }

        [Required(ErrorMessage = "Please enter Start Date")]
        public DateTime startDate { get; set; }

        [Required(ErrorMessage = "Please enter End Date")]
        public DateTime endDate { get; set; }
        public int status { get; set; }
        public int giftQuota { get; set; }
        public bool is_ce_product { get; set; }
        public int createdBy { get; set; }
        public string img { get; set; }
        public DateTime createdDateTime { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedDateTime { get; set; }
        public int? deletedBy { get; set; }
        public DateTime? deletedDateTime { get; set; }
        public int is_deleted { get; set; }
    }



    [Table("OfferRedemption_customer")]
    public class OfferRedemption_customer
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string invoiceNo { get; set; }
        public DateTime? purchaseDate { get; set; }
        public int campaign_id { get; set; }
        public string PromoCode { get; set; }
        public string image1 { get; set; }
        public string image2 { get; set; }
        public int staff_id { get; set; }
        public double price { get; set; }
        public DateTime createdDateTime { get; set; }
        public string sua_id { get; set; }
        public int is_deleted { get; set; }
        public int? deletedBy { get; set; }
        public DateTime? deletedDateTime { get; set; }
    }


    [Serializable]
    public class SESPromotionCustomerList
    {
        public int id { get; set; }
        public string name { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string invoiceNo { get; set; }
        public DateTime? purchaseDate { get; set; }
        public string imei { get; set; }
        public string deviceModel { get; set; }
        public string PromoCode { get; set; }

        public string PreOrderNo { get; set; }
        public string modelName { get; set; }
        public string campaignName { get; set; }
        public string title_tc { get; set; }
        public DateTime createdDateTime { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedName { get; set; }
        public string image1 { get; set; }
        public string image2 { get; set; }
        public string image3 { get; set; }
        public double? price { get; set; }
    }


    [Serializable]
    public class SESPromotionCustomerGiftDetail
    {
        public int? pickUPStatus { get; set; }
        public DateTime? pickUpDate { get; set; }
        public string lastModifiedBy { get; set; }
        public string lastModifiedName { get; set; }
        public string remarks { get; set; }
        public DateTime? lastModifiedDateTime { get; set; }
    }


    [Serializable]
    public class SESPromotionCustomerGift
    {
        public string giftName { get; set; }
        public int pickupStatus { get; set; }
        public DateTime? pickupDate { get; set; }
        public string remarks { get; set; }
    }

    [Serializable]
    public class SESPromotionJoinClubs
    {
        public string sua_id { get; set; }
        public string staff_name { get; set; }
        public string staff_id { get; set; }
        public string title_tc { get; set; }
    }


    [Table("OfferRedemption_deviceModel")]
    public class OfferRedemption_deviceModel
    {
        public int id { get; set; }
        public string model_code { get; set; }
        public int campaign_id { get; set; }
        public int status { get; set; }
        public int createdBy { get; set; }
        public DateTime createdDateTime { get; set; }
    }


    [Table("OfferRedemption_PromoCode")]
    public class OfferRedemption_PromoCode
    {
        public int id { get; set; }
        public string code { get; set; }
        public int campaign_id { get; set; }
        public int status { get; set; }
        public int createdBy { get; set; }
        public DateTime createdDateTime { get; set; }
    }

    [Table("OfferRedemption_customer_imei")]
    public class OfferRedemption_customer_imei
    {
        [Key]
        public int id { get; set; }
        public int customer_id { get; set; }
        public int campaign_id { get; set; }
        public string imei { get; set; }
        public string deviceModel { get; set; }
        public string modelName { get; set; }
        public string product_id { get; set; }
        public double price { get; set; }
        public int is_pointgain { get; set; }
        public bool is_deleted { get; set; }
        public int? deletedBy { get; set; }
        public DateTime? deletedDateTime { get; set; }
    }

    [Table("ProductModel")]
    public class ProductModel
    {
        [Key]
        public int id { get; set; }
        public string model_code { get; set; }
        public string model_name { get; set; }
        public string model_type { get; set; }
        public string model_series { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
    }
}

