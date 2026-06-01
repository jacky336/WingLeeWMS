using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using ClubsCRM.Utilities;

namespace ClubsCRM.Services
{
    public class RedeemSevices
    {
        private RedeemRepository _repository;
        public string enc_key = ConfigurationManager.AppSettings["enc_key"].ToString();
        public DataEncryptionUtil Enc = new DataEncryptionUtil();

        public RedeemSevices()
        {
            this._repository = new RedeemRepository();
        }

        public List<RedeemRecord> GetRedeemRecordsBySuaId(string sua_id)
        {
            try
            {
                List<RedeemRecord> lst_redeem_record = new List<RedeemRecord>();
                lst_redeem_record = _repository.GetRedeemRecordBySuaId(sua_id);
                return lst_redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }

        }



        public List<RedeemItem> GetRedeemItem()
        {
            try
            {
                List<RedeemItem> lst_redeem_item = new List<RedeemItem>();
                lst_redeem_item = _repository.GetRedeemItem();
                return lst_redeem_item;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public int AddRedeemItem(RedeemItem item)
        {
            try
            {
                int id = _repository.AddRedeemItem(item);
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public List<RedeemItem> SearchRedeemItem(string title_hk, string title_hk_en, int item_type, int status)
        {
            try
            {
                List<RedeemItem> lst_redeem_item = _repository.SearchRedeemItem(title_hk, title_hk_en, item_type, status);
                return lst_redeem_item;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<RedeemItem> GetActiveRedeemItem()
        {
            try
            {
                List<RedeemItem> lst_redeem_item = new List<RedeemItem>();
                lst_redeem_item = _repository.GetRedeemItem().Where(r => r.status == 1 && r.start_date <= DateTime.Now && r.end_date >= DateTime.Now && r.is_deleted == 0).ToList();
                return lst_redeem_item;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public RedeemItemType GetRedeemItemType(int type_id)
        {
            try
            {
                RedeemItemType redeem_item_type = _repository.GetRedeemItemTypeById(type_id);
                return redeem_item_type;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<RedeemItemType> GetRedeemItemTypeList()
        {
            try
            {
                List<RedeemItemType> redeem_item_type = _repository.GetRedeemItemTypeList();
                return redeem_item_type;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int GetRedeemItemTypeById(int id)
        {
            try
            {
                RedeemItemType redeem_item_type = _repository.GetRedeemItemTypeById(id);
                int redeem_type_id = 0;

                if (redeem_item_type.title_eng == "limit_offer")
                {
                    redeem_type_id = 1;
                }
                else if (redeem_item_type.title_eng == "welcome_offer")
                {
                    redeem_type_id = 2;
                }
                else if (redeem_item_type.title_eng == "year_offer")
                {
                    redeem_type_id = 3;
                }
                else if (redeem_item_type.title_eng == "member_privileges")
                {
                    redeem_type_id = 4;
                }
                else if (redeem_item_type.title_eng == "samsung_product")
                {
                    redeem_type_id = 5;
                }
                else if (redeem_item_type.title_eng == "partner_offer")
                {
                    redeem_type_id = 6;
                }
                else if (redeem_item_type.title_eng == "samsung_reward")
                {
                    redeem_type_id = 7;
                }
                else if (redeem_item_type.title_eng == "E-Coupon")
                {
                    redeem_type_id = 8;
                }
                else if (redeem_item_type.title_eng == "samsung_reward_20")
                {
                    redeem_type_id = 9;
                }
                else
                {
                    redeem_type_id = 10;
                }

                return redeem_type_id;

            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public RedeemItem GetRedeemItemById(int id)
        {

            try
            {
                RedeemItem redeem_item = _repository.GetRedeemItemById(id);
                return redeem_item;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public int AddRedeemRecord(RedeemRecord redeem_record)
        {
            try
            {
                int redeem_id = _repository.AddRedeemRecord(redeem_record);
                return redeem_id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public bool UpdateOfferStock(int item_id, int quantity)
        {
            bool result = false;
            try
            {
                result = _repository.UpdateOfferStock(item_id, quantity);
                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<php_ecoupon_code> GetRedeemCoupon(string code_type, int quantity)
        {
            try
            {
                List<php_ecoupon_code> lst_coupon_code = _repository.GetRedeemCoupon(code_type, quantity);
                return lst_coupon_code;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public List<php_ecoupon_code> GetCouponBySuaId(string sua_id)
        {
            try
            {
                List<php_ecoupon_code> lst_coupon_code = _repository.GetCouponBySuaId(sua_id);
                return lst_coupon_code;
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public bool AssignCouponCode(string sua_id, int redeem_id, int record_id)
        {
            try
            {
                return _repository.AssignCouponCode(sua_id, redeem_id, record_id);
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool ReleaseCouponCode(int id)
        {
           return _repository.ReleaseCouponCode(id);
        }

        public bool UpdateRedeemRecord(RedeemRecord redeem_record)
        {
            return _repository.UpdateRedeemReocord(redeem_record);
        }

        public bool RedeemItemUpdate(RedeemItem redeem_item)
        {
            return _repository.RedeemItemUpdate(redeem_item);
        }

        public List<RedeemRecordViewModel> SearchRedeemRecord(string email,string phone, string redeem_item,int status)
        {
            if(!String.IsNullOrEmpty(email))
            {
                email = Enc.Encrypt(email, enc_key);
            }

            if (!String.IsNullOrEmpty(phone))
            {
                phone = Enc.Encrypt(phone, enc_key);
            }

            List<RedeemRecordViewModel> lst_redeem_record = _repository.SearchRedeemRecord(email, phone, redeem_item, status);

            List<RedeemRecordViewModel> lst_dec_redeem_record = new List<RedeemRecordViewModel>();

            foreach(RedeemRecordViewModel record in lst_redeem_record)
            {
                RedeemRecordViewModel dec_redeem_record = new RedeemRecordViewModel()
                {
                    id = record.id,
                    quantity = record.quantity,
                    point_used = record.point_used,
                    record_datetime = record.record_datetime,
                    title_tc = record.title_tc,
                    title_eng = record.title_eng,
                    email = Enc.Decrypt(record.email,enc_key),
                    phoneNumber = Enc.Decrypt(record.phoneNumber,enc_key),
                    RedeemType = record.RedeemType,
                    last_name = Enc.Decrypt(record.last_name,enc_key),
                    first_name = Enc.Decrypt(record.first_name,enc_key),
                    sua_id = record.sua_id,
                    redeem_item_id = record.redeem_item_id,
                    status = record.status
                };

                lst_dec_redeem_record.Add(dec_redeem_record);
            }

            return lst_dec_redeem_record;
        }

        public RedeemRecordViewModel GetRedeemRecordDetailById(int record_id)
        {
            RedeemRecordViewModel redeem_record = _repository.GetRedeemRecordDetailById(record_id);

            if(redeem_record != null)
            {
                redeem_record.first_name = Enc.Decrypt(redeem_record.first_name, enc_key);
                redeem_record.phoneNumber = Enc.Decrypt(redeem_record.phoneNumber, enc_key);
                redeem_record.last_name = Enc.Decrypt(redeem_record.last_name, enc_key);
                redeem_record.email = Enc.Decrypt(redeem_record.email, enc_key);
            }

            return redeem_record;
        }


        public List<RedeemRecordViewModel> GetRedeemRecordByPerson(string email = "", string phone = "")
        {
            return _repository.GetRedeemRecordByPerson(email, phone);
        }

        public List<php_ecoupon_code> GetCouponByRedeemId(int redeem_id)
        {
            return _repository.GetCouponByRedeemId(redeem_id);
        }

        public List<RedeemRecordViewModel> GetRedeemCouponBySuaId(string sua_id)
        {
            return _repository.GetRedeemCouponBySuaId(sua_id);
        }

        public RedeemRecord GetRedeemRecordById(int record_id)
        {
            return _repository.GetRedeemRecordById(record_id);
        }
    }
}
