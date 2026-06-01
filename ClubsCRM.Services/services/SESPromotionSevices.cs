using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;

namespace ClubsCRM.Services
{
    public class SESPromotionSevices
    {
        private SESPromotionRepository _repository;

        public SESPromotionSevices()
        {
            this._repository = new SESPromotionRepository();
        }

        /// <summary>
        /// 添加會員
        /// </summary>
        /// <param name="pMember">IMembers实例</param>
        /// <returns></returns>
        public List<OfferRedemption_account> SearchSESPromotionAccount(int status, string staff_id, string staff_name)
        {          
            try
            {
                List<OfferRedemption_account> lst_promotion_account = _repository.SearchSESPromotionAccount(status, staff_id, staff_name);
                return lst_promotion_account;
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public int SESPromotionUserCreate(OfferRedemption_account ses_promotion_account)
        {
            int result = 0;
            result = _repository.SESPromotionUserCreate(ses_promotion_account);
            return result;
        }


        public List<OfferRedemption_account_location> GetSESPromotionAccountLocationByStaffId(int staff_id)
        {
            return _repository.GetSESPromotionAccountLocationByStaffId(staff_id);
        }

        public int SESPromotionAccountLocationCreate(OfferRedemption_account_location account_location)
        {
            int result = 0;
            result = _repository.SESPromotionAccountLocationCreate(account_location);
            return result;
        }


        public bool SESPromotionAccountLocationDelete(int staff_id)
        {
            return _repository.SESPromotionAccountLocationDelete(staff_id);
        }



        public bool SESPromotionUserUpdate(OfferRedemption_account ses_promotion_account)
        {
            bool result = false;
            try
            {
                result = _repository.SESPromotionUserUpdate(ses_promotion_account);

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }


        public bool SESPromotionUserDelete(OfferRedemption_account ses_promotion_account)
        {
            bool result = false;
            try
            {
                result = _repository.SESPromotionUserDelete(ses_promotion_account);

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }

        public OfferRedemption_account GetSESPromotionUserById(int id)
        {

            try
            {
                return _repository.GetSESPromotionUserById(id);

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool CheckDuplicateStaff(string staff_id)
        {

            try
            {
                return _repository.CheckDuplicateStaff(staff_id);

            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public List<OfferRedemption_campaign> SearchSESPromotionCampaign(int status, string campaign_name, DateTime? start_date, DateTime? end_date)
        {
            try
            {
                List<OfferRedemption_campaign> lst_promotion_campaign = _repository.SearchSESPromotionCampaign(status, campaign_name, start_date, end_date);
                return lst_promotion_campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<OfferRedemption_campaign> GetSESPromotionCampaign()
        {
            try
            {
                List<OfferRedemption_campaign> lst_promotion_campaign = _repository.GetSESPromtionCampaign();
                return lst_promotion_campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<SESPromotionJoinClubs> GetSESPromotionJoinClubsInfo()
        {
            return _repository.GetSESPromotionJoinClubsInfo();
        }

        public int SESPromotionCampaignCreate(OfferRedemption_campaign ses_promotion_campaign)
        {
            int result = 0;
            result = _repository.SESPromotionCampaignCreate(ses_promotion_campaign);
            return result;
        }


        public OfferRedemption_campaign GetSESPromotionCampaignById(int id)
        {

            try
            {
                return _repository.GetSESPromotionCampaignById(id);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool SESPromotionCampaignUpdate(OfferRedemption_campaign ses_promotion_campaign)
        {
            bool result = false;
            try
            {
                result = _repository.SESPromotionCampaignUpdate(ses_promotion_campaign);

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }


        public bool SESPromotionCustomerDelete(OfferRedemption_customer customer)
        {
            bool result = false;
            try
            {
                result = _repository.SESPromotionCustomerDelete(customer);

                //if(result)
                //{
                    List<OfferRedemption_customer_imei> lst_imei = _repository.GetCustomerImeiByCustomerId(customer.id);

                    foreach(OfferRedemption_customer_imei imei in lst_imei)
                    {
                        _repository.SESPromotionCustomerImeiDelete(imei.id, customer.deletedBy.Value);
                    }
                //}

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }


        public List<OfferRedemption_gift> GetSESPromotionGiftByCampaignId(int campaign_id)
        {

            return _repository.GetSESPromotionGiftByCampaignId(campaign_id);
        }


        public List<SESPromotionCustomerGiftDetail> GetSESCustomerGiftDetail(int campaign_id,int customer_id)
        {

            return _repository.GetSESCustomerGiftDetail(campaign_id, customer_id);
        }

        public int SESPromotionGiftCreate(OfferRedemption_gift ses_promotion_gift)
        {
            int result = 0;
            result = _repository.SESPromotionGiftCreate(ses_promotion_gift);
            return result;
        }


        public OfferRedemption_gift GetSESPromotionGiftById(int id)
        {

            try
            {
                return _repository.GetSESPromotionGiftById(id);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool SESPromotionGiftUpdate(OfferRedemption_gift ses_promotion_gift)
        {
            bool result = false;
            try
            {
                result = _repository.SESPromotionGiftUpdate(ses_promotion_gift);

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }


        public bool SESPromotionGiftDelete(OfferRedemption_gift ses_promotion_gift)
        {
            bool result = false;
            try
            {
                result = _repository.SESPromotionGiftDelete(ses_promotion_gift);

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }

        public List<SESPromotionCustomerList> GetSESCustomerList (string email, string phone, string name, string imei, int campaign_id, string invoice_no)
        {
            try
            {
                return _repository.GetSESCustomerList(email, phone, name, imei, campaign_id, invoice_no);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<SESPromotionCustomerList> GetSESCustomerListDetail(int campaign_id)
        {
            try
            {
                return _repository.GetSESCustomerListDetail(campaign_id);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public SESPromotionCustomerList GetSESCustomerById(int id)
        {
            try
            {
                return _repository.GetSESCustomerById(id);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public OfferRedemption_customer GetSESCustomerByRecordId(int id)
        {
            try
            {
                return _repository.GetSESCustomerByRecordId(id);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<SESPromotionCustomerGift> GetSESCustomerGiftById(int id)
        {
            try
            {
                return _repository.GetSESCustomerGiftById(id);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<OfferRedemption_deviceModel> GetDeviceModelByCampaignId(int campaign_id)
        {

            return _repository.GetDeviceModelByCampaign(campaign_id);
        }

        public bool SESPromotionRemoveDeviceModel(int campaign_id)
        {
            return _repository.SESPromotionRemoveDeviceModel(campaign_id);

        }



        public List<OfferRedemption_customer> GetCustomerBySuaIdWithinTwoMonths(string sua_id)
        {
            try
            {
                DateTime TwoMonthBefore = DateTime.Now.AddDays(-60);
                List<OfferRedemption_customer> lst_customer = _repository.GetCustomerBySuaId(sua_id);
                lst_customer = lst_customer.Where(c => c.createdDateTime >= TwoMonthBefore).ToList();
                return lst_customer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool InsertDeviceModel(List<OfferRedemption_deviceModel> lst_deviceModel,int campaign_id)
        {
            //bool remove = _repository.SESPromotionRemoveDeviceModel(campaign_id);

            //if (remove)
            //{
                return _repository.InsertDeviceModel(lst_deviceModel);
            //}
            //else
            //{
            //    return false;
            //}
        }

        public bool InsertPromoCode(List<OfferRedemption_PromoCode> lst_PromoCode)
        {

            return _repository.InsertPromoCode(lst_PromoCode);
        }

        public List<OfferRedemption_customer_imei> GetCustomerImeiByCustomerId(int customer_id)
        {
            return _repository.GetCustomerImeiByCustomerId(customer_id);
        }

        public List<ProductModel> GetProductModelList()
        {
            return _repository.GetProductModelList();
        }

        public bool OfferRedemptionImeiUpdate(int id)
        {
            return _repository.SESCustomerImeiUpdate(id);
        }

        public bool SESPromotionCampaignDelete(OfferRedemption_campaign ses_promotion_campaign)
        {
            return _repository.SESPromotionCampaignDelete(ses_promotion_campaign);
        }
    }
}
