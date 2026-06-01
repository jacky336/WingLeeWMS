using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class SESPromotionUserListViewModel
    {
        public int location_id { get; set; }
        public string staff_id { get; set; }
        public string staff_name { get; set; }
        public int status { get; set; }
        public List<location> lst_location { get; set; }
        public List<SESPromotionUserModel> lst_promotion_account { get; set; }
    }

    public class SESPromotionUserModel
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Please enter Staff ID")]
        public string staff_id { get; set; }


        [Required(ErrorMessage = "Please enter Staff Name")]
        public string staff_name { get; set; }
        public string location_name { get; set; }
        public int location_id { get; set; }

        [Required(ErrorMessage = "Please select location")]
        public string[] arr_location { get; set; }

        [Required]
        public string password { get; set; }
        public string confirm_Password { get; set; }
        public int status { get; set; }
        public List<location> lst_location { get; set; }
    }



    public class SESPromotionCampaignListViewModel
    {
        public string campaign_name { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public int status { get; set; }
        public List<OfferRedemption_campaign> lst_offer_campaign { get; set; }
        public List<OfferRedemption_gift> lst_offer_list { get; set; }
    }

    public class SESPromotionCampaignUpdateModel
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
        public bool purchasre_date_isManda { get; set; }
        public bool invoice_no_isManda { get; set; }
        public bool price_isManda { get; set; }
        public bool phone_isManda { get; set; }
        public bool email_isManda { get; set; }
        public bool promo_code_isManda { get; set; }
        public bool pii_isManda { get; set; }
        public bool is_allproducts { get; set; }
        public bool preorder_no_isManda { get; set; }
        public string product_type { get; set; }
        public List<ProductModelType> lst_device_model { get; set; }
        public List<OfferRedemption_deviceModel> selected_device_model { get; set; }
        public int createdBy { get; set; }
        public DateTime createdDateTime { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedDateTime { get; set; }
        public int? deletedBy { get; set; }
        public DateTime? deletedDateTime { get; set; }
        public int is_deleted { get; set; }
        public List<OfferRedemption_gift> lst_offer_gift { get; set; }
        //public List<OfferRedemption_deviceModel> lst_device_model { get; set; }
    }

    public class SESCustomerViewModel
    {
        public int campaign_id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string imei { get; set; }
        public string invoice_no { get; set; }
        public List<OfferRedemption_campaign> lst_offer_campaign { get; set; }
        public List<SESPromotionCustomerList> lst_customer { get; set; }
    }

    public class SESCustomerDetailViewModel
    {
        public SESPromotionCustomerList ses_customer { get; set; }
        public List<OfferRedemption_customer_imei> lst_imei { get; set; }
        public List<SESPromotionCustomerGift> lst_gift { get; set; }
    }


    public class SESPromotionImportViewModel
    {
        public int? campaign_id { get; set; }
        public List<OfferRedemption_campaign> lst_offer_campaign { get; set; }
    }



    public class SESPromotiohGiftModel
    {
        public int id { get; set; }
        public int campaign_id { get; set; }

        [Required(ErrorMessage = "Please enter Campaign Name")]
        public string giftName { get; set; }

        [Required(ErrorMessage = "Please enter Start Date")]
        public DateTime startDate { get; set; }

        [Required(ErrorMessage = "Please enter End Date")]
        public DateTime endDate { get; set; }
        public int status { get; set; }
        public int createdBy { get; set; }
        public HttpPostedFile giftImg { get; set; }
        public string img_src { get; set; }
        public DateTime createdDateTime { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedDateTime { get; set; }
        public int? deletedBy { get; set; }
        public DateTime? deletedDateTime { get; set; }
        public int is_deleted { get; set; }
    }


    public class ProductModelType
    {
        public int id { get; set; }
        public string product_type { get; set; }
        public List<ProductModel> lst_product_model { get; set; }
    }
}