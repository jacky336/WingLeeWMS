using ClubsCRM.Model;
using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository
{
    public class dbContext : DbContext
    {
        public dbContext() : base("name=DefaultConnection")
        {
        }
        public System.Data.Entity.DbSet<systemUser> SystemUser { get; set; }
        public System.Data.Entity.DbSet<systemUserRole> SystemUserRole { get; set; }
        public System.Data.Entity.DbSet<CRMWorkshop> CRMWorkshop { get; set; }
        public System.Data.Entity.DbSet<CRMWorkshopDetail> CRMWorkshopDetail { get; set; }
        public System.Data.Entity.DbSet<CRMWorkshopEnrollment> CRMWorkshopEnrollment { get; set; }
        public System.Data.Entity.DbSet<location> Location { get; set; }
        public System.Data.Entity.DbSet<Event> Event { get; set; }
        public System.Data.Entity.DbSet<EventOfferList> EventOfferList { get; set; }
        public System.Data.Entity.DbSet<systemMenuModule> systemMenuModule { get; set; }
        public System.Data.Entity.DbSet<Role> UserRole { get; set; }
        public System.Data.Entity.DbSet<systemMenuSection> systemMenuSection { get; set; }
        public System.Data.Entity.DbSet<NPSSMSLog> NPS_SMS_Log { get; set; }
        public System.Data.Entity.DbSet<RSVP_Exclusive_Email> RSVP_Exclusive_Email { get; set; }
        public System.Data.Entity.DbSet<RSVP_TimeSlot_Log> RSVP_TimeSlot_Log { get; set; }
        public System.Data.Entity.DbSet<MysteryGiftGame2024_IMEI_LIST> MysteryGiftGame2024_imei_list { get; set; }
        public System.Data.Entity.DbSet<Email_TaskRecord> Email_TaskRecord { get; set; }
        public System.Data.Entity.DbSet<Email_Contacts> Email_Contacts { get; set; }
        public System.Data.Entity.DbSet<Testing_SendList> Testing_SendList { get; set; }
        public System.Data.Entity.DbSet<ProductMonitorList> EstoreData { get; set; }
        public System.Data.Entity.DbSet<ProductMonitorWebType> EstoreData_WebType { get; set; }
        public System.Data.Entity.DbSet<BatchJobStatus> Batch_Job_status { get; set; }
        public System.Data.Entity.DbSet<systemAccessRight> systemAccessRight { get; set; }
        public System.Data.Entity.DbSet<systemAccessType> systemAccessType { get; set; }
        public System.Data.Entity.DbSet<User> Users { get; set; }
        public System.Data.Entity.DbSet<UserProfile> UserProfile { get; set; }
        public System.Data.Entity.DbSet<LoginRecords> LoginRecords { get; set; }
        public System.Data.Entity.DbSet<GCDM_DataLog> GCDM_DataLog { get; set; }
        public System.Data.Entity.DbSet<HomeLanding> HomeLanding { get; set; }
        public System.Data.Entity.DbSet<VideoLanding> VideoLanding { get; set; }
        public System.Data.Entity.DbSet<BlogLanding> BlogLanding { get; set; }
        public System.Data.Entity.DbSet<Channel> Channel { get; set; }
        public System.Data.Entity.DbSet<SendLog> Sendlog { get; set; }
        public System.Data.Entity.DbSet<ProductRegistration> ProductRegistrations { get; set; }
        public System.Data.Entity.DbSet<RedeemItem> RedeemItem { get; set; }
        public System.Data.Entity.DbSet<RedeemRecord> RedeemRecord { get; set; }
        public System.Data.Entity.DbSet<PointHistory> PointHistory { get; set; }
        public System.Data.Entity.DbSet<php_ecoupon_code> CouponCode { get; set; }
        public System.Data.Entity.DbSet<OTPValidation> OTPValidation { get; set; }
        public System.Data.Entity.DbSet<RedeemItemType> RedeemItemType { get; set; }
        public System.Data.Entity.DbSet<OptionData> OptionData { get; set; }
        public System.Data.Entity.DbSet<LikeLog> LikeLog { get; set; }
        public System.Data.Entity.DbSet<CPTHK_Trainer> CTPHKTrainer { get; set; }
        public System.Data.Entity.DbSet<RegistrationApproveRecord> RegistrationApproveRecord { get; set; }
        public System.Data.Entity.DbSet<ClubsPointCycle> ClubsPointCycle { get; set; }
        public System.Data.Entity.DbSet<Clubs_Revamp_Code> ClubsRevampCode { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_account> SESPromotionAccount { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_campaign> SESPromotionCampaign { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_gift> SESPromotionGift { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_PromoCode> SESPromotionPromoCode { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_deviceModel> SESPromotionDeviceModel { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_account_location> SESPromotionAccountLocation { get; set; }
        public System.Data.Entity.DbSet<VideoBlogViewLog> VideoBlogViewLog { get; set; }
        public System.Data.Entity.DbSet<DigitalFormCampaign> DigitalFormCampaign { get; set; }
        public System.Data.Entity.DbSet<DigitalFormCampaignQuestion> DigitalFormCampaignQuestion { get; set; }
        public System.Data.Entity.DbSet<Clubs_Revamp_usedCode> Clubs_Revamp_usedCode { get; set; }
        public System.Data.Entity.DbSet<DigitalFormCustomer> DigitalFormCustomer { get; set; }
        public System.Data.Entity.DbSet<DigitalFormCustomerAnswer> DigitalFormCustomerAnswer { get; set; }
        public System.Data.Entity.DbSet<DigitalFormDeviceModel> DigitalFormDeviceModel { get; set; }
        public System.Data.Entity.DbSet<CE_Handraise_2026> CEHandraise2026 { get; set; }
        public System.Data.Entity.DbSet<ProductRegistrationRemarks> ProductRegistrationRemarks { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_customer_imei> OfferRedemptionCustomerImei { get; set; }
        public System.Data.Entity.DbSet<OfferRedemption_customer> OfferRedemptionCustomer { get; set; }
        public System.Data.Entity.DbSet<ProductModel> ProductModel { get; set; }
        public System.Data.Entity.DbSet<EdmContent> EdmContent { get; set; }
        public System.Data.Entity.DbSet<EdmCampaign> EdmCampaign { get; set; }
        public System.Data.Entity.DbSet<EdmFile> EdmFile { get; set; }
        public System.Data.Entity.DbSet<CMSUpdateLog> CMSUpdateLog { get; set; }
        public System.Data.Entity.DbSet<RejectReason> RejectReason { get; set; }
        public System.Data.Entity.DbSet<AIWorkshop_Code> AIWorkshop_Code { get; set; }
        public System.Data.Entity.DbSet<Product> Product { get; set; }
        public System.Data.Entity.DbSet<DeliveryAddress> DeliveryAddress { get; set; }
        public System.Data.Entity.DbSet<WarehouseLocation> WarehouseLocation { get; set; }

    }
}

