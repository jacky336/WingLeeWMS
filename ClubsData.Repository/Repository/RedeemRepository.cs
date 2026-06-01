using ClubsCRM.Model.Model.Report;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsData.Repository.Repository
{
    public class RedeemReportRepository
    {
        protected readonly dbContext c;
        public RedeemReportRepository()
        {
            IDbContextFactory f = new DbContextFactory();
            c = f.GetContext();
        }

        public List<rpt_RedeemRecord> GetRedeemRecord(string start_date, string end_date)
        {
            try
            {
                List<rpt_RedeemRecord> lst_redeem_record = new List<rpt_RedeemRecord>();
                string sql = @"select r.*,i.title_tc as title_tc,i.title_eng as title_en,t.title_tc as type from RedeemRecord r " +
                              "left join RedeemItem i on r.redeem_item_id = i.id left join RedeemItemType t on t.id = i.redeem_item_type_id " +
                              " where r.record_datetime >= @start_date and r.record_datetime <= @end_date order by r.record_datetime";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date)
                };
                lst_redeem_record = c.Database.SqlQuery<rpt_RedeemRecord>(sql, @params).ToList();

                return lst_redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<php_ecoupon_code> GetCouponRecord(string start_date, string end_date, string type)
        {
            try
            {

                List<php_ecoupon_code> redeem_record = new List<php_ecoupon_code>();
                string sql = "select * from php_ecoupon_code p  WHERE 1 = 1 AND p.code_start_time >= @start_date AND p.code_end_time <= @end_date AND code_type=@code_type ";
                var @params = new[]{
                   new SqlParameter("@start_date", start_date),
                   new SqlParameter("@end_date", end_date),
                   new SqlParameter("@code_type", type),
                };
                redeem_record = c.Database.SqlQuery<php_ecoupon_code>(sql, @params).ToList();

                return redeem_record;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }

}
