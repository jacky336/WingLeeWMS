using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class SESPromotionRepository
    {

        protected readonly dbContext c;
        public SESPromotionRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<OfferRedemption_account> SearchSESPromotionAccount(int status, string staff_id,string staff_name)
        {
            try
            {
                List<OfferRedemption_account> lst_promotion_account = c.SESPromotionAccount.Where(x => x.is_deleted == 0).ToList();

                if (status != 100)
                {
                    lst_promotion_account = lst_promotion_account.Where(ws => ws.status == status).ToList();
                }

                if (!String.IsNullOrEmpty(staff_id))
                {
                    lst_promotion_account = lst_promotion_account.Where(ws => ws.staff_id == staff_id).ToList();
                }

                if (!String.IsNullOrEmpty(staff_name))
                {
                    lst_promotion_account = lst_promotion_account.Where(ws => ws.staff_name == staff_name).ToList();
                }

                return lst_promotion_account;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int SESPromotionUserCreate(OfferRedemption_account ses_promotion_account)
        {
            try
            {
                c.SESPromotionAccount.Add(ses_promotion_account);
                c.SaveChanges();
                int id = ses_promotion_account.id; // Yes it's here
                return id;
            }
            catch(Exception ex)
            {
                return -1;
            }
        }


        public List<OfferRedemption_account_location> GetSESPromotionAccountLocationByStaffId(int staff_id)
        {
            try
            {
                return c.SESPromotionAccountLocation.Where(a => a.staff_id == staff_id).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool SESPromotionAccountLocationDelete(int staff_id)
        {
            try
            {

                c.SESPromotionAccountLocation.RemoveRange(c.SESPromotionAccountLocation.Where( a => a.staff_id == staff_id).ToList());
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public int SESPromotionAccountLocationCreate(OfferRedemption_account_location account_location)
        {
            try
            {
                c.SESPromotionAccountLocation.Add(account_location);
                c.SaveChanges();
                int id = account_location.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }



        public OfferRedemption_account GetSESPromotionUserById(int id)
        {
            try
            {
                OfferRedemption_account ses_promotion_account = c.SESPromotionAccount.Where(r => r.id == id && r.is_deleted == 0).FirstOrDefault();
                return ses_promotion_account;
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
                OfferRedemption_account record = c.SESPromotionAccount.Where(x => x.staff_id == staff_id).FirstOrDefault();
                if (record != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                return false;
            }
        }


        public bool SESCustomerImeiUpdate(int id)
        {

            OfferRedemption_customer_imei record = c.OfferRedemptionCustomerImei.Where(x => x.id == id).FirstOrDefault();
            if (record != null)
            {
                record.is_pointgain = 1;
                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        public bool SESPromotionUserUpdate(OfferRedemption_account ses_promotion_user)
        {

            OfferRedemption_account record = c.SESPromotionAccount.Where(x => x.id == ses_promotion_user.id).FirstOrDefault();
            if (record != null)
            {
                record.staff_name = ses_promotion_user.staff_name;
                record.updated_by = ses_promotion_user.updated_by;
                record.updated_datetime = ses_promotion_user.updated_datetime;
                record.password = ses_promotion_user.password == "" ? record.password : ses_promotion_user.password;
                record.status = ses_promotion_user.status;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public bool SESPromotionUserDelete(OfferRedemption_account ses_promotion_user)
        {

            OfferRedemption_account record = c.SESPromotionAccount.Where(x => x.id == ses_promotion_user.id).FirstOrDefault();
            if (record != null)
            {
                record.is_deleted = ses_promotion_user.is_deleted;
                record.deleted_by = ses_promotion_user.deleted_by;
                record.deleted_datetime = ses_promotion_user.deleted_datetime;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }



        public List<OfferRedemption_campaign> SearchSESPromotionCampaign(int status, string campaign_name, DateTime? start_date, DateTime? end_date)
        {
            try
            {
                List<OfferRedemption_campaign> lst_promotion_campaign = c.SESPromotionCampaign.Where(x => x.is_deleted == 0).ToList();

                if (status != 100)
                {
                    lst_promotion_campaign = lst_promotion_campaign.Where(ws => ws.status == status).ToList();
                }


                if (!String.IsNullOrEmpty(campaign_name))
                {
                    lst_promotion_campaign = lst_promotion_campaign.Where(ws => ws.campaignName.Contains(campaign_name)).ToList();
                }

                if (start_date != null)
                {
                    lst_promotion_campaign = lst_promotion_campaign.Where(ws => ws.startDate >= start_date.Value).ToList();
                }

                if (end_date != null)
                {
                    lst_promotion_campaign = lst_promotion_campaign.Where(ws => ws.endDate <= end_date.Value).ToList();
                }

                return lst_promotion_campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public List<OfferRedemption_campaign> GetSESPromtionCampaign()
        {
            try
            {
                List<OfferRedemption_campaign> lst_promotion_campaign = c.SESPromotionCampaign.Where(x => x.is_deleted == 0).ToList();

                return lst_promotion_campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public int SESPromotionCampaignCreate(OfferRedemption_campaign ses_promotion_campaign)
        {
            try
            {
                c.SESPromotionCampaign.Add(ses_promotion_campaign);
                c.SaveChanges();
                int id = ses_promotion_campaign.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public OfferRedemption_campaign GetSESPromotionCampaignById(int id)
        {
            try
            {
                OfferRedemption_campaign ses_promotion_campaign = c.SESPromotionCampaign.Where(r => r.id == id && r.is_deleted == 0).FirstOrDefault();
                return ses_promotion_campaign;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool SESPromotionCampaignUpdate(OfferRedemption_campaign ses_promotion_campaign)
        {

            OfferRedemption_campaign record = c.SESPromotionCampaign.Find(ses_promotion_campaign.id);
            if (record != null)
            {
                record.campaignName = ses_promotion_campaign.campaignName;
                record.startDate = ses_promotion_campaign.startDate;
                record.endDate = ses_promotion_campaign.endDate;
                record.is_preorder_code = ses_promotion_campaign.is_preorder_code;
                record.pii_isManda = ses_promotion_campaign.pii_isManda;
                record.phone_isManda = ses_promotion_campaign.phone_isManda;
                record.email_isManda = ses_promotion_campaign.email_isManda;
                record.purchaseDate_isManda = ses_promotion_campaign.purchaseDate_isManda;
                record.invoiceNumber_isManda = ses_promotion_campaign.invoiceNumber_isManda;
                record.promoCode_isManda = ses_promotion_campaign.promoCode_isManda;
                record.price_isManda = ses_promotion_campaign.price_isManda;
                record.is_allproducts = ses_promotion_campaign.is_allproducts;
                record.preorder_no_isManda = ses_promotion_campaign.preorder_no_isManda;
                record.status = ses_promotion_campaign.status;
                record.lastModifiedBy = ses_promotion_campaign.lastModifiedBy;
                record.lastModifiedDateTime = ses_promotion_campaign.lastModifiedDateTime;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }



        public bool SESPromotionCampaignDelete(OfferRedemption_campaign ses_promotion_campaign)
        {

            OfferRedemption_campaign record = c.SESPromotionCampaign.Find(ses_promotion_campaign.id);
            if (record != null)
            {
                record.is_deleted = ses_promotion_campaign.is_deleted;
                record.deletedBy = ses_promotion_campaign.deletedBy;
                record.deletedDateTime = ses_promotion_campaign.deletedDateTime;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }



        public bool SESPromotionCustomerImeiDelete(int id, int system_user_id)
        {

            OfferRedemption_customer_imei record = c.OfferRedemptionCustomerImei.Find(id);
            if (record != null)
            {
                record.is_deleted = true;
                record.deletedBy = system_user_id;
                record.deletedDateTime = DateTime.Now;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        public bool SESPromotionCustomerDelete(OfferRedemption_customer customer)
        {
            OfferRedemption_customer record = c.OfferRedemptionCustomer.Find(customer.id);
            if (record != null)
            {
                record.is_deleted = customer.is_deleted;
                record.deletedBy = customer.deletedBy;
                record.deletedDateTime = customer.deletedDateTime;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        public List<OfferRedemption_gift> GetSESPromotionGiftByCampaignId(int campaign_id)
        {
            try
            {
                return c.SESPromotionGift.Where(g => g.campaign_id == campaign_id && g.is_deleted == 0).OrderBy(g => g.id).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int SESPromotionGiftCreate(OfferRedemption_gift ses_promotion_gift)
        {
            try
            {
                c.SESPromotionGift.Add(ses_promotion_gift);
                c.SaveChanges();
                int id = ses_promotion_gift.id; // Yes it's here
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public OfferRedemption_gift GetSESPromotionGiftById(int id)
        {
            try
            {
                OfferRedemption_gift ses_promotion_gift = c.SESPromotionGift.Where(r => r.id == id && r.is_deleted == 0).FirstOrDefault();
                return ses_promotion_gift;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool SESPromotionGiftUpdate(OfferRedemption_gift ses_promotion_gift)
        {

            OfferRedemption_gift record = c.SESPromotionGift.Find(ses_promotion_gift.id);
            if (record != null)
            {
                record.giftName = ses_promotion_gift.giftName;
                record.startDate = ses_promotion_gift.startDate;
                record.endDate = ses_promotion_gift.endDate;
                record.giftQuota = ses_promotion_gift.giftQuota;
                record.status = ses_promotion_gift.status;
                record.lastModifiedBy = ses_promotion_gift.lastModifiedBy;
                record.lastModifiedDateTime = ses_promotion_gift.lastModifiedDateTime;
                record.is_ce_product = ses_promotion_gift.is_ce_product;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }



        public bool SESPromotionGiftDelete(OfferRedemption_gift ses_promotion_gift)
        {

            OfferRedemption_gift record = c.SESPromotionGift.Find(ses_promotion_gift.id);
            if (record != null)
            {
                record.is_deleted = ses_promotion_gift.is_deleted;
                record.deletedBy = ses_promotion_gift.deletedBy;
                record.deletedDateTime = ses_promotion_gift.deletedDateTime;

                int row = c.SaveChanges();

                if (row > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }



        public List<SESPromotionCustomerList> GetSESCustomerList(string email, string phone, string name, string imei, int campaign_id, string invoice_no)
        {
            string sqlWhere = "";
            if (!String.IsNullOrEmpty(email))
            {
                sqlWhere = sqlWhere + " AND email = '" + email + "'";
            }


            if (!String.IsNullOrEmpty(phone))
            {
                sqlWhere = sqlWhere + " AND phoneNumber = '" + phone + "'";
            }

            if (!String.IsNullOrEmpty(name))
            {
                sqlWhere = sqlWhere + " AND name = '" + phone + "'";
            }

            if (!String.IsNullOrEmpty(invoice_no))
            {
                sqlWhere = sqlWhere + " AND invoiceNo like '%" + invoice_no + "%'";
            }

            if (!String.IsNullOrEmpty(imei))
            {
                sqlWhere = sqlWhere + " AND imei = '" + imei + "'";
            }

            if (campaign_id != 100)
            {
                sqlWhere = sqlWhere + " AND campaign_id = " + campaign_id;
            }

            try
            {
                List<SESPromotionCustomerList> lst_customer = new List<SESPromotionCustomerList>();
                string sql = "select c.id,name,phoneNumber,email,invoiceNo,purchaseDate,(SELECT  imei + ',' FROM ( SELECT  imei FROM OfferRedemption_customer_imei where customer_id = c.id) x FOR XML PATH ('')) as imei,deviceModel,modelName,campaignName,image1,image2,image3,price from OfferRedemption_customer c inner join OfferRedemption_campaign oc on c.campaign_id = oc.id WHERE 1 = 1 AND c.is_deleted = 0" + sqlWhere;
                lst_customer = c.Database.SqlQuery<SESPromotionCustomerList>(sql).ToList();
                return lst_customer;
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
                OfferRedemption_customer customer = c.OfferRedemptionCustomer.Where(c => c.id == id).FirstOrDefault();
                return customer;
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
                SESPromotionCustomerList customer = new SESPromotionCustomerList();
                string sql = "select c.id,name,phoneNumber,email,invoiceNo,purchaseDate,imei,deviceModel,modelName,campaignName,image1,image2,image3,price,PromoCode from OfferRedemption_customer c inner join OfferRedemption_campaign oc on c.campaign_id = oc.id WHERE c.id = @id";

                var @params = new[]{
                   new SqlParameter("@id", id)
                };

                customer = c.Database.SqlQuery<SESPromotionCustomerList>(sql, @params).FirstOrDefault();
                return customer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<OfferRedemption_customer_imei> GetCustomerImeiByCustomerId(int customer_id)
        {
            try
            {
                return c.OfferRedemptionCustomerImei.Where(c => c.customer_id == customer_id).ToList();
            }
            catch(Exception ex)
            {
                return null;
            }
        }


        public List<OfferRedemption_customer> GetCustomerBySuaId(string sua_id)
        {
            try
            {
                return c.OfferRedemptionCustomer.Where(c => c.sua_id == sua_id).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<SESPromotionJoinClubs> GetSESPromotionJoinClubsInfo()
        {

            try
            {
                List<SESPromotionJoinClubs> lst_gift = new List<SESPromotionJoinClubs>();
                string sql = "select a.staff_name,a.staff_id,c.sua_id,l.title_tc from OfferRedemption_customer c inner join OfferRedemption_account a on c.staff_id = a.id inner join location l on c.location_id = l.id where is_join_member = 1";

                lst_gift = c.Database.SqlQuery<SESPromotionJoinClubs>(sql).ToList();
                return lst_gift;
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
                List<SESPromotionCustomerGift> lst_gift = new List<SESPromotionCustomerGift>();
                string sql = "select giftName,pickupStatus,pickupDate,remarks from OfferRedemption_customer_gift cg inner join OfferRedemption_gift g on cg.gift_id = g.id where cg.customer_id = @id";

                var @params = new[]{
                   new SqlParameter("@id", id)
                };

                lst_gift = c.Database.SqlQuery<SESPromotionCustomerGift>(sql, @params).ToList();
                return lst_gift;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<OfferRedemption_deviceModel> GetDeviceModelByCampaign(int campaign_id)
        {

            try
            {
                return c.SESPromotionDeviceModel.Where(d => d.status == 1 && d.campaign_id == campaign_id).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool InsertDeviceModel(List<OfferRedemption_deviceModel> lst_deviceModel)
        {

            try
            {
                c.SESPromotionDeviceModel.AddRange(lst_deviceModel);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool SESPromotionRemoveDeviceModel(int campaign_id)
        {
            try
            {

                c.SESPromotionDeviceModel.RemoveRange(c.SESPromotionDeviceModel.Where(a => a.campaign_id == campaign_id).ToList());
                c.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }





        public bool InsertPromoCode(List<OfferRedemption_PromoCode> lst_PromoCode)
        {

            try
            {
                c.SESPromotionPromoCode.AddRange(lst_PromoCode);
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public List<SESPromotionCustomerList> GetSESCustomerListDetail(int campaign_id)
        {
            string sqlWhere = "";     

            if (campaign_id != 100)
            {
                sqlWhere = sqlWhere + " AND campaign_id = " + campaign_id;
            }

            try
            {
                List<SESPromotionCustomerList> lst_customer = new List<SESPromotionCustomerList>();
                string sql = "select c.id,name,phoneNumber,c.email,invoiceNo,purchaseDate,ISNULL(i.imei,'') as imei,ISNULL(i.deviceModel,'')as deviceModel,ISNULL(i.modelName,'') as modelName,campaignName,oa.staff_id as CreatedBy,oa.staff_name as CreatedName,c.createdDateTime,l.title_tc,PromoCode,PreOrderNo " +
                             "from OfferRedemption_customer c " +
                             "left join OfferRedemption_campaign oc on c.campaign_id = oc.id " +
                             "left join OfferRedemption_account oa on oa.id = c.staff_id " +
                             "left join OfferRedemption_customer_imei i on i.customer_id = c.id " +
                             "left join Location l on c.location_id = l.id WHERE 1 = 1 AND c.campaign_id = @campaign_id AND c.is_deleted = 0";

                var @params = new[]{
                   new SqlParameter("@campaign_id", campaign_id)
                };


                lst_customer = c.Database.SqlQuery<SESPromotionCustomerList>(sql, @params).ToList();
                return lst_customer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<SESPromotionCustomerGiftDetail> GetSESCustomerGiftDetail(int campaign_id,int customer_id)
        {
            string sqlWhere = "";

            if (campaign_id != 100)
            {
                sqlWhere = sqlWhere + " AND campaign_id = " + campaign_id;
            }

            try
            {
                List<SESPromotionCustomerGiftDetail> lst_customer = new List<SESPromotionCustomerGiftDetail>();
                string sql = "select pickUPStatus,pickUpDate,oa.staff_id as lastModifiedBy,oa.staff_name as lastModifiedName,oc.lastModifiedDateTime,remarks from OfferRedemption_gift  og " +
                             "left join OfferRedemption_customer_gift oc on og.id = oc.gift_id and customer_id = @customer_id " +
                             "left join OfferRedemption_account oa on oa.id = oc.lastModifiedBy " +
                             "where campaign_id = @campaign_id AND og.is_deleted = 0 order by og.id  ";

                var @params = new[]{
                   new SqlParameter("@campaign_id", campaign_id),
                   new SqlParameter("@customer_id", customer_id),
                };


                lst_customer = c.Database.SqlQuery<SESPromotionCustomerGiftDetail>(sql, @params).ToList();
                return lst_customer;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ProductModel> GetProductModelList()
        {
            try
            {
                return c.ProductModel.ToList();
            }
            catch(Exception ex)
            {
                return null;
            }
        }
    }
}
