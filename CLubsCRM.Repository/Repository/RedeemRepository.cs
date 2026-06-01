using ClubsCRM.Model.Model.Table;
using CLubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Repository.Repository
{
    public class RedeemRepository : FormWhereClause
    {

        protected readonly dbContext c;
        public RedeemRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }


        public List<RedeemRecord> GetRedeemRecordBySuaId(string sua_id)
        {
            try
            {
                List<RedeemRecord> lst_redeem_record = c.RedeemRecord.Where(r => r.sua_id == sua_id).OrderByDescending(r => r.record_datetime).ToList();
                return lst_redeem_record;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RedeemItemType GetRedeemItemTypeById(int id)
        {
            try
            {
                RedeemItemType redeem_item_type = c.RedeemItemType.Where(t => t.id == id && t.status == 1).FirstOrDefault();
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
                List<RedeemItemType> redeem_item_type = c.RedeemItemType.Where(t => t.status == 1).ToList();
                return redeem_item_type;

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
                List<RedeemItem> lst_redeem_item = c.RedeemItem.ToList();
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
                c.RedeemItem.Add(item);
                c.SaveChanges();
                int id = item.id;
                return id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public bool RedeemItemUpdate(RedeemItem redeem_item)
        {

            RedeemItem record = c.RedeemItem.Find(redeem_item.id);
            if (record != null)
            {
                record.title_tc = redeem_item.title_tc;
                record.title_eng = redeem_item.title_eng;
                record.html_tc = redeem_item.html_tc;
                record.html_eng = redeem_item.html_eng;
                record.start_date = redeem_item.start_date;
                record.end_date = redeem_item.end_date;
                record.point_required = redeem_item.point_required;
                record.actual_cost = redeem_item.actual_cost;
                record.inhand_qty = redeem_item.inhand_qty;
                record.limit_qty = redeem_item.inhand_qty;
                record.img_1 = redeem_item.img_1;
                record.img_2 = redeem_item.img_2;
                record.status = redeem_item.status;
                record.coupon_code = redeem_item.coupon_code;
                record.email_template = redeem_item.email_template;
                record.subject_tc = redeem_item.subject_tc;
                record.subject_eng = redeem_item.subject_eng;
                record.is_deleted = redeem_item.is_deleted;
                record.deleted_by = redeem_item.deleted_by;
                record.deleted_datetime = redeem_item.deleted_datetime;
                record.lastModifiedBy = redeem_item.lastModifiedBy;
                record.lastModifiedTime = redeem_item.lastModifiedTime;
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

        public List<RedeemItem> SearchRedeemItem(string title_hk, string title_hk_en, int item_type, int status)
        {
            try
            {
                List<RedeemItem> lst_redeem_item = c.RedeemItem.Where(r => r.is_deleted == 0).ToList();

                if (status != 100)
                {
                    lst_redeem_item = lst_redeem_item.Where(l => l.status == Convert.ToInt32(status)).ToList();
                }

                if (!String.IsNullOrEmpty(title_hk))
                {
                    lst_redeem_item = lst_redeem_item.Where(l => l.title_tc.ToLower().Contains(title_hk.ToLower())).ToList();
                }

                if (!String.IsNullOrEmpty(title_hk_en))
                {
                    lst_redeem_item = lst_redeem_item.Where(l => l.title_eng.ToLower().Contains(title_hk_en.ToLower())).ToList();
                }

                if (item_type != 0)
                {
                    lst_redeem_item = lst_redeem_item.Where(l => l.redeem_item_type_id == item_type).ToList();
                }

                return lst_redeem_item;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RedeemItem GetRedeemItemById(int id)
        {
            try
            {
                RedeemItem redeem_item = c.RedeemItem.Where(r => r.id == id).FirstOrDefault();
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
                c.RedeemRecord.Add(redeem_record);
                c.SaveChanges();
                return redeem_record.id;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public List<php_ecoupon_code> GetRedeemCoupon(string code_type, int quantity)
        {
            try
            {
                List<php_ecoupon_code> lst_coupon_code = c.CouponCode.Where(c => c.code_type == code_type && c.sua_id == null && c.code_status == 0 && c.event_enroll_id == -99).Take(quantity).ToList();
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
                List<php_ecoupon_code> lst_coupon_code = c.CouponCode.Where(c => c.sua_id == sua_id).ToList();
                return lst_coupon_code;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<php_ecoupon_code> GetCouponByRedeemId(int redeem_id)
        {
            try
            {
                List<php_ecoupon_code> lst_coupon_code = c.CouponCode.Where(c => c.event_enroll_id == redeem_id).ToList();
                return lst_coupon_code;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public bool AssignCouponCode(string sua_id, int redeem_id , int record_id)
        {
            try
            {
                php_ecoupon_code updated_record = c.CouponCode.Find(record_id);
                updated_record.sua_id = sua_id;
                updated_record.event_enroll_id = redeem_id;
                updated_record.code_status = 1;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ReleaseCouponCode(int id)
        {
            try
            {
                php_ecoupon_code updated_record = c.CouponCode.Find(id);
                updated_record.sua_id = null;
                updated_record.event_enroll_id = -99;
                updated_record.code_status =0;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateRedeemReocord(RedeemRecord redeem_record)
        {
            try
            {
                RedeemRecord updated_record = c.RedeemRecord.Find(redeem_record.id);
                updated_record.status = redeem_record.status;
                updated_record.redeem_datetime = redeem_record.redeem_datetime;
                updated_record.approve_datetime = redeem_record.approve_datetime;
                updated_record.lastModifiedBy = redeem_record.lastModifiedBy;
                updated_record.lastModifiedTime = redeem_record.lastModifiedTime;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateOfferStock(int item_id, int quantity)
        {
            try
            {
                RedeemItem update_record = c.RedeemItem.Find(item_id);
                update_record.inhand_qty = update_record.inhand_qty - quantity;
                c.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<RedeemRecordViewModel> SearchRedeemRecord(string email,string phone,string redeem_item,int status)
        {
            try
            {
                string where_clause = "";

                if(!String.IsNullOrEmpty(email))
                {
                    where_clause = where_clause + " AND email ='" + email + "'";
                }

                if (!String.IsNullOrEmpty(phone))
                {
                    where_clause = where_clause + " AND phoneNumber = '" + phone + "'";
                }

                if (!String.IsNullOrEmpty(redeem_item))
                {
                    where_clause = where_clause + " AND (title_tc like '%" + redeem_item + "%' OR title_eng like '%" + redeem_item + "%')";
                }

                if (status != 100)
                {
                    where_clause = where_clause + " AND rr.status = " + status;
                }

                List<RedeemRecordViewModel> lst_redeem_record = new List<RedeemRecordViewModel>();
                string sql = "select rr.id,quantity,point_used,rr.record_datetime,ri.title_tc,ri.title_eng,email,phoneNumber,rt.title_eng as RedeemType,last_name,first_name,redeem_item_id,rr.sua_id,rr.status from RedeemRecord rr  " +
                             "inner join RedeemItem ri on rr.redeem_item_id = ri.id " +
                             "inner join[User] u on rr.sua_id = u.sua_id " +
                             "inner join RedeemItemType rt on ri.redeem_item_type_id = rt.id WHERE 1 = 1 " + RemoveKeywords(where_clause) + " order by rr.record_datetime DESC";
                //var @params = new[]{
                //   new SqlParameter("@email", email),
                //   new SqlParameter("@phone", phone)
                //};
                lst_redeem_record = c.Database.SqlQuery<RedeemRecordViewModel>(sql).ToList();

                return lst_redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public RedeemRecord GetRedeemRecordById(int record_id)
        {
            try
            {
                RedeemRecord redeem_record = c.RedeemRecord.Where(r => r.id == record_id).FirstOrDefault();
                return redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public RedeemRecordViewModel GetRedeemRecordDetailById(int record_id)
        {
            try
            {

                RedeemRecordViewModel redeem_record = new RedeemRecordViewModel();
                string sql = "select rr.id,quantity,point_used,rr.record_datetime,ri.title_tc,ri.title_eng,email,phoneNumber,rt.title_eng as RedeemType,last_name,first_name,redeem_item_id,rr.sua_id,rr.status from RedeemRecord rr  " +
                             "inner join RedeemItem ri on rr.redeem_item_id = ri.id " +
                             "inner join[User] u on rr.sua_id = u.sua_id " +
                             "inner join RedeemItemType rt on ri.redeem_item_type_id = rt.id WHERE 1 = 1 and rr.id = @record_id order by rr.record_datetime DESC";
                var @params = new[]{
                   new SqlParameter("@record_id", record_id),
                };
                redeem_record = c.Database.SqlQuery<RedeemRecordViewModel>(sql, @params).FirstOrDefault();

                return redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<RedeemRecordViewModel> GetRedeemCouponBySuaId(string sua_id)
        {
            try
            {

                List<RedeemRecordViewModel> redeem_record = new List<RedeemRecordViewModel>();
                string sql = "select rr.id,quantity,point_used,rr.record_datetime,ri.title_tc,ri.title_eng,email,phoneNumber,rt.title_eng as RedeemType,last_name,first_name,redeem_item_id,rr.sua_id,code,code_key,code_start_time,code_end_time,code_type from RedeemRecord rr  " +
                             "inner join RedeemItem ri on rr.redeem_item_id = ri.id " +
                             "inner join[User] u on rr.sua_id = u.sua_id " +
                             "inner join php_ecoupon_code p on rr.id = p.event_enroll_id " + 
                             "inner join RedeemItemType rt on ri.redeem_item_type_id = rt.id WHERE 1 = 1 AND rr.sua_id = @sua_id order by rr.record_datetime DESC";
                var @params = new[]{
                   new SqlParameter("@sua_id", sua_id),
                };
                redeem_record = c.Database.SqlQuery<RedeemRecordViewModel>(sql, @params).ToList();

                return redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<RedeemRecordViewModel> GetRedeemRecordByPerson(string email, string phone )
        {
            try
            {
                string where_clause = "";

                if (!String.IsNullOrEmpty(email))
                {
                    where_clause = where_clause + " AND u.email = '" + email + "'";
                }


                if (!String.IsNullOrEmpty(phone))
                {
                    where_clause = where_clause + " AND u.phoneNumber = '" + phone + "'";
                }


                List<RedeemRecordViewModel> redeem_record = new List<RedeemRecordViewModel>();
                string sql = "select rr.id,quantity,point_used,rr.record_datetime,ri.title_tc,ri.title_eng,email,phoneNumber,rt.title_eng as RedeemType,last_name,first_name,redeem_item_id,rr.sua_id from RedeemRecord rr  " +
                             "inner join RedeemItem ri on rr.redeem_item_id = ri.id " +
                             "inner join[User] u on rr.sua_id = u.sua_id " +
                             "inner join RedeemItemType rt on ri.redeem_item_type_id = rt.id WHERE 1 = 1 " + RemoveKeywords(where_clause) + " order by rr.record_datetime DESC";

                redeem_record = c.Database.SqlQuery<RedeemRecordViewModel>(sql).ToList();

                return redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
